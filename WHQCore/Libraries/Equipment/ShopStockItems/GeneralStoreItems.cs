using WHQCore.Models;
using WHQCore.Models.Enums;

namespace WHQCore.Libraries.Equipment.ShopStockItems;

public static class GeneralStoreItems
{
    public static EquipmentData Rope => new(
        "Rope",
        "Use to escape pit; after each use roll 1D6, on 1 or 2 the rope breaks and is discarded",
        [HeroCode.All],
        [Trader.GeneralStore],
        [RuleUsage.DiscardAfterBreakage],
        costBuy: 30,
        costSell: 5,
        stock: 5,
        imagePath: "images/equipment/Rope.png",
        InventorySlot.Pouch
    );

    public static EquipmentData Bandages => new(
        "1D6 Bandages",
        "Each bandage restores 3 Wounds. One use then discard. At the end of each adventure roll 1D6 for each bandage. On a score of 1, 2 or 3 the bandage has perished and is of no further use.",
        [HeroCode.All],
        [Trader.GeneralStore],
        [RuleUsage.DiscardAfterD6Uses],
        costBuy: 50,
        costSell: 5,
        stock: 7,
        imagePath: "images/equipment/Bandages.png",
        InventorySlot.Pouch
    );

    public static EquipmentData Provisions => new(
        "1D6 Provisions",
        "Each set of provisions restores 2 Wounds. At the end of each adventure unused provisions must be discarded, as they have spoiled.",
        [HeroCode.All],
        [Trader.GeneralStore],
        [RuleUsage.DiscardAfterD6Uses],
        costBuy: 50,
        costSell: 0,
        stock: 5,
        imagePath: "images/equipment/Provisions.png",
        InventorySlot.Pouch
    );

    public static EquipmentData DoorSpikes => new(
        "1D6 Door Spikes",
        "Each spike keeps a door shut for one turn. To use spike your Warrior must be adjacent to the door. Once spiked, a door cannot be opened unless it is broken down. To break down a door, a Monster must be adjacent to the door. Roll a dice and add the Monster's Strength. On a score of 9 or more the Monster breaks down the door.",
        [HeroCode.All],
        [Trader.GeneralStore],
        [RuleUsage.DiscardAfterD6Uses],
        costBuy: 100,
        costSell: 10,
        stock: 7,
        imagePath: "images/equipment/DoorSpikes.png",
        InventorySlot.Pouch
    );

    public static EquipmentData CasksOfBeer => new(
        "1D6 Casks of Beer",
        "-1 to Weapon Skill; -1 Initiative, +1 Strength (Dwarf +2 Strength); +1 on Fear rolls: effects last 1 turn; if Wizard drinks he can't cast spells for 2 turns.",
        [HeroCode.B, HeroCode.D, HeroCode.W],
        [Trader.GeneralStore],
        [RuleUsage.DiscardAfterD6Uses],
        costBuy: 50,
        costSell: 0,
        stock: 5,
        imagePath: "images/equipment/CasksOfBeer.png",
        InventorySlot.Pouch
    );

    public static EquipmentData FineRobes => new(
        "Fine Robes",
        "-",
        [HeroCode.All],
        [Trader.GeneralStore],
        [RuleUsage.PassiveEffect],
        costBuy: 50,
        costSell: 20,
        stock: 6,
        imagePath: "images/equipment/FineRobes.png",
        InventorySlot.Torso
    );

    public static EquipmentData Boots => new(
        "Boots",
        "-",
        [HeroCode.All],
        [Trader.GeneralStore],
        [RuleUsage.PassiveEffect],
        costBuy: 20,
        costSell: 10,
        stock: 4,
        imagePath: "images/equipment/Boots.png",
        InventorySlot.Legs
    );

    public static EquipmentData TranceStone => new(
        "Trance Stone",
        "If your Warrior does nothing, including move, for one turn, and there are no Monsters on the board, he enters a trance and regains 1 Wound.",
        [HeroCode.All],
        [Trader.GeneralStore],
        [RuleUsage.PassiveEffect],
        costBuy: 300,
        costSell: 75,
        stock: 7,
        imagePath: "images/equipment/TranceStone.png",
        InventorySlot.Pouch
    );

    public static IReadOnlyList<EquipmentData> All =>
    [
        Rope,
        Bandages,
        Provisions,
        DoorSpikes,
        CasksOfBeer,
        FineRobes,
        Boots,
        TranceStone
    ];
}