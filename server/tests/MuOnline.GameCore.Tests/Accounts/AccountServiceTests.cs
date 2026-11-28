using Microsoft.AspNetCore.Identity;
using MuOnline.GameCore.Accounts;
using Npgsql;
using Xunit;

namespace MuOnline.GameCore.Tests.Accounts;

public sealed class AccountServiceTests
{
    private static readonly string ConnectionString =
        Environment.GetEnvironmentVariable("MU_TEST_DATABASE")
        ?? throw new InvalidOperationException("MU_TEST_DATABASE is required for database integration tests.");

    private static AccountService CreateService(NpgsqlDataSource dataSource) =>
        new(new AccountRepository(dataSource), new PasswordHasher<AccountIdentity>());

    [Fact]
    public async Task RegistersAndAuthenticatesAccountWithoutStoringPlainPassword()
    {
        await using var dataSource = NpgsqlDataSource.Create(ConnectionString);
        var service = CreateService(dataSource);
        var username = $"user_{Guid.NewGuid():N}"[..15];
        const string password = "StrongPass123!";

        var account = await service.RegisterAsync(username, password);
        var authenticated = await service.AuthenticateAsync(username.ToUpperInvariant(), password);
        var rejected = await service.AuthenticateAsync(username, "WrongPassword123!");

        Assert.Equal(username, account.Username);
        Assert.NotNull(authenticated);
        Assert.Equal(account.AccountId, authenticated.AccountId);
        Assert.Null(rejected);

        var stored = await new AccountRepository(dataSource).FindByUsernameAsync(username);
        Assert.NotNull(stored);
        Assert.NotEqual(password, stored.PasswordHash);
    }

    [Fact]
    public async Task RejectsDuplicateUsernameIgnoringCase()
    {
        await using var dataSource = NpgsqlDataSource.Create(ConnectionString);
        var service = CreateService(dataSource);
        var username = $"dup_{Guid.NewGuid():N}"[..15];

        await service.RegisterAsync(username, "StrongPass123!");

        await Assert.ThrowsAsync<AccountAlreadyExistsException>(() =>
            service.RegisterAsync(username.ToUpperInvariant(), "AnotherPass123!"));
    }

    [Theory]
    [InlineData("ab")]
    [InlineData("bad name")]
    [InlineData("user@example.com")]
    public async Task RejectsInvalidUsername(string username)
    {
        await using var dataSource = NpgsqlDataSource.Create(ConnectionString);
        var service = CreateService(dataSource);

        await Assert.ThrowsAsync<ArgumentException>(() =>
            service.RegisterAsync(username, "StrongPass123!"));
    }

    [Theory]
    [InlineData("short")]
    [InlineData("")]
    public async Task RejectsWeakPassword(string password)
    {
        await using var dataSource = NpgsqlDataSource.Create(ConnectionString);
        var service = CreateService(dataSource);

        await Assert.ThrowsAsync<ArgumentException>(() =>
            service.RegisterAsync($"usr_{Guid.NewGuid():N}"[..12], password));
    }
}
