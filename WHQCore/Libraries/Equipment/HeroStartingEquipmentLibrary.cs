using WHQCore.Models;
using WHQCore.Models.Enums;

namespace WHQCore.Libraries.Equipment;

public static class HeroStartingEquipmentLibrary
{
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

    public static EquipmentData Rope => new(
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