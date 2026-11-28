using MuOnline.GameCore.Accounts;
using MuOnline.GameCore.Sessions;
using Npgsql;
using Xunit;

namespace MuOnline.GameCore.Tests.Sessions;

public sealed class PersistentSessionTokenServiceTests
{
    private static readonly string ConnectionString =
        Environment.GetEnvironmentVariable("MU_TEST_DATABASE")
        ?? throw new InvalidOperationException("MU_TEST_DATABASE is required for database integration tests.");

    private static async Task<Guid> CreateAccountAsync(NpgsqlDataSource dataSource)
    {
        var accountId = Guid.NewGuid();
        var username = $"sess_{Guid.NewGuid():N}"[..16];
        await new AccountRepository(dataSource).CreateAsync(accountId, username, "test-only-password-hash");
        return accountId;
    }

    [Fact]
    public async Task SessionSurvivesServiceRecreationAndCanBeRevoked()
    {
        await using var dataSource = NpgsqlDataSource.Create(ConnectionString);
        var accountId = await CreateAccountAsync(dataSource);
        var firstService = new PersistentSessionTokenService(dataSource);
        var issued = await firstService.IssueAsync(accountId);

        var secondService = new PersistentSessionTokenService(dataSource);
        Assert.Equal(accountId, await secondService.ValidateAsync(issued.Token));
        Assert.True(await secondService.RevokeAsync(issued.Token));
        Assert.Null(await firstService.ValidateAsync(issued.Token));
        Assert.False(await secondService.RevokeAsync(issued.Token));
    }

    [Fact]
    public async Task RejectsUnknownEmptyAndOverlongTokens()
    {
        await using var dataSource = NpgsqlDataSource.Create(ConnectionString);
        var service = new PersistentSessionTokenService(dataSource);

        Assert.Null(await service.ValidateAsync(null));
        Assert.Null(await service.ValidateAsync(""));
        Assert.Null(await service.ValidateAsync(new string('x', 129)));
        Assert.False(await service.RevokeAsync(new string('x', 129)));
    }

    [Fact]
    public async Task ExpiredSessionIsRejected()
    {
        await using var dataSource = NpgsqlDataSource.Create(ConnectionString);
        var accountId = await CreateAccountAsync(dataSource);
        var clock = new ManualTimeProvider(DateTimeOffset.Parse("2026-01-01T00:00:00Z"));
        var service = new PersistentSessionTokenService(dataSource, clock, TimeSpan.FromMinutes(5));
        var issued = await service.IssueAsync(accountId);

        clock.Advance(TimeSpan.FromMinutes(5));

        Assert.Null(await service.ValidateAsync(issued.Token));
    }

    private sealed class ManualTimeProvider(DateTimeOffset initialTime) : TimeProvider
    {
        private DateTimeOffset _utcNow = initialTime;
        public override DateTimeOffset GetUtcNow() => _utcNow;
        public void Advance(TimeSpan duration) => _utcNow = _utcNow.Add(duration);
    }
}
