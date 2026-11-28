namespace MuOnline.GameCore.Accounts;

/// <summary>Internal authentication data; never serialize this record to clients.</summary>
public sealed record AccountCredential(
    Guid AccountId,
    string Username,
    string PasswordHash,
    DateTimeOffset CreatedAt);
