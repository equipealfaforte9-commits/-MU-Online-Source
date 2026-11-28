namespace MuOnline.GameCore.Characters;

public sealed record GameCharacter(
    Guid CharacterId,
    Guid AccountId,
    string Name,
    CharacterClass Class,
    int Level,
    long Experience,
    int MapId,
    float PositionX,
    float PositionY,
    float PositionZ,
    DateTimeOffset CreatedAt);
