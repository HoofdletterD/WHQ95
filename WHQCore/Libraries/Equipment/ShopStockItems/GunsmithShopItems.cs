using WHQCore.Models;
using WHQCore.Models.Enums;

namespace WHQCore.Libraries.Equipment.ShopStockItems;

public static class GunsmithShopItems
{
    public static EquipmentData BraceOfPistols => new(
        "Brace of Pistols (2)",
        "Needs gunpowder and shot; Strength 6; each pistol may make 1 shot every other turn (takes one turn to reload); range 6 squares.",
        new List<HeroCode> { HeroCode.D, HeroCode.W },
        new List<Trader> { Trader.Gunsmith },
        new List<RuleUsage> { RuleUsage.RequiresAction },
        costBuy: 3000,
        costSell: 600,
        stock: 10,
        imagePath: "images/equipment/BraceOfPistols.png",
        inventorySlot: InventorySlot.TwoHanded
    );

    public static EquipmentData Musket => new(
        "Musket",
        "Needs gunpowder and shot; Strength 8; fired at -2 Ballistic Skill; 1 shot every other turn (takes one turn to reload): if the shot kills a Monster, it carries on into any Monster standing directly behind, at -1 Strength for each additional Monster killed.",
        new List<HeroCode> { HeroCode.B, HeroCode.D, HeroCode.W },
        new List<Trader> { Trader.Gunsmith },
        new List<RuleUsage> { RuleUsage.RequiresAction },
        costBuy: 2000,
        costSell: 700,
        stock: 11,
        imagePath: "images/equipment/Musket.png",
        inventorySlot: InventorySlot.TwoHanded
    );

    public static EquipmentData Shot => new(
        "Shot",
        "Enough shot for Pistol/Musket to last all adventure.",
        new List<HeroCode> { HeroCode.B, HeroCode.D, HeroCode.W },
        new List<Trader> { Trader.Gunsmith },
        new List<RuleUsage> { RuleUsage.PassiveEffect },
        costBuy: 100,
        costSell: 0,
        stock: 4,
        imagePath: "images/equipment/Shot.png",
        inventorySlot: InventorySlot.Pouch
    );

    public static EquipmentData Gunpowder => new(
        "Gunpowder",
        "Enough gunpowder for Pistol or Musket to last all adventure.",
        new List<HeroCode> { HeroCode.B, HeroCode.D, HeroCode.W },
        new List<Trader> { Trader.Gunsmith },
        new List<RuleUsage> { RuleUsage.PassiveEffect },
        costBuy: 100,
        costSell: 0,
        stock: 4,
        imagePath: "images/equipment/Gunpowder.png",
        inventorySlot: InventorySlot.Pouch
    );

    public static IReadOnlyList<EquipmentData> All =>
    [
        Gunpowder,
        BraceOfPistols,
        Shot,
        Musket
    ];
}