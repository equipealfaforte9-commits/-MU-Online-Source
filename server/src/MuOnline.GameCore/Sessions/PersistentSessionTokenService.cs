using System.Security.Cryptography;
using System.Text;
using Npgsql;

namespace MuOnline.GameCore.Sessions;

/// <summary>
/// PostgreSQL-backed opaque bearer sessions. Only SHA-256 digests are persisted.
/// </summary>
public sealed class PersistentSessionTokenService(
    NpgsqlDataSource dataSource,
    TimeProvider? timeProvider = null,
    TimeSpan? lifetime = null)
{
    private readonly TimeProvider _clock = timeProvider ?? TimeProvider.System;
    private readonly TimeSpan _lifetime = lifetime ?? TimeSpan.FromHours(12);

    public async Task<IssuedSessionToken> IssueAsync(
        Guid accountId,
        CancellationToken cancellationToken = default)
    {
        if (accountId == Guid.Empty)
            throw new ArgumentException("Account ID cannot be empty.", nameof(accountId));
        ValidateLifetime();

        var token = Convert.ToBase64String(RandomNumberGenerator.GetBytes(32))
            .TrimEnd('=').Replace('+', '-').Replace('/', '_');
        var expiresAt = _clock.GetUtcNow().Add(_lifetime);
        var digest = ComputeDigest(token);

        const string sql = """
            INSERT INTO game_sessions (session_id, account_id, token_digest, expires_at)
            VALUES (@session_id, @account_id, @token_digest, @expires_at);
            """;
        await using var command = dataSource.CreateCommand(sql);
        command.Parameters.AddWithValue("session_id", Guid.NewGuid());
        command.Parameters.AddWithValue("account_id", accountId);
        command.Parameters.AddWithValue("token_digest", digest);
        command.Parameters.AddWithValue("expires_at", expiresAt);
        await command.ExecuteNonQueryAsync(cancellationToken);

        return new IssuedSessionToken(token, expiresAt);
    }

    public async Task<Guid?> ValidateAsync(
        string? token,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(token) || token.Length > 128)
            return null;

        const string sql = """
            SELECT account_id
            FROM game_sessions
            WHERE token_digest = @token_digest
              AND revoked_at IS NULL
              AND expires_at > @now;
            """;
        await using var command = dataSource.CreateCommand(sql);
        command.Parameters.AddWithValue("token_digest", ComputeDigest(token));
        command.Parameters.AddWithValue("now", _clock.GetUtcNow());
        var result = await command.ExecuteScalarAsync(cancellationToken);
        return result is Guid accountId ? accountId : null;
    }

    public async Task<bool> RevokeAsync(
        string? token,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(token) || token.Length > 128)
            return false;

        const string sql = """
            UPDATE game_sessions
            SET revoked_at = @now
            WHERE token_digest = @token_digest
              AND revoked_at IS NULL;
            """;
        await using var command = dataSource.CreateCommand(sql);
        command.Parameters.AddWithValue("now", _clock.GetUtcNow());
        command.Parameters.AddWithValue("token_digest", ComputeDigest(token));
        return await command.ExecuteNonQueryAsync(cancellationToken) == 1;
    }

    private void ValidateLifetime()
    {
        if (_lifetime <= TimeSpan.Zero || _lifetime > TimeSpan.FromDays(30))
            throw new InvalidOperationException("Session lifetime must be greater than zero and at most 30 days.");
    }

    private static string ComputeDigest(string token) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
}
