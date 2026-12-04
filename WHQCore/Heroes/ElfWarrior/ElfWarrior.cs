using WHQCore.Cards.Equipment;
using WHQCore.Cards.MagicItems.RolePlayBookTables;
using WHQCore.Logic;
using WHQCore.Models;
using WHQCore.Models.Enums;

namespace WHQCore.Heroes.ElfWarrior;

public class ElfWarrior : HeroBase
{
    private readonly ElfWarriorProgressionService _progressionService = new();
    protected override IHeroProgression ProgressionService => _progressionService;

    public ElfWarrior(string name) : base(name, "Elf Warrior")
    {
        Character.HeroCode = HeroCode.E;
        SetBaseStats();
        ApplyStartingSkills();
        ApplyStartingEquipment();
    }

    protected virtual void SetBaseStats()
    {
        var result = DiceRoller.RollD6WithRerollIfOne(out _, out _);
        Character.StartingWounds = result.Total + 7;
        Character.CurrentWounds = Character.StartingWounds;
        Character.GetRollDetails()["Wounds"] = result.ToString();
        Character.Gold = 0;

        Character.BattleLevel = 1;
        Character.Title = "Novice";
        Character.Movement = 4;
        Character.WeaponSkill = 4;
        Character.BallisticSkill = "4+";
        Character.Strength = 3;
        Character.DamageDice = 1;
        Character.Toughness = 3;
        Character.Initiative = 6;
        Character.Attacks = 1;
        Character.Willpower = 2;
        Character.EscapePinning = "Auto";
    }

    public override void ApplyStartingSkills()
    {
        Character.Skills.Add(ElfWarriorSkillsLibrary.Dodge);
    }

    public override void ApplyStartingEquipment()
    {
        Character.Equipment.Add(HeroStartingEquipmentLibrary.Sword);
        Character.Equipment.Add(HeroStartingEquipmentLibrary.ElfBow);
        Character.Equipment.Add(HeroStartingEquipmentLibrary.HealingPotion);
    }
}