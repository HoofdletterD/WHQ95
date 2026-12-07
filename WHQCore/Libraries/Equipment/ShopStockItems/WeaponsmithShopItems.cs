using WHQCore.Models;
using WHQCore.Models.Enums;

namespace WHQCore.Libraries.Equipment.ShopStockItems;

public static class WeaponsmithShopItems
{
    public static EquipmentData Dagger => new(
        "Dagger",
        "Strength 1; hand-to-hand or missile weapon; may be retrieved once all Monsters in the room are dead.",
        new List<HeroCode> { HeroCode.B, HeroCode.D, HeroCode.E, HeroCode.W },
        new List<Trader> { Trader.Weaponsmith },
        new List<RuleUsage> { RuleUsage.RequiresAction },
        costBuy: 75,
        costSell: 20,
        stock: 4,
        imagePath: "images/equipment/Dagger.png",
        inventorySlot: InventorySlot.MainHand
    );

    public static EquipmentData Knife => new(
        "Knife",
        "Strength 1; may be concealed inside Warrior's boot.",
        new List<HeroCode> { HeroCode.B, HeroCode.W },
        new List<Trader> { Trader.Weaponsmith },
        new List<RuleUsage> { RuleUsage.RequiresAction },
        costBuy: 40,
        costSell: 5,
        stock: 2,
        imagePath: "images/equipment/Knife.png",
        inventorySlot: InventorySlot.MainHand
    );

    public static EquipmentData Sword => new(
        "Sword",
        "Normal damage (1D6 + Warrior's Strength).",
        new List<HeroCode> { HeroCode.B, HeroCode.D, HeroCode.E, HeroCode.W },
        new List<Trader> { Trader.Weaponsmith },
        new List<RuleUsage> { RuleUsage.PassiveEffect },
        costBuy: 200,
        costSell: 15,
        stock: 5,
        imagePath: "images/equipment/Sword.png",
        inventorySlot: InventorySlot.MainHand
    );

    public static EquipmentData Longsword => new(
        "Longsword",
        "+1 Strength; -1 on all to hit rolls.",
        new List<HeroCode> { HeroCode.B, HeroCode.E },
        new List<Trader> { Trader.Weaponsmith },
        new List<RuleUsage> { RuleUsage.PassiveEffect },
        costBuy: 400,
        costSell: 20,
        stock: 7,
        imagePath: "images/equipment/Longsword.png",
        inventorySlot: InventorySlot.MainHand
    );

    public static EquipmentData GreatSword => new(
        "Great Sword",
        "+4 Strength; -1 Initiative; -1 Attacks; cannot use shield at the same time.",
        new List<HeroCode> { HeroCode.B, HeroCode.E },
        new List<Trader> { Trader.Weaponsmith },
        new List<RuleUsage> { RuleUsage.PassiveEffect },
        costBuy: 700,
        costSell: 35,
        stock: 8,
        imagePath: "images/equipment/GreatSword.png",
        inventorySlot: InventorySlot.TwoHanded
    );

    public static EquipmentData Broadsword => new(
        "Broadsword",
        "+3 Strength; -1 on all to hit rolls.",
        new List<HeroCode> { HeroCode.B },
        new List<Trader> { Trader.Weaponsmith },
        new List<RuleUsage> { RuleUsage.PassiveEffect },
        costBuy: 500,
        costSell: 25,
        stock: 7,
        imagePath: "images/equipment/Broadsword.png",
        inventorySlot: InventorySlot.MainHand
    );

    public static EquipmentData Axe => new(
        "Axe",
        "Normal damage (as sword).",
        new List<HeroCode> { HeroCode.B, HeroCode.D },
        new List<Trader> { Trader.Weaponsmith },
        new List<RuleUsage> { RuleUsage.PassiveEffect },
        costBuy: 150,
        costSell: 15,
        stock: 4,
        imagePath: "images/equipment/Axe.png",
        inventorySlot: InventorySlot.MainHand
    );

    public static EquipmentData BattleAxe => new(
        "Battle-axe",
        "+2 Strength; cannot use shield at the same time.",
        new List<HeroCode> { HeroCode.B, HeroCode.D },
        new List<Trader> { Trader.Weaponsmith },
        new List<RuleUsage> { RuleUsage.PassiveEffect },
        costBuy: 500,
        costSell: 35,
        stock: 8,
        imagePath: "images/equipment/BattleAxe.png",
        inventorySlot: InventorySlot.TwoHanded
    );

