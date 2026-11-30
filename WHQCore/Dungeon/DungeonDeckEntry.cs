using WHQCore.Adventures;
using WHQCore.Models.Enums;

namespace WHQCore.Dungeon;

public class DungeonDeckEntry
{
    public DungeonCard Card { get; init; } = null!;

    public EventGenerationResult? Event { get; set; }
}