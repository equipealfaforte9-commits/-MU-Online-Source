using System.Collections.Concurrent;
using System.Net.WebSockets;
using System.Text.Json;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);
builder.WebHost.UseUrls(Environment.GetEnvironmentVariable("ASPNETCORE_URLS") ?? "http://0.0.0.0:8080");
var app = builder.Build();

app.UseWebSockets();
app.UseDefaultFiles();
app.UseStaticFiles();

var players = new ConcurrentDictionary<string, PlayerState>();
var sockets = new ConcurrentDictionary<string, WebSocket>();
var sendLocks = new ConcurrentDictionary<string, SemaphoreSlim>();
var jsonOptions = new JsonSerializerOptions(JsonSerializerDefaults.Web)
{
    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
};

app.MapGet("/", () => Results.Ok(new
{
    name = "MU Online — Test Server",
    status = "running",
    stage = "network-prototype",
    endpoints = new[] { "/health", "/api/world", "/ws" }
}));

app.MapGet("/health", () => Results.Ok(new { status = "ok", players = players.Count }));

app.MapGet("/api/world", () => Results.Ok(new
{
    id = "starter-field",
    name = "Campo Inicial",
    bounds = new { minX = -100, maxX = 100, minY = -100, maxY = 100 },
    players = players.Values.ToArray(),
    note = "Mapa temporário de teste; arte e cenário originais serão integrados depois."
}));

app.Map("/ws", async context =>
{
    if (!context.WebSockets.IsWebSocketRequest)
    {
        context.Response.StatusCode = StatusCodes.Status400BadRequest;
        await context.Response.WriteAsync("WebSocket required");
        return;
    }

    using var socket = await context.WebSockets.AcceptWebSocketAsync();
    var playerId = Guid.NewGuid().ToString("N");
    var player = new PlayerState(playerId, $"Aventureiro-{playerId[..4]}", 0, 0, 100, 100);
    players[playerId] = player;
    sockets[playerId] = socket;
    sendLocks[playerId] = new SemaphoreSlim(1, 1);

    await SendAsync(socket, new ServerMessage("joined", player, "Conectado ao campo de testes."), jsonOptions, sendLocks[playerId]);
    await SendAsync(socket, new ServerMessage("world_state", Players: players.Values.ToArray()), jsonOptions, sendLocks[playerId]);
    await BroadcastAsync(new ServerMessage("player_moved", player), sockets, sendLocks, jsonOptions, playerId);
    await BroadcastAsync(new ServerMessage("system", null, $"{player.Name} entrou no mundo."), sockets, sendLocks, jsonOptions, playerId);

    var buffer = new byte[4096];
    try
    {
        while (socket.State == WebSocketState.Open)
        {
            using var stream = new MemoryStream();
            WebSocketReceiveResult result;
            do
            {
                result = await socket.ReceiveAsync(new ArraySegment<byte>(buffer), CancellationToken.None);
                if (result.MessageType == WebSocketMessageType.Close) break;
                if (result.MessageType != WebSocketMessageType.Text) continue;
                stream.Write(buffer, 0, result.Count);
                if (stream.Length > 4096) throw new InvalidDataException("Message too large");
            } while (!result.EndOfMessage);

            if (result.MessageType == WebSocketMessageType.Close) break;
            if (stream.Length == 0) continue;

            ClientMessage? message;
            try
            {
                message = JsonSerializer.Deserialize<ClientMessage>(stream.ToArray(), jsonOptions);
            }
            catch (JsonException)
            {
                await SendAsync(socket, new ServerMessage("error", null, "Mensagem JSON inválida."), jsonOptions, sendLocks[playerId]);
                continue;
            }

            if (message is null) continue;
            if (message.Type == "move")
            {
                var targetX = message.X;
                var targetY = message.Y;
                if (targetX is null || targetY is null ||
                    targetX.Value < -100 || targetX.Value > 100 || targetY.Value < -100 || targetY.Value > 100 ||
                    Math.Abs(targetX.Value - player.X) > 10 || Math.Abs(targetY.Value - player.Y) > 10)
                {
                    await SendAsync(socket, new ServerMessage("error", null, "Movimento recusado pelo servidor."), jsonOptions, sendLocks[playerId]);
                    continue;
                }

                player = player with { X = targetX.Value, Y = targetY.Value };
                players[playerId] = player;
                await BroadcastAsync(new ServerMessage("player_moved", player), sockets, sendLocks, jsonOptions);
            }
            else if (message.Type == "chat")
            {
                var text = (message.Text ?? "").Trim();
                if (text.Length is < 1 or > 180)
                {
                    await SendAsync(socket, new ServerMessage("error", null, "A mensagem deve ter entre 1 e 180 caracteres."), jsonOptions, sendLocks[playerId]);
                    continue;
                }
                await BroadcastAsync(new ServerMessage("chat", player, text), sockets, sendLocks, jsonOptions);
            }
            else
            {
                await SendAsync(socket, new ServerMessage("error", null, "Comando desconhecido."), jsonOptions, sendLocks[playerId]);
            }
        }
    }
    catch (WebSocketException)
    {
        // A desconexão de rede é tratada pelo bloco finally.
    }
    catch (InvalidDataException)
    {
        await SendAsync(socket, new ServerMessage("error", null, "Mensagem excedeu o limite permitido."), jsonOptions, sendLocks[playerId]);
    }
    finally
    {
        sockets.TryRemove(playerId, out _);
        players.TryRemove(playerId, out _);
        sendLocks.TryRemove(playerId, out _);
        if (socket.State == WebSocketState.Open || socket.State == WebSocketState.CloseReceived)
        {
            try { await socket.CloseAsync(WebSocketCloseStatus.NormalClosure, "Disconnected", CancellationToken.None); }
            catch (WebSocketException) { }
        }
        await BroadcastAsync(new ServerMessage("player_left", player), sockets, sendLocks, jsonOptions);
        await BroadcastAsync(new ServerMessage("system", null, $"{player.Name} saiu do mundo."), sockets, sendLocks, jsonOptions);
    }
});

app.Run();

static async Task SendAsync(WebSocket socket, ServerMessage message, JsonSerializerOptions options, SemaphoreSlim gate)
{
    await gate.WaitAsync();
    try
    {
        if (socket.State != WebSocketState.Open) return;
        var bytes = JsonSerializer.SerializeToUtf8Bytes(message, options);
        await socket.SendAsync(new ArraySegment<byte>(bytes), WebSocketMessageType.Text, true, CancellationToken.None);
    }
    finally { gate.Release(); }
}

static async Task BroadcastAsync(ServerMessage message, ConcurrentDictionary<string, WebSocket> sockets,
    ConcurrentDictionary<string, SemaphoreSlim> sendLocks, JsonSerializerOptions options, string? exceptId = null)
{
    foreach (var entry in sockets)
    {
        if (entry.Key == exceptId || entry.Value.State != WebSocketState.Open || !sendLocks.TryGetValue(entry.Key, out var gate)) continue;
        try { await SendAsync(entry.Value, message, options, gate); }
        catch (WebSocketException) { }
    }
}

record PlayerState(string Id, string Name, float X, float Y, int Hp, int MaxHp);
record ClientMessage(string Type, float? X = null, float? Y = null, string? Text = null);
record ServerMessage(string Type, PlayerState? Player = null, string? Message = null, PlayerState[]? Players = null);
