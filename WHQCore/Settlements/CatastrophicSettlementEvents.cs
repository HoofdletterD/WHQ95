namespace WHQCore.Settlements;

public static class CatastrophicSettlementEvents
{
    public static readonly IReadOnlyList<CatastrophicSettlementEvent> Events =
    [
        new(2, "Settle Down", "Roll 1D6 for each Warrior. The Warrior with the lowest score decides to settle down here. His adventuring career is over."),
        new(3, "Flood", "The nearby river floods the Settlement completely. All the traders and Special Locations shut up shop until the floodwaters cease, forcing the party to leave the Settlement and head for the next adventure immediately."),
        new(4, "Attack", "The Settlement is attacked by a marauding band of Orcs and Goblins, and the Warriors are pressganged into its defence. Roll 1D6 for each Warrior. On 1, the Warrior is killed. On 2, the Warrior is badly wounded and his Starting Wounds are permanently reduced by 1D6. On 3-6, the Warriors fight well and end up six weeks' travel from the Settlement; they may return or enter nearby caves and start their next adventure."),
        new(5, "Hardship", "Times are hard, and goods that are usually easy to come by are now considered luxuries. All prices, including Living Expenses, are multiplied by 4 as long as the Warriors stay in this settlement."),
        new(6, "No Event", "The week passes without anything untoward happening."),
        new(7, "No Event", "The week passes without anything untoward happening."),
        new(8, "No Event", "The week passes without anything untoward happening."),
        new(9, "No Event", "The week passes without anything untoward happening."),
        new(10, "Disease", "The Settlement is struck by a virulent disease. The Warriors may leave immediately or stay and roll 1D6 each. On 1, 2 or 3, that Warrior succumbs to the disease and dies."),
        new(11, "Fire", "The Settlement is set ablaze and is soon burning from end to end. Most of the Settlement is badly damaged, and the Warriors are blamed for the fire and thrown out."),
        new(12, "Plague", "Roll 1D6 for each Warrior. The Warrior with the lowest score is stricken with the plague. If it is not cured, at a cost of 1D6 x 200 gold, the Warrior suffers immense agony and dies.")
    ];

    public static CatastrophicSettlementEvent Resolve(int diceResult) =>
        Events.First(settlementEvent => settlementEvent.DiceResult == diceResult);
}

public sealed record CatastrophicSettlementEvent(
    int DiceResult,
    string EventName,
    string Description);
