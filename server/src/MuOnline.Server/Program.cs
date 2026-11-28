using System.Net;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.RateLimiting;
using MuOnline.GameCore.Accounts;
using MuOnline.GameCore.Sessions;
using Npgsql;

var connectionString = Environment.GetEnvironmentVariable("MU_DATABASE")
    ?? builderConfigurationConnectionString();
if (string.IsNullOrWhiteSpace(connectionString))
    throw new InvalidOperationException("Configure MU_DATABASE before starting the game server.");

var dataSource = NpgsqlDataSource.Create(connectionString);
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton(dataSource);
builder.Services.AddScoped<AccountRepository>();
builder.Services.AddScoped<AccountService>();
builder.Services.AddSingleton<PasswordHasher<AccountIdentity>>();
builder.Services.AddScoped<PersistentSessionTokenService>();
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddPolicy("login", context =>
        RateLimitPartition.GetFixedWindowLimiter(
            context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 5,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0,
                AutoReplenishment = true
            }));
    options.AddPolicy("register", context =>
        RateLimitPartition.GetFixedWindowLimiter(
            context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 3,
                Window = TimeSpan.FromHours(1),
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

var auth = app.MapGroup("/api/auth");

auth.MapPost("/register", async (
    RegisterRequest request,
    AccountService accounts,
    PersistentSessionTokenService sessions,
    CancellationToken cancellationToken) =>
{
    try
    {
        var account = await accounts.RegisterAsync(request.Username, request.Password, cancellationToken);
        var issued = await sessions.IssueAsync(account.AccountId, cancellationToken);
        return Results.Created("/api/auth/me", new AuthResponse(
            issued.Token, issued.ExpiresAt, new PublicAccount(account.AccountId, account.Username)));
    }
    catch (AccountAlreadyExistsException)
    {
        return Results.BadRequest(new ErrorResponse("Não foi possível concluir o cadastro."));
    }
    catch (ArgumentException)
    {
        return Results.BadRequest(new ErrorResponse("Não foi possível concluir o cadastro."));
    }
}).RequireRateLimiting("register");

auth.MapPost("/login", async (
    LoginRequest request,
    AccountService accounts,
    PersistentSessionTokenService sessions,
    CancellationToken cancellationToken) =>
{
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
        return Results.Unauthorized();

    var issued = await sessions.IssueAsync(account.AccountId, cancellationToken);
    return Results.Ok(new AuthResponse(
        issued.Token, issued.ExpiresAt, new PublicAccount(account.AccountId, account.Username)));
}).RequireRateLimiting("login");

auth.MapGet("/me", async (
    HttpContext context,
    PersistentSessionTokenService sessions,
    AccountRepository accounts,
    CancellationToken cancellationToken) =>
{
    var token = ReadBearerToken(context);
    var accountId = await sessions.ValidateAsync(token, cancellationToken);
    if (accountId is null)
        return Results.Unauthorized();

    // Resolve only the account bound to the validated server-side session.
    var account = await accounts.FindByIdAsync(accountId.Value, cancellationToken);
    return account is null
        ? Results.Unauthorized()
        : Results.Ok(new PublicAccount(account.AccountId, account.Username));
});

auth.MapPost("/logout", async (
    HttpContext context,
    PersistentSessionTokenService sessions,
    CancellationToken cancellationToken) =>
{
    var token = ReadBearerToken(context);
    if (string.IsNullOrEmpty(token) || !await sessions.RevokeAsync(token, cancellationToken))
        return Results.Unauthorized();

    return Results.NoContent();
});

app.Run();

static string? builderConfigurationConnectionString() =>
    Environment.GetEnvironmentVariable("ConnectionStrings__GameDatabase");

static string? ReadBearerToken(HttpContext context)
{
    var authorization = context.Request.Headers.Authorization.ToString();
    const string prefix = "Bearer ";
    return authorization.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)
        ? authorization[prefix.Length..].Trim()
        : null;
}

public sealed record RegisterRequest(string Username, string Password);
public sealed record LoginRequest(string Username, string Password);
public sealed record PublicAccount(Guid AccountId, string Username);
public sealed record AuthResponse(string AccessToken, DateTimeOffset ExpiresAt, PublicAccount Account);
public sealed record ErrorResponse(string Error);

public partial class Program { }
