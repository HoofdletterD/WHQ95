namespace WHQCore.Adventures;

public class TableEventGenerationResult
{
    public string Type { get; init; } = string.Empty;

    public string EventName { get; init; } = string.Empty;

    public string Description { get; init; } = string.Empty;

    public int BattleLevel { get; init; }

    public int D66Roll { get; init; }

    public List<TableMonsterResult> Monsters { get; init; } = [];
}

public class TableMonsterResult
{
    public string MonsterProfileId { get; init; } = string.Empty;

    public string Quantity { get; init; } = string.Empty;
}
