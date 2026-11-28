var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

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

app.Run();

public partial class Program
{
}
