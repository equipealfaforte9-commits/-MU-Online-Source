using System.Security.Cryptography;
using System.Text;

namespace MuOnline.GameCore.Sessions;

/// <summary>
/// Issues opaque bearer tokens and stores only their SHA-256 digests.
/// This process-local implementation is a foundation, not a distributed session store.
/// </summary>
public sealed class SessionTokenService
{
    private readonly object _sync = new();
    private readonly Dictionary<string, SessionTokenRecord> _tokensByDigest = new(StringComparer.Ordinal);
    private readonly TimeProvider _timeProvider;
    private readonly TimeSpan _lifetime;

    public SessionTokenService(TimeProvider? timeProvider = null, TimeSpan? lifetime = null)
    {
        _timeProvider = timeProvider ?? TimeProvider.System;
        _lifetime = lifetime ?? TimeSpan.FromHours(12);

        if (_lifetime <= TimeSpan.Zero || _lifetime > TimeSpan.FromDays(30))
        {
            throw new ArgumentOutOfRangeException(nameof(lifetime), "Token lifetime must be greater than zero and at most 30 days.");
        }
    }

    public IssuedSessionToken Issue(Guid accountId)
    {
        if (accountId == Guid.Empty)
        {
            throw new ArgumentException("Account ID cannot be empty.", nameof(accountId));
        }

        var token = Convert.ToBase64String(RandomNumberGenerator.GetBytes(32))
            .TrimEnd('=')
            .Replace('+', '-')
            .Replace('/', '_');
        var digest = ComputeDigest(token);
        var expiresAt = _timeProvider.GetUtcNow().Add(_lifetime);

        lock (_sync)
        {
            _tokensByDigest[digest] = new SessionTokenRecord(accountId, expiresAt);
        }

        return new IssuedSessionToken(token, expiresAt);
    }

    public bool TryValidate(string? token, out Guid accountId)
    {
        accountId = Guid.Empty;
        if (string.IsNullOrWhiteSpace(token))
        {
            return false;
        }

        var digest = ComputeDigest(token);
        lock (_sync)
        {
            if (!_tokensByDigest.TryGetValue(digest, out var record))
            {
                return false;
            }

            if (record.ExpiresAt <= _timeProvider.GetUtcNow())
            {
                _tokensByDigest.Remove(digest);
                return false;
            }

            accountId = record.AccountId;
            return true;
        }
    }

    public bool Revoke(string? token)
    {
        if (string.IsNullOrWhiteSpace(token))
        {
            return false;
        }

        var digest = ComputeDigest(token);
        lock (_sync)
        {
            return _tokensByDigest.Remove(digest);
        }
    }

    private static string ComputeDigest(string token) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));

    private sealed record SessionTokenRecord(Guid AccountId, DateTimeOffset ExpiresAt);
}

public sealed record IssuedSessionToken(string Token, DateTimeOffset ExpiresAt);
