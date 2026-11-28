using MuOnline.GameCore.Sessions;
using Xunit;

namespace MuOnline.GameCore.Tests.Sessions;

public sealed class SessionRegistryTests
{
    [Fact]
    public void CreatesAndRetrievesSession()
    {
        var registry = new SessionRegistry();
        var accountId = Guid.NewGuid();
        var now = DateTimeOffset.UtcNow;

        var created = registry.TryCreate(accountId, "Knight01", now, out var session);
        var found = registry.TryGet(accountId, out var retrieved);

        Assert.True(created);
        Assert.True(found);
        Assert.NotNull(session);
        Assert.Equal(session, retrieved);
        Assert.Equal("Knight01", session.CharacterName);
    }

    [Fact]
    public void PreventsTwoActiveSessionsForSameAccount()
    {
        var registry = new SessionRegistry();
        var accountId = Guid.NewGuid();
        var now = DateTimeOffset.UtcNow;

        Assert.True(registry.TryCreate(accountId, "Knight01", now, out _));
        Assert.False(registry.TryCreate(accountId, "Wizard01", now, out _));
    }

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    [InlineData("AB")]
    [InlineData("ThisCharacterNameIsTooLong")]
    public void RejectsInvalidCharacterNames(string characterName)
    {
        var registry = new SessionRegistry();

        var created = registry.TryCreate(
            Guid.NewGuid(), characterName, DateTimeOffset.UtcNow, out var session);

        Assert.False(created);
        Assert.Null(session);
    }

    [Fact]
    public void UpdatesHeartbeatButRejectsOlderTimestamp()
    {
        var registry = new SessionRegistry();
        var accountId = Guid.NewGuid();
        var now = DateTimeOffset.UtcNow;

        Assert.True(registry.TryCreate(accountId, "Knight01", now, out var session));
        Assert.True(registry.TryUpdateHeartbeat(accountId, now.AddSeconds(5)));
        Assert.False(registry.TryUpdateHeartbeat(accountId, now.AddSeconds(2)));

        Assert.True(registry.TryGet(accountId, out var current));
        Assert.Equal(now.AddSeconds(5), current!.LastHeartbeatAt);
        Assert.NotNull(session);
    }

    [Fact]
    public void RemovesOnlyMatchingSession()
    {
        var registry = new SessionRegistry();
        var accountId = Guid.NewGuid();

        Assert.True(registry.TryCreate(
            accountId, "Knight01", DateTimeOffset.UtcNow, out var session));

        Assert.False(registry.TryRemove(accountId, Guid.NewGuid()));
        Assert.True(registry.TryRemove(accountId, session!.SessionId));
        Assert.False(registry.TryGet(accountId, out _));
    }
}
