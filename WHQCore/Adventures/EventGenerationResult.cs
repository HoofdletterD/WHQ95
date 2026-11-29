namespace WHQCore.Adventures;

public class EventGenerationResult
{
    public string EventName { get; init; } = string.Empty;

    public int? BattleLevel { get; init; }

    public int? D66Roll { get; init; }

    public string Description { get; init; } = string.Empty;

    public bool IsMonsterEncounter { get; init; }

    public List<EncounterMonster> Monsters { get; init; } = [];
}