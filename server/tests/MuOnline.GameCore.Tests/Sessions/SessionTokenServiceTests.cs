using MuOnline.GameCore.Sessions;
using Xunit;

namespace MuOnline.GameCore.Tests.Sessions;

public sealed class SessionTokenServiceTests
{
    [Fact]
    public void IssuesOpaqueTokenAndValidatesOwningAccount()
    {
        var accountId = Guid.NewGuid();
        var service = new SessionTokenService();

        var issued = service.Issue(accountId);

        Assert.False(string.IsNullOrWhiteSpace(issued.Token));
        Assert.DoesNotContain("=", issued.Token);
        Assert.True(service.TryValidate(issued.Token, out var resolvedAccountId));
        Assert.Equal(accountId, resolvedAccountId);
    }

    [Fact]
    public void RejectsUnknownAndEmptyTokens()
    {
        var service = new SessionTokenService();

        Assert.False(service.TryValidate(null, out _));
        Assert.False(service.TryValidate("", out _));
        Assert.False(service.TryValidate("not-a-session-token", out _));
    }

    [Fact]
    public void RevokedTokenCanNoLongerBeUsed()
    {
        var service = new SessionTokenService();
        var issued = service.Issue(Guid.NewGuid());

        Assert.True(service.Revoke(issued.Token));
        Assert.False(service.TryValidate(issued.Token, out _));
        Assert.False(service.Revoke(issued.Token));
    }

    [Fact]
    public void ExpiredTokenIsRejected()
    {
        var clock = new ManualTimeProvider(DateTimeOffset.Parse("2026-01-01T00:00:00Z"));
        var service = new SessionTokenService(clock, TimeSpan.FromMinutes(5));
        var issued = service.Issue(Guid.NewGuid());

        clock.Advance(TimeSpan.FromMinutes(5));

        Assert.False(service.TryValidate(issued.Token, out _));
    }

    [Fact]
    public void RejectsEmptyAccountId()
    {
        var service = new SessionTokenService();

        Assert.Throws<ArgumentException>(() => service.Issue(Guid.Empty));
    }

    private sealed class ManualTimeProvider(DateTimeOffset initialTime) : TimeProvider
    {
        private DateTimeOffset _utcNow = initialTime;

        public override DateTimeOffset GetUtcNow() => _utcNow;

        public void Advance(TimeSpan duration) => _utcNow = _utcNow.Add(duration);
    }
}
