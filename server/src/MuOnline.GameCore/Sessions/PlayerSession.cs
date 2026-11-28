namespace MuOnline.GameCore.Sessions;

/// <summary>
/// Represents an authenticated player's temporary presence in one server process.
/// This record is intentionally in-memory only; durable account storage is a later step.
/// </summary>
public sealed record PlayerSession(
    Guid SessionId,
    Guid AccountId,
    string CharacterName,
    DateTimeOffset CreatedAt,
    DateTimeOffset LastHeartbeatAt);
