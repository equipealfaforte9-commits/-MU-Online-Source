namespace MuOnline.GameCore.Accounts;

public sealed record Account(
    Guid AccountId,
    string Username,
    DateTimeOffset CreatedAt);
