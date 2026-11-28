using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.RateLimiting;
using MuOnline.GameCore.Accounts;
using MuOnline.GameCore.Sessions;
using Npgsql;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton(_ =>
{
    var connectionString = Environment.GetEnvironmentVariable("MU_DATABASE")
        ?? builder.Configuration.GetConnectionString("MuDatabase")
        ?? throw new InvalidOperationException(
            "Configure MU_DATABASE or ConnectionStrings:MuDatabase before starting the server.");
    return NpgsqlDataSource.Create(connectionString);
});
builder.Services.AddSingleton<AccountRepository>();
builder.Services.AddSingleton<AccountService>();
builder.Services.AddSingleton<PasswordHasher<AccountIdentity>>();
builder.Services.AddSingleton<PersistentSessionTokenService>();

builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddPolicy("auth", httpContext =>
        RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 10,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0,
                AutoReplenishment = true
            }));
});

var app = builder.Build();
app.UseRateLimiter();

app.MapGet("/health", () => Results.Ok(new
{
    status = "ok",
    service = "mu-online-server",
    protocolVersion = 1
}));

app.MapGet("/", () => Results.Ok(new
{
    name = "MU Online Original Server",
    stage = "development",
    message = "Server foundation is running. Gameplay systems are not enabled yet."
}));

app.MapPost("/api/auth/register", async (
    RegisterRequest request,
    AccountService accounts,
    PersistentSessionTokenService sessions,
    HttpContext context,
    CancellationToken cancellationToken) =>
{
    SetNoStore(context);
    if (request.Username is null || request.Password is null)
        return Results.BadRequest(new { error = "invalid_request" });

    try
    {
        var account = await accounts.RegisterAsync(request.Username, request.Password, cancellationToken);
        var session = await sessions.IssueAsync(account.AccountId, cancellationToken);
        return Results.Created("/api/auth/me", new AuthResponse(
            account.AccountId, account.Username, session.Token, session.ExpiresAt));
    }
    catch (ArgumentException)
    {
        return Results.BadRequest(new { error = "invalid_request" });
    }
    catch (AccountAlreadyExistsException)
    {
        return Results.Conflict(new { error = "registration_unavailable" });
    }
})
.RequireRateLimiting("auth");

app.MapPost("/api/auth/login", async (
    LoginRequest request,
    AccountService accounts,
    PersistentSessionTokenService sessions,
    HttpContext context,
    CancellationToken cancellationToken) =>
{
    SetNoStore(context);
    if (request.Username is null || request.Password is null ||
        request.Username.Length > 64 || request.Password.Length > 256)
        return Results.Unauthorized(new { error = "invalid_credentials" });

    Account? account;
    try
    {
        account = await accounts.AuthenticateAsync(request.Username, request.Password, cancellationToken);
    }
    catch (ArgumentException)
    {
        account = null;
    }

    if (account is null)
        return Results.Unauthorized(new { error = "invalid_credentials" });

    var session = await sessions.IssueAsync(account.AccountId, cancellationToken);
    return Results.Ok(new AuthResponse(
        account.AccountId, account.Username, session.Token, session.ExpiresAt));
})
.RequireRateLimiting("auth");

app.MapGet("/api/auth/me", async (
    HttpContext context,
    PersistentSessionTokenService sessions,
    CancellationToken cancellationToken) =>
{
    SetNoStore(context);
    var token = ReadBearerToken(context);
    var accountId = await sessions.ValidateAsync(token, cancellationToken);
    return accountId is null
        ? Results.Unauthorized(new { error = "unauthorized" })
        : Results.Ok(new { accountId });
});

app.MapPost("/api/auth/logout", async (
    HttpContext context,
    PersistentSessionTokenService sessions,
    CancellationToken cancellationToken) =>
{
    SetNoStore(context);
    var token = ReadBearerToken(context);
    if (token is null || !await sessions.RevokeAsync(token, cancellationToken))
        return Results.Unauthorized(new { error = "unauthorized" });

    return Results.Ok(new { status = "logged_out" });
});

app.Run();

static void SetNoStore(HttpContext context)
{
    context.Response.Headers.CacheControl = "no-store";
    context.Response.Headers.Pragma = "no-cache";
}

static string? ReadBearerToken(HttpContext context)
{
    var authorization = context.Request.Headers.Authorization.ToString();
    const string prefix = "Bearer ";
    return authorization.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)
        ? authorization[prefix.Length..].Trim()
        : null;
}

public sealed record RegisterRequest(string? Username, string? Password);
public sealed record LoginRequest(string? Username, string? Password);
public sealed record AuthResponse(
    Guid AccountId,
    string Username,
    string AccessToken,
    DateTimeOffset ExpiresAt);

public partial class Program
{
}
