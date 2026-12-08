using WHQCore.Libraries.Equipment;
using WHQCore.Logic;
using WHQCore.Models;
using WHQCore.Models.Enums;

namespace WHQCore.Heroes.Trollslayer;

public class Trollslayer : HeroBase
{
    private readonly TrollslayerProgressionService _progressionService = new();
    protected override IHeroProgression ProgressionService => _progressionService;

    public Trollslayer(string name) : base(name, "Trollslayer")

    {
        Character.HeroCode = HeroCode.S;
        SetBaseStats();
        ApplyStartingSkills();
        ApplyStartingEquipment();
    }

    protected virtual void SetBaseStats()
    {
        var result = DiceRoller.RollD6WithRerollIfOne(out _, out _);
        Character.StartingWounds = result.Total + 10;
        Character.CurrentWounds = Character.StartingWounds;
        Character.GetRollDetails()["Wounds"] = result.ToString();
        Character.Gold = 0;
        Character.MaxGold = DiceRoller.RollD6() switch
        {
            1 => 1000,
            2 or 3 or 4 => 2000,
            5 => 3000,
            6 => 4000,
            _ => throw new InvalidOperationException("Invalid gold cap roll.")
        };

        Character.BattleLevel = 1;
        Character.Title = "Slayer";
        Character.Movement = 4;
        Character.WeaponSkill = 4;
        Character.BallisticSkill = "4+";
        Character.Strength = 3;
        Character.DamageDice = 1;
        Character.Toughness = 4;
        Character.Initiative = 2;
        Character.Attacks = 1;
        Character.Willpower = 5;
        Character.Luck = 1;
        Character.EscapePinning = "6+";
    }

    public override void ApplyStartingSkills()
    {
        Character.Skills.Add(TrollslayerSkillsLibrary.Slayer);
    }

    public override void ApplyStartingEquipment()
    {
        Character.Equipment.Add(HeroStartingEquipmentLibrary.RuneAxe);
    }
}