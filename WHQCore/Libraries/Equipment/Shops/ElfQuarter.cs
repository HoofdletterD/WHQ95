using WHQCore.Models;
using WHQCore.Models.Enums;
using WHQCore.Models.SettlementModels;

namespace WHQCore.Libraries.Equipment.Shops;

public static class ElfQuarter
{
    public static EquipmentData Arrows => new(
        "Arrows of Sure Flight",
        "While using Arrows of Sure Flight, your Warrior may add +1 to his missile combat to hit rolls. Each arrow is good for one shot only and once used it is discarded. Arrows of Sure Flight may only be used to their full effect by an Elf. When used by any other Warrior treat them as normal arrows.",
        [HeroCode.All], [Trader.ElfQuarter], [RuleUsage.DiscardAfterUse],
        20, 0, 8, "", InventorySlot.Pouch) { PurchaseQuantityBonus = 2 };

    public static EquipmentData Boots => new(
        "Elf Boots",
        "These boots are light and extremely comfortable, lending a spring to the step. While he is wearing these boots, your Warrior gets +1 Movement. Elf boots can only be worn by an Elf and the enchantment upon them lasts for one adventure.",
        [HeroCode.E], [Trader.ElfQuarter], [RuleUsage.PassiveEffect],
        100, 0, 7, "", InventorySlot.Legs, new Dictionary<string, int> { ["Movement"] = 1 });

    public static EquipmentData Bow => new(
        "Elf Bow",
        "An Elf bow is a fine weapon, exquisitely carved and possessing a strength far above that of any other bow. While using an Elf bow, your Warrior may make as many shots as he has Attacks, all at his full Strength. An Elf bow may only be used by an Elf.",
        [HeroCode.E], [Trader.ElfQuarter], [RuleUsage.PassiveEffect],
        2000, 0, 10, "", InventorySlot.TwoHanded)
    {
        PurchaseItemName = "Elf Bow (Elf Quarter)",
        RecordName = "Elf Bow (Elf Quarter)"
    };

    public static EquipmentData Cloak => new(
        "Elf Cloak", "",
        [HeroCode.All], [Trader.ElfQuarter], [RuleUsage.None],
        100, 0, 7, "", InventorySlot.Back);

    public static EquipmentData Helm => new(
        "Elf Helm",
        "Like all Elf armour, an Elf Helm is elegant, perfectly wrought, light and yet very strong. While worn, an Elf helm adds +1 to your Warrior's Toughness. In addition, when your Warrior is hit you may elect that he takes the blow on the head and roll 1D6: 1: The Elf helm absorbs all the damage from the blow, but is destroyed in the process. 2-4: The blow is resolved as normal, the Elf helm bestowing +1 Toughness on your Warrior as usual. 5-6: The blow glances off the Elf helm, causing no damage at all. Only an Elf may wear an Elf helm.",
        [HeroCode.E], [Trader.ElfQuarter], [RuleUsage.DiscardAfterBreakage],
        1000, 0, 8, "", InventorySlot.Head, new Dictionary<string, int> { ["Toughness"] = 1 });

    public static EquipmentData ElfRope => new(
        "Elf Rope",
        "An Elf rope is of exquisite construction, and after use only breaks on a roll of 1. Only an Elf may use an Elf rope.",
        [HeroCode.E], [Trader.ElfQuarter], [RuleUsage.DiscardAfterBreakage],
        75, 0, 2, "", InventorySlot.Pouch);

    public static EquipmentData Shield => new(
        "Elf Shield",
        "This finely crafted shield glitters with an unearthly sheen. While using an Elf shield, your Warrior can ignore the first blow inflicted on him each turn unless the roll to hit was an unmodified 6, in which case the shield has no effect. Only an Elf may use an Elf shield.",
        [HeroCode.E], [Trader.ElfQuarter], [RuleUsage.PassiveEffect],
        700, 0, 8, "", InventorySlot.OffHand);

    public static EquipmentData Waybread => new(
        "Elf Waybread",
        "Elves always embark upon long journeys or adventures with a good supply of this nutritious, delicious, cake-like food. Each cake restores +1 Wound to the Warrior that consumes it.",
        [HeroCode.All], [Trader.ElfQuarter], [RuleUsage.DiscardAfterUse],
        10, 0, 2, "", InventorySlot.Pouch) { PurchaseQuantityBonus = 0 };

    public static EquipmentData HealingHerbs => new(
        "Healing Herbs",
        "Upon paying his 1D6 x 100 gold, the Elf gets enough herbal ingredients to make 1D6 Healing Potions, each of which heals 1D6 Wounds.",
        [HeroCode.E], [Trader.ElfQuarter], [RuleUsage.DiscardAfterUse],
        100, 0, 2, "", InventorySlot.Pouch)
    {
        CostDiceMultiplier = 100,
        GrantsD6Items = true,
        PurchaseItemName = "Elven Healing Potion"
    };

    public static EquipmentData HealingPotion => new(
        "Elven Healing Potion",
        "Heals 1D6 Wounds. Use once, then discard.",
        [HeroCode.All], [Trader.NoTraderAvailable], [RuleUsage.DiscardAfterUse],
        0, 0, 0, "", InventorySlot.Pouch);

    public static EquipmentData Armour => new(
        "Elven Armour", "",
        [HeroCode.All], [Trader.ElfQuarter], [RuleUsage.None],
        3000, 0, 10, "", InventorySlot.Torso);

    public static IReadOnlyList<EquipmentData> All =>
        [Arrows, Boots, Bow, Cloak, Helm, ElfRope, Shield, Waybread, HealingHerbs, Armour];

    public static ShopModel Shop => new()
    {
        Name = "Elf Quarter",
        Trader = Trader.ElfQuarter,
        Items = All
    };
}
