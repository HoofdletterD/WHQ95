using WHQCore.Models;
using WHQCore.Models.Enums;

namespace WHQCore.Libraries.Equipment;

public static class HeroStartingEquipmentLibrary
{
    public static EquipmentData WizardsStaff => new(
        "Wizard's Staff",
        "A magical staff for a Wizard. In hand-to-hand combat it suffers -1 to hit and causes 1D6 plus the Wizard's Strength Wounds. While carried it grants +1 Toughness. Once per adventure, re-roll the Wizard's Power in the Power Phase. It can store up to 6 Power tokens.",
        [HeroCode.W],
        trader: [Trader.NoTraderAvailable],
        ruleUsages: [RuleUsage.Rechargeable, RuleUsage.PassiveEffect],
        costBuy: 500,
        costSell: 0,
        stock: 0,
        imagePath: "images/equipment/WizardsStaff.png",
        inventorySlot: InventorySlot.TwoHanded,
        statModifiers: new Dictionary<string, int> { { "Toughness", 1 } });

    public static EquipmentData PotionOfStrength => CreatePotion(
        "Potion of Strength",
        "Drink to gain +1 Strength for one turn. On a further roll of 6, gain an extra +1 Strength for the rest of the adventure.");

    public static EquipmentData PotionOfToughness => CreatePotion(
        "Potion of Toughness",
        "Drink to gain +1 Toughness for one turn. On a further roll of 6, gain an extra +1 Toughness for the rest of the adventure.");

    public static EquipmentData PotionOfBattle => CreatePotion(
        "Potion of Battle",
        "Drink to gain +1 Attack for one turn.");

    public static EquipmentData PotionOfSwiftness => CreatePotion(
        "Potion of Swiftness",
        "Drink to gain +1D6 Movement and automatically break from pinning for one turn.");

    public static EquipmentData PotionOfInstability => CreatePotion(
        "Potion of Instability",
        "For one turn, the drinker is ethereal: cannot be pinned or attacked and cannot attack or cast magic.");

    public static EquipmentData PotionOfFlight => CreatePotion(
        "Potion of Flight",
        "For one turn, fly 1D6+2 squares, ignore obstacles, and do not suffer pinning. If adjacent to a Monster at the end of the flight, attack it.");

    public static EquipmentData Lantern => new(
        "Lantern",
        "Illuminates the boardsection you're on and the next over boardsection. If any other hero moves outside of illuminated board sections, they will have to roll on the 'Lost in the deep' table",
        [HeroCode.All],
        trader: [Trader.NoTraderAvailable],
        ruleUsages: [RuleUsage.PassiveEffect],
        costBuy: 0,
        costSell: 0,
        stock: 0,
        imagePath: "images/equipment/Lantern.png",
        inventorySlot: InventorySlot.Waist);

    private static EquipmentData CreatePotion(string name, string rules) => new(
        name,
        rules,
        [HeroCode.All],
        trader: [Trader.NoTraderAvailable],
        ruleUsages: [RuleUsage.OneUseOnly],
        costBuy: 0,
        costSell: 0,
        stock: 0,
        imagePath: "images/equipment/Potion.png",
        inventorySlot: InventorySlot.Pouch);

    public static EquipmentData DwarfGreatAxe => new(
        "Dwarf Great Axe",
        "Roll an additional dice to wound and choose the highest result. If two 1's are rolled for damage, the dwarf trips over his own beard. Monsters will hit the dwarf Warrior with a +2 modifier until the next turn.",
        [HeroCode.D],
        trader: [Trader.NoTraderAvailable],
        ruleUsages: [RuleUsage.PassiveEffect],
        costBuy: 0,
        costSell: 0,
        stock: 0,
        imagePath: "images/equipment/DwarfGreatAxe.png",
        inventorySlot: InventorySlot.TwoHanded);

    public static EquipmentData DwarfenChainmail => new(
        "Dwarfen Chainmail",
        "+1 Toughness.",
        [HeroCode.D],
        trader: [Trader.NoTraderAvailable],
        ruleUsages: [RuleUsage.PassiveEffect],
        costBuy: 0,
        costSell: 0,
        stock: 0,
        imagePath: "images/equipment/DwarfenChainmail.png",
        inventorySlot: InventorySlot.Torso,
        statModifiers: new Dictionary<string, int> { { "Toughness", 1 } });

    public static EquipmentData ElfBow => new(
        "Elf Bow",
        "Hits from the Elf Bow causes 1D6 + 3 Wounds",
        [HeroCode.E],
        trader: [Trader.NoTraderAvailable],
        ruleUsages: [RuleUsage.PassiveEffect],
        costBuy: 0,
        costSell: 0,
        stock: 0,
        imagePath: "images/equipment/ElfBow.png",
        inventorySlot: InventorySlot.TwoHanded);

    public static EquipmentData HealingPotion => new(
        "Healing Potion",
        "Brings one warrior back up to full wounds. One use only. Discard after use.",
        [HeroCode.All],
        trader: [Trader.NoTraderAvailable],
        ruleUsages: [RuleUsage.DiscardAfterUse],
        costBuy: 0,
        costSell: 0,
        stock: 0,
        imagePath: "images/equipment/healingPotion.png",
        inventorySlot: InventorySlot.Pouch);

    public static EquipmentData HandOfDeathScroll => new(
        "Hand of Death Scroll",
        "The Hand of Death spell may be cast against any one monster, and causes 3D6 wounds with no modifiers for toughness or armour. The spell costs no power to cast. The scroll may only be used once, and is then discarded..",
        [HeroCode.All],
        trader: [Trader.NoTraderAvailable],
        ruleUsages: [RuleUsage.DiscardAfterUse],
        costBuy: 0,
        costSell: 0,
        stock: 0,
        imagePath: "images/equipment/healingPotion.png",
        inventorySlot: InventorySlot.Pouch);

    public static EquipmentData StartingRope => new(
        "Rope",
        "Use to escape pit; after each use roll 1D6, on 1 or 2 the rope breaks and is discarded.",
        [HeroCode.All],
        [Trader.GeneralStore],
        [RuleUsage.RequiresAction],
        30,
        5,
        5,
        "images/equipment/Rope.png",
        InventorySlot.Pouch);

    public static EquipmentData Sword => new(
        "Sword",
        "Normal damage (1D6 + Warrior's Strength).",
        [HeroCode.All],
        [Trader.Weaponsmith],
        [RuleUsage.PassiveEffect],
        200,
        15,
        5,
        "images/equipment/Sword.png",
        InventorySlot.MainHand);

    public static EquipmentData Furs => new(
        "Furs",
        "+1 Toughness: may be worn in addition to chainmail or light armour, in which case it causes -1 Movement and -1 on all to hit rolls.",
        [HeroCode.B],
        [Trader.Armourer],
        [RuleUsage.PassiveEffect],
        300,
        75,
        4,
        "images/equipment/Furs.png",
        InventorySlot.Back);

    public static EquipmentData RuneAxe => new(
        "Rune Axe",
        "Magical Axe which causes an extra wound every time it strikes.",
        [HeroCode.S],
        [Trader.RuneSmith],
        [RuleUsage.None],
        0,
        0,
        01,
        "images/equipment/RuneAxe.png",
        InventorySlot.MainHand);

    public static List<EquipmentData> GetAllEquipment() =>
        typeof(HeroStartingEquipmentLibrary)
            .GetProperties(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static)
            .Where(property => property.PropertyType == typeof(EquipmentData))
            .Select(property => (EquipmentData)property.GetValue(null)!)
            .ToList();
}