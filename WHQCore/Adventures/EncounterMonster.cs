using WHQCore.Monsters;

namespace WHQCore.Adventures;

public class EncounterMonster
{
    public string Quantity { get; init; } = string.Empty;

    public MonsterProfile MonsterProfile { get; init; } = null!;
}