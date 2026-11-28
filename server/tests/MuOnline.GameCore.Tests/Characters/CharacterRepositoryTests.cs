using MuOnline.GameCore.Accounts;
using MuOnline.GameCore.Characters;
using Npgsql;
using Xunit;

namespace MuOnline.GameCore.Tests.Characters;

public sealed class CharacterRepositoryTests
{
    private static readonly string ConnectionString =
        Environment.GetEnvironmentVariable("MU_TEST_DATABASE")
        ?? throw new InvalidOperationException("MU_TEST_DATABASE is required for database integration tests.");

    private static async Task<Guid> CreateAccountAsync(NpgsqlDataSource dataSource)
    {
        var accountId = Guid.NewGuid();
        var username = $"test_{Guid.NewGuid():N}"[..16];
        await new AccountRepository(dataSource).CreateAsync(accountId, username, "test-only-password-hash");
        return accountId;
    }

    [Fact]
    public async Task CreatesAndReadsCharacterOnlyForOwningAccount()
    {
        await using var dataSource = NpgsqlDataSource.Create(ConnectionString);
        var repository = new CharacterRepository(dataSource);
        var accountId = await CreateAccountAsync(dataSource);
        var name = $"DK{Guid.NewGuid():N}"[..10];

        var created = await repository.CreateAsync(accountId, name, CharacterClass.DarkKnight);
        var loaded = await repository.FindByIdAsync(accountId, created.CharacterId);
        var otherAccountLookup = await repository.FindByIdAsync(Guid.NewGuid(), created.CharacterId);

        Assert.NotNull(loaded);
        Assert.Equal(created.CharacterId, loaded.CharacterId);
        Assert.Equal(accountId, loaded.AccountId);
        Assert.Equal(CharacterClass.DarkKnight, loaded.Class);
        Assert.Null(otherAccountLookup);
    }

    [Fact]
    public async Task ListsOnlyCharactersForRequestedAccount()
    {
        await using var dataSource = NpgsqlDataSource.Create(ConnectionString);
        var repository = new CharacterRepository(dataSource);
        var accountId = await CreateAccountAsync(dataSource);
        var otherAccountId = await CreateAccountAsync(dataSource);

        await repository.CreateAsync(accountId, $"WZ{Guid.NewGuid():N}"[..10], CharacterClass.DarkWizard);
        await repository.CreateAsync(otherAccountId, $"EL{Guid.NewGuid():N}"[..10], CharacterClass.FairyElf);

        var characters = await repository.ListByAccountAsync(accountId);

        Assert.Single(characters);
        Assert.Equal(accountId, characters[0].AccountId);
    }

    [Fact]
    public async Task RejectsInvalidCharacterNameBeforeDatabaseWrite()
    {
        await using var dataSource = NpgsqlDataSource.Create(ConnectionString);
        var repository = new CharacterRepository(dataSource);

        await Assert.ThrowsAsync<ArgumentException>(() =>
            repository.CreateAsync(Guid.NewGuid(), "Invalid Name", CharacterClass.DarkKnight));
    }
}
