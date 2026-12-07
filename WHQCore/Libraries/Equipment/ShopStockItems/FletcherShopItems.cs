using WHQCore.Models;
using WHQCore.Models.Enums;

namespace WHQCore.Libraries.Equipment.ShopStockItems;

public static class FletcherShopItems
{

    // Fletcher items
    public static EquipmentData ShortBow => new(
        "Short Bow",
        "Strength 1; as many shots per turn as Warrior has Attacks.",
        new List<HeroCode> { HeroCode.D, HeroCode.W },
        new List<Trader> { Trader.Fletcher },
        new List<RuleUsage> { RuleUsage.PassiveEffect },
        costBuy: 150,
        costSell: 20,
        stock: 5,
        imagePath: "images/equipment/ShortBow.png",
        inventorySlot: InventorySlot.TwoHanded
    );

    public static EquipmentData Longbow => new(
        "Longbow",
        "Strength 4: one shot per turn.",
        new List<HeroCode> { HeroCode.D },
        new List<Trader> { Trader.Fletcher },
        new List<RuleUsage> { RuleUsage.PassiveEffect },
        costBuy: 300,
        costSell: 40,
        stock: 8,
        imagePath: "images/equipment/Longbow.png",
        inventorySlot: InventorySlot.TwoHanded
    );

    public static EquipmentData Arrows => new(
        "Arrows",
        "Enough arrows for Short Bow or Longbow to last all dungeon.",
        new List<HeroCode> { HeroCode.D, HeroCode.W },
        new List<Trader> { Trader.Fletcher },
        new List<RuleUsage> { RuleUsage.PassiveEffect },
        costBuy: 20,
        costSell: 0,
        stock: 3,
        imagePath: "images/equipment/Arrows.png",
        inventorySlot: InventorySlot.Pouch
    );

    public static EquipmentData FireArrows => new(
        "1D6 Fire Arrows",
        "If arrow hits target it may set it alight: roll 1D6, on a score of 4, 5 or 6 the target is set alight and takes an extra 1D6 Wounds, with no modifier for Toughness or armour, each turn until the damage roll comes up a natural 1 or 2 and the fire goes out, causing no more Wounds. Contains 1D6 arrows.",
        new List<HeroCode> { HeroCode.D, HeroCode.W },
        new List<Trader> { Trader.Fletcher },
        new List<RuleUsage> { RuleUsage.RequiresAction },
        costBuy: 100,
        costSell: 0,
        stock: 8,
        imagePath: "images/equipment/FireArrows.png",
        inventorySlot: InventorySlot.Pouch
    );

    public static EquipmentData Crossbow => new(
        "Crossbow",
        "Strength 5; one shot per turn.",
        new List<HeroCode> { HeroCode.D, HeroCode.W },
        new List<Trader> { Trader.Fletcher },
        new List<RuleUsage> { RuleUsage.RequiresAction },
        costBuy: 1000,
        costSell: 200,
        stock: 9,
        imagePath: "images/equipment/Crossbow.png",
        inventorySlot: InventorySlot.TwoHanded
    );

    public static EquipmentData PistolCrossbow => new(
        "Pistol Crossbow",
        "Strength 3; 3 shots every other turn (takes one turn to reload); range 5 squares.",
        new List<HeroCode> { HeroCode.D, HeroCode.E, HeroCode.W },
        new List<Trader> { Trader.Fletcher },
        new List<RuleUsage> { RuleUsage.RequiresAction },
        costBuy: 1500,
        costSell: 250,
        stock: 10,
        imagePath: "images/equipment/PistolCrossbow.png",
        inventorySlot: InventorySlot.MainHand
    );

    public static EquipmentData SecondPistolCrossbow => new(
    "Pistol Crossbow",
    "Strength 3; 3 shots every other turn (takes one turn to reload); range 5 squares.",
    new List<HeroCode> { HeroCode.D, HeroCode.E, HeroCode.W },
    new List<Trader> { Trader.Fletcher },
    new List<RuleUsage> { RuleUsage.RequiresAction },
    costBuy: 1500,
    costSell: 250,
    stock: 11,
    imagePath: "images/equipment/PistolCrossbow.png",
    inventorySlot: InventorySlot.OffHand
);

    public static EquipmentData Quarrels => new(
        "Quarrels",
        "Enough quarrels for Crossbow or Pistol Crossbow to last all dungeon.",
        new List<HeroCode> { HeroCode.B, HeroCode.D, HeroCode.E },
        new List<Trader> { Trader.Fletcher },
        new List<RuleUsage> { RuleUsage.PassiveEffect },
        costBuy: 30,
        costSell: 0,
        stock: 3,
        imagePath: "images/equipment/Quarrels.png",
    inventorySlot: InventorySlot.Pouch
    );

    public static IReadOnlyList<EquipmentData> All =>
    [
        ShortBow,
        Longbow,
        Arrows,
        FireArrows,
        Crossbow,
        PistolCrossbow,
        SecondPistolCrossbow,
        Quarrels
    ];


}