using MuOnline.GameCore.World;
using Xunit;

namespace MuOnline.GameCore.Tests.World;

public sealed class MovementValidatorTests
{
    [Fact]
    public void AcceptsMovementWithinAllowedDistance()
    {
        var current = new WorldPosition(0, 0, 0);
        var requested = new WorldPosition(3, 4, 0);

        var accepted = MovementValidator.TryValidate(
            current, requested, 5, out var result);

        Assert.True(accepted);
        Assert.Equal(requested, result);
    }

    [Fact]
    public void RejectsMovementBeyondAllowedDistance()
    {
        var current = new WorldPosition(0, 0, 0);
        var requested = new WorldPosition(6, 0, 0);

        var accepted = MovementValidator.TryValidate(
            current, requested, 5, out var result);

        Assert.False(accepted);
        Assert.Equal(current, result);
    }

    [Fact]
    public void RejectsNonFiniteCoordinates()
    {
        var current = new WorldPosition(0, 0, 0);
        var requested = new WorldPosition(float.NaN, 0, 0);

        var accepted = MovementValidator.TryValidate(
            current, requested, 5, out var result);

        Assert.False(accepted);
        Assert.Equal(current, result);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(float.NaN)]
    [InlineData(float.PositiveInfinity)]
    public void RejectsInvalidMaximumDistance(float maximumDistance)
    {
        var current = new WorldPosition(0, 0, 0);
        var requested = new WorldPosition(1, 0, 0);

        var accepted = MovementValidator.TryValidate(
            current, requested, maximumDistance, out var result);

        Assert.False(accepted);
        Assert.Equal(current, result);
    }
}
