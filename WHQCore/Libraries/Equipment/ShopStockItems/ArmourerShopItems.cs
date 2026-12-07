using WHQCore.Models;
using WHQCore.Models.Enums;

namespace WHQCore.Libraries.Equipment.ShopStockItems;

public static class ArmourerShopItems
{
    public static EquipmentData LeatherArmour => new(
        "Leather Armour",
        "+1 Toughness; destroyed by the first blow that scores a natural 6 for Wounds or if the Warrior wearing it is reduced to 0 Wounds.",
        [HeroCode.B, HeroCode.D, HeroCode.E],
        [Trader.Armourer],
        [RuleUsage.PassiveEffect, RuleUsage.DiscardAfterBreakage],
        costBuy: 40,
        costSell: 20,
        stock: 5,
        imagePath: "images/equipment/LeatherArmour.png",
        InventorySlot.Torso
    );

    public static EquipmentData Furs => new(
        "Furs",
        "+1 Toughness: may be worn in addition to chainmail or light armour, in which case it causes -1 Movement and -1 on all to hit rolls.",
        [HeroCode.B, HeroCode.D],
        [Trader.Armourer],
        [RuleUsage.PassiveEffect, RuleUsage.Permanent],
        costBuy: 300,
        costSell: 75,
        stock: 4,
        imagePath: "images/equipment/Furs.png",
        InventorySlot.Back
    );

    public static EquipmentData ChainmailArmour => new(
        "Chainmail Armour",
        "+2 Toughness; -1 Movement.",
        [HeroCode.B, HeroCode.D],
        [Trader.Armourer],
        [RuleUsage.PassiveEffect, RuleUsage.Permanent],
        costBuy: 500,
        costSell: 150,
        stock: 5,
        imagePath: "images/equipment/ChainmailArmour.png",
        InventorySlot.Torso
    );

    public static EquipmentData LightArmour => new(
        "Light Armour",
        "+2 Toughness.",
        [HeroCode.B, HeroCode.D],
        [Trader.Armourer],
        [RuleUsage.PassiveEffect, RuleUsage.Permanent],
        costBuy: 1000,
        costSell: 150,
        stock: 7,
        imagePath: "images/equipment/LightArmour.png",
        InventorySlot.Torso
    );

    public static EquipmentData HeavyArmour => new(
        "Heavy Armour",
        "+3 Toughness; -1 Movement (except Dwarf).",
        [HeroCode.B, HeroCode.D],
        [Trader.Armourer],
        [RuleUsage.PassiveEffect, RuleUsage.Permanent],
        costBuy: 4000,
        costSell: 1100,
        stock: 8,
        imagePath: "images/equipment/HeavyArmour.png",
        InventorySlot.Torso
    );

    public static EquipmentData PlateArmour => new(
        "Plate Armour",
        "+4 Toughness; -1 Movement.",
        [HeroCode.B, HeroCode.D],
        [Trader.Armourer],
        [RuleUsage.PassiveEffect, RuleUsage.Permanent],
        costBuy: 7000,
        costSell: 2500,
        stock: 10,
        imagePath: "images/equipment/PlateArmour.png",
        InventorySlot.Torso
    );

    public static EquipmentData Shield => new(
        "Shield",
        "+1 Toughness; while using a shield, a Warrior cannot use a bow or a 2-handed weapon.",
        [HeroCode.B, HeroCode.D, HeroCode.E],
        [Trader.Armourer],
        [RuleUsage.PassiveEffect, RuleUsage.Permanent],
        costBuy: 300,
        costSell: 75,
        stock: 4,
        imagePath: "images/equipment/Shield.png",
        InventorySlot.OffHand
    );

    public static EquipmentData GreatShield => new(
        "Great Shield",
        "+2 Toughness; -1 Movement; -1 on all to hit rolls; while using a great shield, a Warrior cannot use a bow or a 2-handed weapon.",
        [HeroCode.B, HeroCode.D],
        [Trader.Armourer],
        [RuleUsage.PassiveEffect, RuleUsage.Permanent],
        costBuy: 550,
        costSell: 150,
        stock: 9,
        imagePath: "images/equipment/GreatShield.png",
        InventorySlot.OffHand
    );

    public static EquipmentData LeatherHelm => new(
        "Leather Helm",
        "+1 Toughness; destroyed by the first blow that scores a natural 6 for Wounds or if the Warrior wearing it is reduced to 0 Wounds.",
        [HeroCode.B, HeroCode.D],
        [Trader.Armourer],
        [RuleUsage.PassiveEffect, RuleUsage.DiscardAfterBreakage],
        costBuy: 100,
        costSell: 12,
        stock: 4,
        imagePath: "images/equipment/LeatherHelm.png",
        InventorySlot.Head
    );

    public static EquipmentData OpenHelmet => new(
        "Open Helmet",
        "+1 Toughness.",
        [HeroCode.B, HeroCode.D],
        [Trader.Armourer],
        [RuleUsage.PassiveEffect, RuleUsage.Permanent],
        costBuy: 500,
        costSell: 150,
        stock: 7,
        imagePath: "images/equipment/OpenHelmet.png",
        InventorySlot.Head
    );

    public static EquipmentData Warhelm => new(
        "Warhelm",
        "+2 Toughness.",
        [HeroCode.B, HeroCode.D],
        [Trader.Armourer],
        [RuleUsage.PassiveEffect, RuleUsage.Permanent],
        costBuy: 1000,
        costSell: 350,
        stock: 9,
        imagePath: "images/equipment/Warhelm.png",
        InventorySlot.Head
    );

    public static IReadOnlyList<EquipmentData> All =>
    [
        LeatherArmour,
        Furs,
        ChainmailArmour,
        LightArmour,
        HeavyArmour,
        PlateArmour,
        Shield,
        GreatShield,
        LeatherHelm,
        OpenHelmet,
        Warhelm
    ];
}