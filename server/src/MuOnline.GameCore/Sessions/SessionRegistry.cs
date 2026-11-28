namespace MuOnline.GameCore.Sessions;

/// <summary>
/// Thread-safe, process-local registry enforcing one active session per account.
/// Authentication and persistence are deliberately outside this initial component.
/// </summary>
public sealed class SessionRegistry
{
    private readonly object _sync = new();
    private readonly Dictionary<Guid, PlayerSession> _sessionsByAccount = [];

    public bool TryCreate(
        Guid accountId,
        string characterName,
        DateTimeOffset now,
        out PlayerSession? session)
    {
        session = null;

        if (accountId == Guid.Empty || string.IsNullOrWhiteSpace(characterName))
        {
            return false;
        }

        var normalizedName = characterName.Trim();

        if (normalizedName.Length is < 3 or > 16)
        {
            return false;
        }

        var candidate = new PlayerSession(
            Guid.NewGuid(),
            accountId,
            normalizedName,
            now,
            now);

        lock (_sync)
        {
            if (_sessionsByAccount.ContainsKey(accountId))
            {
                return false;
            }

            _sessionsByAccount.Add(accountId, candidate);
            session = candidate;
            return true;
        }
    }

    public bool TryGet(Guid accountId, out PlayerSession? session)
    {
        lock (_sync)
        {
            return _sessionsByAccount.TryGetValue(accountId, out session);
        }
    }

    public bool TryUpdateHeartbeat(Guid accountId, DateTimeOffset heartbeatAt)
    {
        lock (_sync)
        {
            if (!_sessionsByAccount.TryGetValue(accountId, out var current) ||
                heartbeatAt < current.LastHeartbeatAt)
            {
                return false;
            }

            _sessionsByAccount[accountId] = current with
            {
                LastHeartbeatAt = heartbeatAt
            };

            return true;
        }
    }

    public bool TryRemove(Guid accountId, Guid sessionId)
    {
        lock (_sync)
        {
            if (!_sessionsByAccount.TryGetValue(accountId, out var current) ||
                current.SessionId != sessionId)
            {
                return false;
            }

            return _sessionsByAccount.Remove(accountId);
        }
    }
}