    public static EquipmentData ThrowingAxe => new(
        "Throwing Axe",
        "+1 Strength; missile or hand weapon. If thrown, may be retrieved once all the Monsters in the room are dead.",
        new List<HeroCode> { HeroCode.B, HeroCode.D },
        new List<Trader> { Trader.Weaponsmith },
        new List<RuleUsage> { RuleUsage.RequiresAction },
        costBuy: 300,
        costSell: 35,
        stock: 7,
        imagePath: "images/equipment/ThrowingAxe.png",
        inventorySlot: InventorySlot.MainHand
    );

    public static EquipmentData Spear => new(
        "Spear",
        "Missile or hand-to-hand weapon. +1 Initiative in 1st round of combat; may attack in ranks. No modifier on basic damage caused by wielder. If missile weapon, needs a 4+ to hit, Strength as thrower.",
        new List<HeroCode> { HeroCode.B, HeroCode.D },
        new List<Trader> { Trader.Weaponsmith },
        new List<RuleUsage> { RuleUsage.PassiveEffect },
        costBuy: 200,
        costSell: 20,
        stock: 8,
        imagePath: "images/equipment/Spear.png",
        inventorySlot: InventorySlot.MainHand
    );

    public static EquipmentData Mace => new(
        "Mace",
        "-1 on all to hit rolls, but if to hit roll is an unmodified 6 roll extra 1D6 for Wounds.",
        new List<HeroCode> { HeroCode.B, HeroCode.D },
        new List<Trader> { Trader.Weaponsmith },
        new List<RuleUsage> { RuleUsage.PassiveEffect },
        costBuy: 250,
        costSell: 20,
        stock: 7,
        imagePath: "images/equipment/Mace.png",
        inventorySlot: InventorySlot.MainHand
    );

    public static EquipmentData Warhammer => new(
        "Warhammer",
        "If to hit roll is a natural 6, roll extra 1D6 for Wounds.",
        new List<HeroCode> { HeroCode.B, HeroCode.D },
        new List<Trader> { Trader.Weaponsmith },
        new List<RuleUsage> { RuleUsage.PassiveEffect },
        costBuy: 400,
        costSell: 100,
        stock: 10,
        imagePath: "images/equipment/Warhammer.png",
        inventorySlot: InventorySlot.MainHand
    );

    public static EquipmentData ThrowingStarsBag => new(
        "Throwing Stars (Bag)",
        "Strength 1; missile weapon, thrown at -1 Ballistic Skill; ignore armour when rolling for damage; bag contains enough stars to last all adventure. The Warrior can throw as many stars per turn as he has Attacks.",
        new List<HeroCode> { HeroCode.B, HeroCode.E, HeroCode.W },
        new List<Trader> { Trader.Weaponsmith },
        new List<RuleUsage> { RuleUsage.RequiresAction },
        costBuy: 100,
        costSell: 35,
        stock: 6,
        imagePath: "images/equipment/ThrowingStarsBag.png",
        inventorySlot: InventorySlot.OffHand
    );

    public static EquipmentData Flail => new(
        "Flail",
        "+2 Strength; -2 on all to hit rolls.",
        new List<HeroCode> { HeroCode.B, HeroCode.D },
        new List<Trader> { Trader.Weaponsmith },
        new List<RuleUsage> { RuleUsage.PassiveEffect },
        costBuy: 250,
        costSell: 100,
        stock: 9,
        imagePath: "images/equipment/Flail.png",
        inventorySlot: InventorySlot.MainHand
    );

    public static EquipmentData KnuckleDuster => new(
        "Knuckle Duster",
        "Strength 4; -2 on all to hit rolls.",
        new List<HeroCode> { HeroCode.B, HeroCode.D, HeroCode.E, HeroCode.W },
        new List<Trader> { Trader.Weaponsmith },
        new List<RuleUsage> { RuleUsage.PassiveEffect },
        costBuy: 100,
        costSell: 25,
        stock: 8,
        imagePath: "images/equipment/KnuckleDuster.png",
        inventorySlot: InventorySlot.MainHand
    );

    public static EquipmentData Halberd => new(
        "Halberd",
        "+1 Strength; -2 Initiative; cannot use shield at the same time; attack in 2 ranks.",
        new List<HeroCode> { HeroCode.B, HeroCode.E },
        new List<Trader> { Trader.Weaponsmith },
        new List<RuleUsage> { RuleUsage.PassiveEffect },
        costBuy: 250,
        costSell: 75,
        stock: 7,
        imagePath: "images/equipment/Halberd.png",
        inventorySlot: InventorySlot.TwoHanded
    );

    public static IReadOnlyList<EquipmentData> All =>
    [
        Dagger,
        Knife,
        Sword,
        Longsword,
        GreatSword,
        Broadsword,
        Axe,
        BattleAxe,
        ThrowingAxe,
        Spear,
        Mace,
        Warhammer,
        ThrowingStarsBag,
        Flail,
        KnuckleDuster,
        Halberd
    ];
}