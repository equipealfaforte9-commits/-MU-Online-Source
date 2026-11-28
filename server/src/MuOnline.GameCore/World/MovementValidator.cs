namespace MuOnline.GameCore.World;

/// <summary>
/// Validates movement requests before the authoritative server changes player state.
/// This is a small domain rule, not a complete movement or anti-cheat system.
/// </summary>
public static class MovementValidator
{
    public static bool TryValidate(
        WorldPosition current,
        WorldPosition requested,
        float maximumDistance,
        out WorldPosition accepted)
    {
        accepted = current;

        if (!current.IsFinite ||
            !requested.IsFinite ||
            !float.IsFinite(maximumDistance) ||
            maximumDistance <= 0)
        {
            return false;
        }

        var distance = current.DistanceTo(requested);

        if (!float.IsFinite(distance) || distance > maximumDistance)
        {
            return false;
        }

        accepted = requested;
        return true;
    }
}
