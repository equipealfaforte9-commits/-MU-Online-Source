using Npgsql;

namespace MuOnline.GameCore.Accounts;

public sealed class AccountAlreadyExistsException()
    : Exception("An account with this username already exists.")
{
}

/// <summary>Database access for account credentials. Passwords are stored only as hashes.</summary>
public sealed class AccountRepository(NpgsqlDataSource dataSource)
{
    public async Task<Account> CreateAsync(
        Guid accountId,
        string username,
        string passwordHash,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
            INSERT INTO game_accounts (account_id, username, password_hash)
            VALUES (@account_id, @username, @password_hash)
            RETURNING account_id, username, created_at;
            """;

        await using var command = dataSource.CreateCommand(sql);
        command.Parameters.AddWithValue("account_id", accountId);
        command.Parameters.AddWithValue("username", username);
        command.Parameters.AddWithValue("password_hash", passwordHash);

        try
        {
            await using var reader = await command.ExecuteReaderAsync(cancellationToken);
            await reader.ReadAsync(cancellationToken);
            return new Account(
                reader.GetGuid(0),
                reader.GetString(1),
                new DateTimeOffset(DateTime.SpecifyKind(reader.GetFieldValue<DateTime>(2), DateTimeKind.Utc)));
        }
        catch (PostgresException exception) when (exception.SqlState == PostgresErrorCodes.UniqueViolation)
        {
            throw new AccountAlreadyExistsException();
        }
    }

    public async Task<AccountCredential?> FindByUsernameAsync(
        string username,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT account_id, username, password_hash, created_at
            FROM game_accounts
            WHERE username = @username;
            """;

        await using var command = dataSource.CreateCommand(sql);
        command.Parameters.AddWithValue("username", username);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        if (!await reader.ReadAsync(cancellationToken))
            return null;

        return new AccountCredential(
            reader.GetGuid(0),
            reader.GetString(1),
            reader.GetString(2),
            new DateTimeOffset(DateTime.SpecifyKind(reader.GetFieldValue<DateTime>(3), DateTimeKind.Utc)));
    }
}
