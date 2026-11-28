namespace MuOnline.GameCore.World;

/// <summary>
/// Position in the server-authoritative world coordinate system.
/// Units are abstract world units; the client must not define movement outcomes.
/// </summary>
public readonly record struct WorldPosition(float X, float Y, float Z)
{
    public bool IsFinite =>
        float.IsFinite(X) &&
        float.IsFinite(Y) &&
        float.IsFinite(Z);

    public float DistanceTo(WorldPosition other)
    {
        var dx = X - other.X;
        var dy = Y - other.Y;
        var dz = Z - other.Z;

        return MathF.Sqrt((dx * dx) + (dy * dy) + (dz * dz));
    }
}
