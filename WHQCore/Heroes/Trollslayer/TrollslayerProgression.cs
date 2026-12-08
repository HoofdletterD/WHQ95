using WHQCore.Models;

namespace WHQCore.Heroes.Trollslayer;

public class TrollslayerLevelProgression : ILevelProgression
{
    public int Level { get; set; }
    public string? Title { get; set; } = "";
    public int? Movement { get; }
    public int? WeaponSkill { get; set; }
    public string? BallisticSkill { get; set; }
    public int? Strength { get; set; }
    public int? DamageDice { get; set; }
    public int? Toughness { get; set; }
    public int? Initiative { get; set; }
    public int? Attacks { get; set; }
    public int? Willpower { get; set; }
    public int? Luck { get; set; }
    public string? EscapePinning { get; set; }
    public bool GainsRandomSkill { get; set; }
    public bool GainsWoundRoll { get; set; }
    public bool GainsRandomSpell { get; set; }
}

public static class TrollslayerProgressionTable
{
    public static readonly Dictionary<int, ILevelProgression> Progression = new()
    {
        [2] = new TrollslayerLevelProgression
        {
            Level = 2,
            Title = "Trollslayer",
            WeaponSkill = 4,
            BallisticSkill = "4+",
            Strength = 3,
            DamageDice = 1,
            Toughness = 4,
            GainsWoundRoll = true,
            Initiative = 2,
            Attacks = 2,
            Luck = 1,
            Willpower = 5,
            GainsRandomSkill = true,
            EscapePinning = "6+"
        },

        [3] = new TrollslayerLevelProgression
        {
            Level = 3,
            Title = "Trollslayer",
            WeaponSkill = 4,
            BallisticSkill = "4+",
            Strength = 4,
            DamageDice = 1,
            Toughness = 4,
            GainsWoundRoll = true,
            Initiative = 3,
            Attacks = 2,
            Luck = 2,
            Willpower = 6,
            GainsRandomSkill = false,
            EscapePinning = "6+"
        },

        [4] = new TrollslayerLevelProgression
        {
            Level = 4,
            Title = "Giantslayer",
            WeaponSkill = 5,
            BallisticSkill = "4+",
            Strength = 4,
            DamageDice = 2,
            Toughness = 4,
            GainsWoundRoll = true,
            Initiative = 3,
            Attacks = 2,
            Luck = 2,
            Willpower = 6,
            GainsRandomSkill = true,
            EscapePinning = "6+"
        },

        [5] = new TrollslayerLevelProgression
        {
            Level = 5,
            Title = "Giantslayer",
            WeaponSkill = 5,
            BallisticSkill = "4+",
            Strength = 4,
            DamageDice = 2,
            Toughness = 5,
            GainsWoundRoll = true,
            Initiative = 3,
            Attacks = 2,
            Luck = 2,
            Willpower = 6,
            GainsRandomSkill = false,
            EscapePinning = "6+"
        },

        [6] = new TrollslayerLevelProgression
        {
            Level = 6,
            Title = "Giantslayer",
            WeaponSkill = 5,
            BallisticSkill = "4+",
            Strength = 4,
            DamageDice = 2,
            Toughness = 5,
            GainsWoundRoll = true,
            Initiative = 3,
            Attacks = 3,
            Luck = 3,
            Willpower = 7,
            GainsRandomSkill = true,
            EscapePinning = "5+"
        },

        [7] = new TrollslayerLevelProgression
        {
            Level = 7,
            Title = "Dragonslayer",
            WeaponSkill = 6,
            BallisticSkill = "4+",
            Strength = 4,
            DamageDice = 2,
            Toughness = 5,
            GainsWoundRoll = false,
            Initiative = 4,
            Attacks = 3,
            Luck = 3,
            Willpower = 7,
            GainsRandomSkill = false,
            EscapePinning = "5+"
        },

        [8] = new TrollslayerLevelProgression
        {
            Level = 8,
            Title = "Dragonslayer",
            WeaponSkill = 6,
            BallisticSkill = "4+",
            Strength = 4,
            DamageDice = 2,
            Toughness = 5,
            GainsWoundRoll = false,
            Initiative = 4,
            Attacks = 4,
            Luck = 3,
            Willpower = 7,
            GainsRandomSkill = false,
            EscapePinning = "5+"
        },

        [9] = new TrollslayerLevelProgression
        {
            Level = 9,
            Title = "Dragonslayer",
            WeaponSkill = 7,
            BallisticSkill = "4+",
            Strength = 4,
            DamageDice = 3,
            Toughness = 5,
            GainsWoundRoll = true,
            Initiative = 5,
            Attacks = 4,
            Luck = 4,
            Willpower = 8,
            GainsRandomSkill = true,
            EscapePinning = "5+"
        },

        [10] = new TrollslayerLevelProgression
        {
            Level = 10,
            Title = "Daemonslayer",
            WeaponSkill = 7,
            BallisticSkill = "4+",
            Strength = 4,
            DamageDice = 3,
            Toughness = 5,
            GainsWoundRoll = false,
            Initiative = 5,
            Attacks = 4,
            Luck = 4,
            Willpower = 8,
            GainsRandomSkill = false,
            EscapePinning = "5+"
        }
    };
}