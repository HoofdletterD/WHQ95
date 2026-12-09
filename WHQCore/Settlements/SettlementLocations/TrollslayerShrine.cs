namespace WHQCore.Settlements.SettlementLocations;

public static class TrollslayerShrine
{
    public static readonly List<TrollslayerShrineDonationTableEntry> DonationTable =
    [
        new()
        {
            Roll = "1",
            Result = "No-one in the shrine is impressed. They all have much more to give, and the Trollslayer is thrown out in disgrace. He must leave the shrine immediately."
        },
        new()
        {
            Roll = "2",
            Result = "The other Trollslayers nod sagely at him, acknowledging him as a fellow Slayer."
        },
        new()
        {
            Roll = "3-4",
            Result = "The Trollslayers are impressed, and usher the Trollslayer into the inner chamber of the shrine, where only the most exalted Trollslayers are allowed access. Make one dice roll on the Inner Chamber Table, to see what happens to him there."
        },
        new()
        {
            Roll = "5-6",
            Result = "The Trollslayers are very impressed, and usher the Trollslayer into the inner chamber of the shrine, where only the most exalted Slayers are allowed access. Make two dice rolls on the Inner Chamber Table, to see what happens to him there."
        }
    ];

    public static readonly List<TrollslayerInnerChamberTableEntry> InnerChamberTable =
    [
        new()
        {
            Roll = "1",
            Result = "A Daemonslayer is so taken with the exploits of your Warrior that he offers to paint a particularly impressive tattoo on the Trollslayer's arm. This is a singular honour, and the Trollslayer leaves the shrine feeling even fiercer than usual, ready once more to seek his own death at the hands of a powerful Monster."
        },
        new()
        {
            Roll = "2",
            Result = "A Giantslayer with an amazing orange mohican which puts the quiff of your Trollslayer to shame offers to do the same job to the Trollslayer's hair. Some time later he emerges with a crest to end all crests, a truly fearsome sight to behold. For the next dungeon, any Monsters who roll a 1 to hit the Trollslayer are so frightened by his appearance that they lose the rest of their attacks for that turn. Roll another dice now. If you score a 6, then the violent orange crest of hair is set so hard that its effect is permanent."
        },
        new()
        {
            Roll = "3-5",
            Result = "The Runesmith is at the shrine, on Trollslayer business, and agrees to inscribe a rune on your chosen axe. Roll a dice and see which rune you gain."
        },
        new()
        {
            Roll = "6",
            Result = "Killer blow! A Trollslayer in the inner chamber demonstrates the killer blow attack, lethal in combat. After a few hours' practice, the Trollslayer has mastered the skill to deadly perfection. Every turn, the Trollslayer may nominate a single Attack, before rolling the dice to see whether he hits or not. If he does hit his target with the nominated attack, then he gains an extra follow through attack that turn, resolved immediately, on top of any remaining attacks he may have to make that turn. This attack is resolved just like any other, rolling to hit as usual, etc."
        }
    ];

    public static readonly List<TrollslayerRuneTableEntry> RuneTable =
    [
        new()
        {
            Roll = "1-2",
            RuneName = "Rune of Strength",
            Result = "This adds +1 to the Strength of the Trollslayer for the next adventure, after which the rune fades."
        },
        new()
        {
            Roll = "3-4",
            RuneName = "Rune of Toughness",
            Result = "This adds +1 to the Toughness of the Trollslayer for the next adventure, after which the rune fades."
        },
        new()
        {
            Roll = "5-6",
            RuneName = "Rune of Rage",
            Result = "Once in the next adventure, the Dwarf may ignore any rules for Initiative and pinning, and may move into combat with the biggest Monster in the room, with a move rate of up to twice his normal move. At the end of the adventure, the rune fades."
        }
    ];

    public const string RunePersistenceRule =
        "As soon as you have rolled to see what rune you have gained, roll another dice. If you score a 6, then the rune is permanent, and does not fade at the end of the next adventure. The Rune of Rage may still only be used once in each adventure, however. It is possible to put as many runes of this nature as you wish on a single weapon, as you get them.";
}

public sealed class TrollslayerShrineDonationTableEntry
{
    public string Roll { get; init; } = string.Empty;
    public string Result { get; init; } = string.Empty;
}

public sealed class TrollslayerInnerChamberTableEntry
{
    public string Roll { get; init; } = string.Empty;
    public string Result { get; init; } = string.Empty;
}

public sealed class TrollslayerRuneTableEntry
{
    public string Roll { get; init; } = string.Empty;
    public string RuneName { get; init; } = string.Empty;
    public string Result { get; init; } = string.Empty;
}