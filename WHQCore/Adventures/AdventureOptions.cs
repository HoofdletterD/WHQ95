namespace WHQCore.Adventures;

public class AdventureOptions
{
    public EventGenerationMode EventGenerationMode { get; init; }
        = EventGenerationMode.Cards;

    public int HighestBattleLevel { get; init; } = 1;
}