using WHQCore.Models;
using WHQCore.Models.Enums;

namespace WHQCore.Libraries.Equipment.ShopStockItems;

public static class AnimalTraderShopItems
{
    public static EquipmentData Mule => new(
        "Mule",
        "Can carry all your Warrior's gear between dungeons, reducing his journey time by 1 week; increases Living Expenses by 1 gold per day; upon departure from a Settlement roll 1D6; on a roll of 1, the mule has been stolen.",
        [HeroCode.B, HeroCode.D, HeroCode.E, HeroCode.W],
        [Trader.AnimalTrader],
        [RuleUsage.PassiveEffect, RuleUsage.Permanent],
        costBuy: 200,
        costSell: 100,
        stock: 6,
        imagePath: "images/equipment/Mule.png",
        InventorySlot.None
    );

    public static EquipmentData Horse => new(
        "Horse",
        "Can carry all your Warrior's gear between dungeons, reducing his journey time by 2 weeks; increases Living Expenses by 2 gold per day; upon departure from a Settlement roll 1D6: on a roll of 1, the horse has been stolen.",
        [HeroCode.B, HeroCode.E, HeroCode.W],
        [Trader.AnimalTrader],
        [RuleUsage.PassiveEffect, RuleUsage.Permanent],
        costBuy: 500,
        costSell: 200,
        stock: 8,
        imagePath: "images/equipment/Horse.png",
        InventorySlot.None
    );

    public static EquipmentData Warhorse => new(
        "Warhorse",
        "Can carry all your Warrior's gear between dungeons, reducing his journey time by 2 weeks; increases Living Expenses by 3 gold per day; upon departure from a Settlement roll 1D6; on a roll of 1, the warhorse has been stolen; if a Hazard that occurs on the journey indicates any kind of fight you may add +1 to any dice rolls required.",
        [HeroCode.B, HeroCode.E],
        [Trader.AnimalTrader],
        [RuleUsage.PassiveEffect, RuleUsage.Permanent],
        costBuy: 1000,
        costSell: 400,
        stock: 10,
        imagePath: "images/equipment/Warhorse.png",
        InventorySlot.None
    );

    public static EquipmentData Cart => new(
        "Cart",
        "A cart can be towed behind a mule, horse or warhorse, and can carry up to 4 Warriors and all their gear, reducing the party's Journey time by a total of 1 week.",
        [HeroCode.B, HeroCode.D, HeroCode.E, HeroCode.W],
        [Trader.AnimalTrader],
        [RuleUsage.PassiveEffect, RuleUsage.Permanent],
        costBuy: 300,
        costSell: 100,
        stock: 7,
        imagePath: "images/equipment/Cart.png",
        InventorySlot.None
    );

    public static IReadOnlyList<EquipmentData> All =>
    [
        Mule,
        Horse,
        Warhorse,
        Cart
    ];
}