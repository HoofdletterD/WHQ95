using WHQCore.Models;
using WHQCore.Models.Enums;
using WHQCore.Models.SettlementModels;

namespace WHQCore.Libraries.Equipment.Shops;

public static class DwarfGuildMasters
{
    public static EquipmentData LockTools => new(
        "Lock Tools",
        "Lock tools allow the user to open any lock as long as it is not magical or the rules for the lock specifically state otherwise. To see if your Warrior can open a lock, roll 1D6. On a score of 4, 5 or 6 the lock opens. On a score of 2 or 3 the lock refuses to open at the moment, though your Warrior may try again next turn. On a score of 1, the lock tools are snapped off in the lock and are now useless. There is only one set of lock tools available at each Dwarf Guildmasters.",
        [HeroCode.All], [Trader.DwarfGuildmasters], [RuleUsage.DiscardAfterBreakage],
        200, 0, 7, "", InventorySlot.Pouch) { StockQuantityLimit = 1 };

    public static EquipmentData Firebomb => new(
        "Firebomb",
        "A firebomb may be thrown at any time and affects an area 2 squares by 2 squares. Any model in the area takes 1D6 Wounds, with no deductions for Toughness or armour. Your Warrior may buy any number of Firebombs, up to the number available.",
        [HeroCode.All], [Trader.DwarfGuildmasters], [RuleUsage.DiscardAfterUse],
        100, 0, 8, "", InventorySlot.Pouch) { StockQuantityBonus = 0 };

    public static EquipmentData FlashPowder => new(
        "Bag of Flash Powder",
        "Flash powder may be set off at any time to confuse the Warriors' enemies. After it has exploded, any Warriors who have not yet fought this turn get +1 Attacks. Your Warrior may buy any number of Bags of Flash Powder, up to the number available.",
        [HeroCode.All], [Trader.DwarfGuildmasters], [RuleUsage.DiscardAfterUse],
        75, 0, 8, "", InventorySlot.Pouch) { StockQuantityBonus = 0 };

    public static EquipmentData Stonebread => new(
        "Dwarf Stonebread",
        "Dwarf stonebread is exactly what its name suggests - bread with the consistency of stone. No one but a Dwarf would contemplate eating the stuff, as to do so is like asking for a mouthful of broken teeth. Dwarfs take a gruff satisfaction in the fact that only they can manage to eat stonebread. Eating stonebread is obviously no quick task, even for Dwarfs. If a Dwarf does nothing else for the turn, except stay where he is and eat stonebread, then at the end of the Warriors' Phase he regains 1D6 Wounds.",
        [HeroCode.D, HeroCode.S], [Trader.DwarfGuildmasters], [RuleUsage.DiscardAfterUse],
        30, 0, 2, "", InventorySlot.Pouch) { PurchaseQuantityBonus = 0 };

    public static IReadOnlyList<EquipmentData> All => [LockTools, Firebomb, FlashPowder, Stonebread];

    public static ShopModel Shop => new()
    {
        Name = "Dwarf Guildmasters",
        Trader = Trader.DwarfGuildmasters,
        Items = All
    };
}
