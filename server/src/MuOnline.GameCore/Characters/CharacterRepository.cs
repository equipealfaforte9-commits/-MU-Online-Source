using Npgsql;

namespace MuOnline.GameCore.Characters;

/// <summary>
/// PostgreSQL persistence for characters. The account ID must come from trusted
/// server-side authentication; it must never be accepted as proof from a client.
/// </summary>
public sealed class CharacterRepository(NpgsqlDataSource dataSource)
{
    public async Task<GameCharacter> CreateAsync(
        Guid accountId,
        string name,
        CharacterClass characterClass,
        CancellationToken cancellationToken = default)
    {
        if (accountId == Guid.Empty)
            throw new ArgumentException("Account ID cannot be empty.", nameof(accountId));

        var normalizedName = name?.Trim() ?? string.Empty;
        if (normalizedName.Length is < 3 or > 10 ||
            normalizedName.Any(character => !char.IsAsciiLetterOrDigit(character)))
        {
            throw new ArgumentException(
                "Character name must contain 3 to 10 ASCII letters or digits.", nameof(name));
        }

        var className = characterClass switch
        {
            CharacterClass.DarkKnight => "dark_knight",
            CharacterClass.DarkWizard => "dark_wizard",
            CharacterClass.FairyElf => "fairy_elf",
            _ => throw new ArgumentOutOfRangeException(nameof(characterClass))
        };

        const string sql = """
            INSERT INTO game_characters (account_id, character_name, character_class)
            VALUES (@account_id, @character_name, @character_class)
            RETURNING character_id, account_id, character_name, character_class,
                      level, experience, map_id, position_x, position_y, position_z, created_at;
            """;

        await using var command = dataSource.CreateCommand(sql);
        command.Parameters.AddWithValue("account_id", accountId);
        command.Parameters.AddWithValue("character_name", normalizedName);
        command.Parameters.AddWithValue("character_class", className);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        await reader.ReadAsync(cancellationToken);
        return ReadCharacter(reader);
    }

    public async Task<GameCharacter?> FindByIdAsync(
        Guid accountId,
        Guid characterId,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT character_id, account_id, character_name, character_class,
                   level, experience, map_id, position_x, position_y, position_z, created_at
            FROM game_characters
            WHERE account_id = @account_id AND character_id = @character_id;
            """;

        await using var command = dataSource.CreateCommand(sql);
        command.Parameters.AddWithValue("account_id", accountId);
        command.Parameters.AddWithValue("character_id", characterId);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        return await reader.ReadAsync(cancellationToken) ? ReadCharacter(reader) : null;
    }

    public async Task<IReadOnlyList<GameCharacter>> ListByAccountAsync(
        Guid accountId,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT character_id, account_id, character_name, character_class,
                   level, experience, map_id, position_x, position_y, position_z, created_at
            FROM game_characters
            WHERE account_id = @account_id
            ORDER BY created_at, character_id;
            """;

        await using var command = dataSource.CreateCommand(sql);
        command.Parameters.AddWithValue("account_id", accountId);

        var characters = new List<GameCharacter>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
            characters.Add(ReadCharacter(reader));

        return characters;
    }

    private static GameCharacter ReadCharacter(NpgsqlDataReader reader)
    {
        var characterClass = reader.GetString(3) switch
        {
            "dark_knight" => CharacterClass.DarkKnight,
            "dark_wizard" => CharacterClass.DarkWizard,
            "fairy_elf" => CharacterClass.FairyElf,
            _ => throw new InvalidOperationException("Unknown character class in database.")
        };

        var createdAt = reader.GetFieldValue<DateTime>(10);
        return new GameCharacter(
            reader.GetGuid(0), reader.GetGuid(1), reader.GetString(2), characterClass,
            reader.GetInt32(4), reader.GetInt64(5), reader.GetInt32(6),
            reader.GetFloat(7), reader.GetFloat(8), reader.GetFloat(9),
            new DateTimeOffset(DateTime.SpecifyKind(createdAt, DateTimeKind.Utc)));
    }
}
