using WHQCore.Models;
using WHQCore.Models.Enums;

namespace WHQCore.Cards.MagicItems.RolePlayBookTables;

public static class MagicItemLibrary
{
    public static MagicItemData HandOfDeathScroll => new(
        "Hand of Death Scroll",
        "A dusty scroll that contains a powerful incantation to drain the life out of a single target.",
        "The Hand of Death scroll contains a spell that may be cast against a single monster, and causes 3D6 wounds with no modifier for armour. The spell costs no power to cast.",
        treasureTableDiceResults: [10],
        ruleUsages: [RuleUsage.DiscardAfterUse],
        new List<HeroCode> { HeroCode.All },
        treasureType: [TreasureType.DungeonTreasureMagicItems],
        magicItemType: [MagicItemType.Item],
        costSell: 200,
        imagePath: "images/equipment/HandOfDeathScroll.png",
        inventorySlot: InventorySlot.OffHand
    );

    public static MagicItemData DispelMagicScroll => new(
        "Dispel Magic Scroll",
        "The parchment of this scroll is crumbling with age, the faint sigils and runes now barely readable.",
        "This scroll allows the Wizard to render harmless a single spell cast against himself or his companions, whatever its source. The scroll may only be used by a Wizard.",
        treasureTableDiceResults: [11],
        ruleUsages: [RuleUsage.DiscardAfterUse],
        new List<HeroCode> { HeroCode.W },
        treasureType: [TreasureType.DungeonTreasureMagicItems],
        magicItemType: [MagicItemType.Item],
        costSell: 150,
        imagePath: "images/equipment/DispelMagicScroll.png",
        inventorySlot: InventorySlot.Pouch
    );

    public static MagicItemData EnergyJewel => new(
        "Energy Jewel",
        "This glowing jewel, set in a silver clasp, stores powerful magic.",
        "This jewel contains 1D6 points of Power that the Wizard can use to augment his spellcasting ability. Once drained the jewel is useless and worthless.",
        treasureTableDiceResults: [12],
        ruleUsages: [RuleUsage.None],
        new List<HeroCode> { HeroCode.W },
        treasureType: [TreasureType.DungeonTreasureMagicItems],
        magicItemType: [MagicItemType.Item],
        costSell: 200,
        imagePath: "images/equipment/EnergyJewel.png",
        inventorySlot: InventorySlot.Pouch
    );

    public static MagicItemData AmuletOfFury => new(
        "Amulet of Fury",
        "At the heart of this crystal amulet a golden, magical fire rages.",
        "The Amulet of Fury allows a Warrior who is otherwise nonmagical to cast a spell. As soon as your Warrior finds the amulet take a Spell card at random: this is the spell it contains. The bearer of the amulet may attempt to cast the spell once per turn, rolling equal to or over its casting number on 1D6 to succeed. After successful use, the amulet disintegrates into powder.",
        treasureTableDiceResults: [13],
        ruleUsages: [RuleUsage.None],
        new List<HeroCode> { HeroCode.All }, // BDEW
        treasureType: [TreasureType.DungeonTreasureMagicItems],
        magicItemType: [MagicItemType.Item],
        costSell: 200,
        imagePath: "images/equipment/AmuletOfFury.png",
        inventorySlot: InventorySlot.Neck
    );

    public static MagicItemData ArrowOfSlaying => new(
        "Arrow of Slaying",
        "A thick black light drips from the end of this arrow, consuming nearby energy and chilling the air.",
        "The magical venom that permeates this weapon can fell even the toughest monster. If your Warrior hits a Monster with this arrow, roll 1D6. On a score of 1, 2 or 3 the arrow does normal damage. On a score of 4, 5 or 6 the Monster is immediately slain. Use once, then discard.",
        treasureTableDiceResults: [14],
        ruleUsages: [RuleUsage.OneUseOnly, RuleUsage.DiscardAfterUse],
        new List<HeroCode> { HeroCode.B, HeroCode.E }, // B and E
        treasureType: [TreasureType.DungeonTreasureMagicItems],
        magicItemType: [MagicItemType.Item],
        costSell: 500,
        imagePath: "images/equipment/ArrowOfSlaying.png",
        inventorySlot: InventorySlot.Pouch
    );

    public static MagicItemData CrownOfNight => new(
        "Crown of Night",
        "This jet black crown is fashioned from bands of iron and engraved with powerful runes that crackle and spit with an incandescent blue light.",
        "While wearing this crown your Warrior may attempt to resist any one spell cast against him per turn, just as if he had the Magic Resistance Ability that some Monsters get. Roll 1D6. On a score of 1-5 the crown fails to stop the spell and it affects your Warrior as normal. On a score of 6 the crown works and the spell doesn't affect him.",
        treasureTableDiceResults: [15],
        ruleUsages: [RuleUsage.None],
        new List<HeroCode> { HeroCode.W },
        treasureType: [TreasureType.DungeonTreasureMagicItems],
        magicItemType: [MagicItemType.Item],
        costSell: 300,
        imagePath: "images/equipment/CrownOfNight.png",
        inventorySlot: InventorySlot.Head
    );

    public static MagicItemData TalismanOfJet => new(
        "Talisman of Jet",
        "This glittering black jewel feels warm to the touch and pulses when picked up.",
        "This talisman allows a Wizard to exchange the spells he has learnt for new ones. At the start of the game you may roll 1D6 to see if your Wizard can exchange one of his spells for another. On a score of 1 the exchange fails, the talisman's power is exhausted and it crumbles to dust. On a score of 2 or more you may exchange any one of the Wizard's spells for one of the same casting number. Once drained the talisman is useless and worthless.",
        treasureTableDiceResults: [16],
        ruleUsages: [RuleUsage.None],
        new List<HeroCode> { HeroCode.W },
        treasureType: [TreasureType.DungeonTreasureMagicItems],
        magicItemType: [MagicItemType.Item],
        costSell: 600,
        imagePath: "images/equipment/TalismanOfJet.png",
        inventorySlot: InventorySlot.Neck
    );

    public static MagicItemData SpellRing => new(
        "Spell Ring",
        "Any Wizard recognises this as a potent magical ring, capable of storing magical knowledge.",
        "As soon as your Warrior finds the ring take one Spell card at random: this is the spell that is stored in the Spell Ring at the moment. The bearer of the ring may cast the stored spell automatically at any time. After use, the ring is drained until the start of the next dungeon, when you can take another Spell card, and so on. One use per adventure.",
        treasureTableDiceResults: [21],
        ruleUsages: [RuleUsage.OncePerDungeon, RuleUsage.Rechargeable],
        new List<HeroCode> { HeroCode.All }, // BDEW
        treasureType: [TreasureType.DungeonTreasureMagicItems],
        magicItemType: [MagicItemType.Item],
        costSell: 500,
        imagePath: "images/equipment/SpellRing.png",
        inventorySlot: InventorySlot.Fingers
    );

    public static MagicItemData DestroyMagicScroll => new(
        "Destroy Magic Scroll",
        "This piece of crisp white parchment rustles and crackles as it is handled, its spidery, silver lettering shifting across the page as you try and read it.",
        "This scroll allows the Wizard to automatically dispel and destroy any one spell cast against him or his companions. By destroying the spell the Wizard prevents the target from casting it ever again. If you roll a destroyed spell on a Monster's Spell Table when determining which spell it casts, roll again. One use, then discard.",
        treasureTableDiceResults: [22],
        ruleUsages: [RuleUsage.OneUseOnly, RuleUsage.DiscardAfterUse],
        new List<HeroCode> { HeroCode.W },
        treasureType: [TreasureType.DungeonTreasureMagicItems],
        magicItemType: [MagicItemType.Item],
        costSell: 350,
        imagePath: "images/equipment/DestroyMagicScroll.png",
        inventorySlot: InventorySlot.Pouch
    );

    public static MagicItemData CloakOfInvisibility => new(
        "Cloak of Invisibility",
        "This cloak catches the light in a very strange manner, becoming transparent in places as if it were full of holes.",
        "While wearing this cloak your Warrior becomes invisible and therefore cannot be attacked. He may fight as normal. The cloak contains enough power to keep your Warrior invisible for 1 turn per adventure. One use per adventure.",
        treasureTableDiceResults: [23],
        ruleUsages: [RuleUsage.None],
        new List<HeroCode> { HeroCode.All }, // BDEW
        treasureType: [TreasureType.DungeonTreasureMagicItems],
        magicItemType: [MagicItemType.Item],
        costSell: 200,
        imagePath: "images/equipment/CloakOfInvisibility.png",
        inventorySlot: InventorySlot.Back
    );

    public static MagicItemData ArrowsOfPiercing => new(
    "Arrows of Piercing",
    "These white arrows have magically sharpened tips and are reputed to be able to pierce the toughest armour or hide at a thousand paces.",
    "Each time your Warrior successfully hits his target with one of these arrows roll an additional D6. On a score of 1, 2, 3 or 4 the arrow fails to have any additional effect and you should determine damage as normal. On a score of 5 or 6 (6 if the armour is magical) the arrow goes straight through the target's armour as if it wasn't there and you should determine damage without it. There are enough arrows to last one adventure.",
    treasureTableDiceResults: [24],
    ruleUsages: [RuleUsage.None],
    new List<HeroCode> { HeroCode.B, HeroCode.E, HeroCode.W }, // BEW
    treasureType: [TreasureType.DungeonTreasureMagicItems],
    magicItemType: [MagicItemType.Item],
    costSell: 300,
    imagePath: "images/equipment/ArrowsOfPiercing.png",
        inventorySlot: InventorySlot.Pouch
);

    public static MagicItemData RingOfDadaan => new(
        "The Ring of Dadaan",
        "This ring feels unusually heavy for its size and crackles with power.",
        "The Ring of Dadaan allows a Warrior to cast a spell once per adventure. As soon as your Warrior finds the ring take one Spell card at random: this is the spell that is stored in the ring. The bearer of the ring may cast the stored spell automatically at any time. After use, the ring is drained of all magic and becomes worthless. One use, then discard.",
        treasureTableDiceResults: [25],
        ruleUsages: [RuleUsage.OneUseOnly, RuleUsage.DiscardAfterUse],
        new List<HeroCode> { HeroCode.All },
        treasureType: [TreasureType.DungeonTreasureMagicItems],
        magicItemType: [MagicItemType.Item],
        costSell: 200,
        imagePath: "images/equipment/RingOfDadaan.png",
        inventorySlot: InventorySlot.Fingers
    );

    public static MagicItemData BootsOfLeaping => new(
        "Boots of Leaping",
        "These boots are fashioned from the tough leather of a Wyvern's wings.",
        "These boots allow your Warrior to leap 1 square in any direction as part of his move, landing in the square beyond. Any obstacle in the square being leaped is ignored, though it still counts as 1 square of movement. These boots may be used once per turn.",
        treasureTableDiceResults: [26],
        ruleUsages: [RuleUsage.OncePerTurn],
        new List<HeroCode> { HeroCode.All },
        treasureType: [TreasureType.DungeonTreasureMagicItems],
        magicItemType: [MagicItemType.Item],
        costSell: 400,
        imagePath: "images/equipment/BootsOfLeaping.png",
        inventorySlot: InventorySlot.Legs
    );

    public static MagicItemData BootsOfSwiftness => new(
        "Boots of Swiftness",
        "As soon as these boots are put on the rest of the world seems to slow down.",
        "While wearing these boots your Warrior gets +1 Movement.",
        treasureTableDiceResults: [31],
        ruleUsages: [RuleUsage.None],
        new List<HeroCode> { HeroCode.All },
        treasureType: [TreasureType.DungeonTreasureMagicItems],
        magicItemType: [MagicItemType.Item],
        costSell: 200,
        imagePath: "images/equipment/BootsOfSwiftness.png",
        inventorySlot: InventorySlot.Legs
    );

    public static MagicItemData BootsOfFlight => new(
        "Boots of Flight",
        "These elegant boots float an inch or so off the ground, their outline shimmering with magical energy.",
        "While wearing these boots your Warrior may levitate a few inches above the ground while moving. While airborne your Warrior may pass over chasms, pits, etc. unhindered and anyone who attacks him is at -1 on his to hit roll. Lasts one adventure, then discard.",
        treasureTableDiceResults: [32],
        ruleUsages: [RuleUsage.None],
        new List<HeroCode> { HeroCode.All },
        treasureType: [TreasureType.DungeonTreasureMagicItems],
        magicItemType: [MagicItemType.Item],
        costSell: 750,
        imagePath: "images/equipment/BootsOfFlight.png",
        inventorySlot: InventorySlot.Legs
    );

    public static MagicItemData BootsOfBattle => new(
        "Boots of Battle",
        "These sturdy iron-shod boots are magically made to be an exact fit for whoever wears them.",
        "While wearing these boots your Warrior gets an extra kick attack at -1 to hit and +1 Strength.",
        treasureTableDiceResults: [33],
        ruleUsages: [RuleUsage.None],
        new List<HeroCode> { HeroCode.All },
        treasureType: [TreasureType.DungeonTreasureMagicItems],
        magicItemType: [MagicItemType.Item],
        costSell: 250,
        imagePath: "images/equipment/BootsOfBattle.png",
        inventorySlot: InventorySlot.Legs
    );

    public static MagicItemData PotionOfFlight => new(
        "Potion of Flight",
        "The contents of this bottle bubble and hiss as they are drunk, burning the throat and searing the tongue.",
        "After drinking this potion your Warrior levitates a few inches above the ground while moving. While airborne your Warrior may pass over chasms, pits, etc. unhindered and anyone who attacks him is at -1 on his to hit roll. Lasts one turn.",
        treasureTableDiceResults: [34],
        ruleUsages: [RuleUsage.None],
        new List<HeroCode> { HeroCode.All },
        treasureType: [TreasureType.DungeonTreasureMagicItems],
        magicItemType: [MagicItemType.Item],
        costSell: 250,
        imagePath: "images/equipment/PotionOfFlight.png",
        inventorySlot: InventorySlot.Pouch
    );

    public static MagicItemData PotionOfHealing => new(
        "Potion of Healing",
        "This green bottle contains a sweet-smelling liquid with a treacly consistency.",
        "Upon drinking this potion your Warrior regains 1D6 Wounds.",
        treasureTableDiceResults: [35],
        ruleUsages: [RuleUsage.None],
        new List<HeroCode> { HeroCode.All },
        treasureType: [TreasureType.DungeonTreasureMagicItems],
        magicItemType: [MagicItemType.Item],
        costSell: 200,
        imagePath: "images/equipment/PotionOfHealing.png",
        inventorySlot: InventorySlot.Pouch
    );

    public static MagicItemData PotionOfInvisibility => new(
        "Potion of Invisibility",
        "This vial contains a multi-coloured liquid that swirls sluggishly and gives off heady vapours.",
        "After drinking this potion your Warrior becomes invisible and therefore cannot be attacked. He may fight as normal, but may not cast spells if he has that ability. Lasts one turn.",
        treasureTableDiceResults: [36],
        ruleUsages: [RuleUsage.None],
        new List<HeroCode> { HeroCode.All },
        treasureType: [TreasureType.DungeonTreasureMagicItems],
        magicItemType: [MagicItemType.Item],
        costSell: 200,
        imagePath: "images/equipment/PotionOfInvisibility.png",
        inventorySlot: InventorySlot.Pouch
    );

    public static MagicItemData PotionOfStrength => new(
    "Potion of Strength",
    "An intoxicating liquid flows from this bottle, bringing a sense of power and might to whoever drinks it.",
    "After drinking this potion your Warrior gets +1D6 Strength. Lasts for one turn.",
    treasureTableDiceResults: [41],
    ruleUsages: [RuleUsage.None],
    new List<HeroCode> { HeroCode.All },
    treasureType: [TreasureType.DungeonTreasureMagicItems],
    magicItemType: [MagicItemType.Item],
    costSell: 100,
    imagePath: "images/equipment/PotionOfStrength.png",
        inventorySlot: InventorySlot.Pouch
);

    public static MagicItemData PotionOfDisguise => new(
        "Potion of Disguise",
        "This black liquid has no taste and leaves no trace of moisture on the lips.",
        "After drinking this potion your Warrior will not be attacked or pinned as long as he does not initiate a combat. As soon as your Warrior attacks a target in any way the potion's effects wear off.",
        treasureTableDiceResults: [42],
        ruleUsages: [RuleUsage.None],
        new List<HeroCode> { HeroCode.All },
        treasureType: [TreasureType.DungeonTreasureMagicItems],
        magicItemType: [MagicItemType.Item],
        costSell: 100,
        imagePath: "images/equipment/PotionOfDisguise.png",
        inventorySlot: InventorySlot.Pouch
    );

    public static MagicItemData PotionOfWaterWalking => new(
        "Potion of Water Walking",
        "This effervescent liquid has a salty tang reminiscent of the sea.",
        "After drinking this potion your Warrior can walk over areas of water at a rate of (3 x his normal Movement) squares per turn. Lasts for one turn.",
        treasureTableDiceResults: [43],
        ruleUsages: [RuleUsage.None],
        new List<HeroCode> { HeroCode.All },
        treasureType: [TreasureType.DungeonTreasureMagicItems],
        magicItemType: [MagicItemType.Item],
        costSell: 100,
        imagePath: "images/equipment/PotionOfWaterWalking.png",
        inventorySlot: InventorySlot.Pouch
    );

    public static MagicItemData PotionOfToughness => new(
        "Potion of Toughness",
        "Upon drinking this red-flecked liquid you feel your muscles bulge and your sinews toughen.",
        "After drinking this potion your Warrior gets +3 Toughness. Lasts for one turn.",
        treasureTableDiceResults: [44],
        ruleUsages: [RuleUsage.None],
        new List<HeroCode> { HeroCode.All },
        treasureType: [TreasureType.DungeonTreasureMagicItems],
        magicItemType: [MagicItemType.Item],
        costSell: 100,
        imagePath: "images/equipment/PotionOfToughness.png",
        inventorySlot: InventorySlot.Pouch
    );

    public static MagicItemData ProtectionRing => new(
        "Protection Ring",
        "The image of a shield is engraved on the uppermost surface of this small ring.",
        "While wearing this ring your Warrior gets +1 Toughness.",
        treasureTableDiceResults: [45],
        ruleUsages: [RuleUsage.None],
        new List<HeroCode> { HeroCode.All },
        treasureType: [TreasureType.DungeonTreasureMagicItems],
        magicItemType: [MagicItemType.Item],
        costSell: 300,
        imagePath: "images/equipment/ProtectionRing.png",
        inventorySlot: InventorySlot.Fingers
    );

    public static MagicItemData RingOfInvisibility => new(
        "Ring of Invisibility",
        "As soon as you slip this ring onto your finger you fade from sight.",
        "While wearing this ring your Warrior is invisible and therefore cannot be attacked. He may fight as normal. One use per adventure. Lasts for one turn.",
        treasureTableDiceResults: [46],
        ruleUsages: [RuleUsage.None],
        new List<HeroCode> { HeroCode.All },
        treasureType: [TreasureType.DungeonTreasureMagicItems],
        magicItemType: [MagicItemType.Item],
        costSell: 200,
        imagePath: "images/equipment/RingOfInvisibility.png",
        inventorySlot: InventorySlot.Fingers
    );

    public static MagicItemData RingOfPower => new(
        "Ring of Power",
        "This simple band of stone slips easily onto your finger, contracting until it is a perfect fit.",
        "While wearing this ring one of your Warrior’s characteristics is increased by +1. Choose the characteristic the first time it is worn.",
        treasureTableDiceResults: [51],
        ruleUsages: [RuleUsage.None],
        new List<HeroCode> { HeroCode.All },
        treasureType: [TreasureType.DungeonTreasureMagicItems],
        magicItemType: [MagicItemType.Item],
        costSell: 500,
        imagePath: "images/equipment/RingOfPower.png",
        inventorySlot: InventorySlot.Fingers
    );

    public static MagicItemData ArkaiPowder => new(
        "Arkai's Powder",
        "This silver dust swirls in its casket as if shifted by an unseen finger.",
        "After your Warrior has consumed this powder his movements speed up and he may immediately move another 3D6 squares, ignoring pinning. Arkai's powder may be consumed at any time. Use once, then discard.",
        treasureTableDiceResults: [52],
        ruleUsages: [RuleUsage.None],
        new List<HeroCode> { HeroCode.All },
        treasureType: [TreasureType.DungeonTreasureMagicItems],
        magicItemType: [MagicItemType.Item],
        costSell: 100,
        imagePath: "images/equipment/ArkaiPowder.png",
        inventorySlot: InventorySlot.Pouch
    );

    public static MagicItemData CharmOfLearning => new(
        "Charm of Learning",
        "As soon as you put on this charm the world seems to have a clearer definition and edge...",
        "This charm allows your Warrior to assimilate the knowledge required for training very quickly indeed. It costs him 300 less gold than usual to train to the next Battle-level. Use once, then discard.",
        treasureTableDiceResults: [53],
        ruleUsages: [RuleUsage.None],
        new List<HeroCode> { HeroCode.All },
        treasureType: [TreasureType.DungeonTreasureMagicItems],
        magicItemType: [MagicItemType.Item],
        costSell: 100,
        imagePath: "images/equipment/CharmOfLearning.png",
        inventorySlot: InventorySlot.Pouch
    );

    public static MagicItemData RingOfSureSeeing => new(
        "Ring of Sure Seeing",
        "This ring has a large gem set in its surface that, in times of danger, shows a picture of what is to come.",
        "This ring allows you to re-roll any single Hazard or Settlement Event roll for your Warrior. You must take the result of the second roll. Use once, then discard.",
        treasureTableDiceResults: [54],
        ruleUsages: [RuleUsage.None],
        new List<HeroCode> { HeroCode.All },
        treasureType: [TreasureType.DungeonTreasureMagicItems],
        magicItemType: [MagicItemType.Item],
        costSell: 200,
        imagePath: "images/equipment/RingOfSureSeeing.png",
        inventorySlot: InventorySlot.Fingers
    );

    public static MagicItemData GemsOfLife => new(
        "Gems of Life",
        "These small gems sparkle with a strange, otherworldly energy.",
        "These gems come as a pair. One should be worn while the other is kept in a safe place away from the dungeon. If the wearer is killed, shortly after his death his body starts to dwindle in size until it is a pinprick of light contained within the gem. The only things left behind are items of mundane equipment, such as bandages, the lantern or a rope. If the other Warriors survive the rest of the dungeon and bring the two gems back together, their magical power recalls the dead Warrior, alive and well. Just as he was before the adventure started. Use once, then discard.",
        treasureTableDiceResults: [55],
        ruleUsages: [RuleUsage.None],
        new List<HeroCode> { HeroCode.All },
        treasureType: [TreasureType.DungeonTreasureMagicItems],
        magicItemType: [MagicItemType.Item],
        costSell: 700,
        imagePath: "images/equipment/GemsOfLife.png",
        inventorySlot: InventorySlot.Pouch
    );

    public static MagicItemData BraceletOfTransformation => new(
        "Bracelet of Transformation",
        "This plain bronze bracelet has a single rune embossed on its surface.",
        "Upon donning this bracelet your Warrior may take on the appearance (and only the appearance) of any other creature. While transformed your Warrior will not be attacked or pinned as long as he does not initiate combat. As soon as your Warrior attacks a target in any way the bracelet's effects wear off. One use per adventure.",
        treasureTableDiceResults: [56],
        ruleUsages: [RuleUsage.None],
        new List<HeroCode> { HeroCode.All },
        treasureType: [TreasureType.DungeonTreasureMagicItems],
        magicItemType: [MagicItemType.Item],
        costSell: 350,
        imagePath: "images/equipment/BraceletOfTransformation.png",
        inventorySlot: InventorySlot.Hands
    );

    public static MagicItemData Lifestone => new(
        "Lifestone",
        "The Lifestone has the power to drain the life energy from the surrounding area and transfer it to its wearer.",
        "Upon invoking the Lifestone choose any other Warrior in the party. Your Warrior now has the same number of Wounds as this Warrior, while his are changed to the number your Warrior had. In effect, their Wounds are swapped. This spell may never be used to take a Warrior above his Starting Wounds, which remain as they were. One use per adventure.",
        treasureTableDiceResults: [61],
        ruleUsages: [RuleUsage.OncePerDungeon],
        new List<HeroCode> { HeroCode.All },
        treasureType: [TreasureType.DungeonTreasureMagicItems],
        magicItemType: [MagicItemType.Item],
        costSell: 500,
        imagePath: "images/equipment/Lifestone.png",
        inventorySlot: InventorySlot.Neck
    );

    public static MagicItemData BraceletOfAshain => new(
        "Bracelet of Ashain",
        "This slim golden band fits comfortably around the wearer's forearm, even on top of armour.",
        "While wearing this bracelet your Warrior gets +3 Starting Wounds.",
        treasureTableDiceResults: [62],
        ruleUsages: [RuleUsage.None],
        new List<HeroCode> { HeroCode.All },
        treasureType: [TreasureType.DungeonTreasureMagicItems],
        magicItemType: [MagicItemType.Item],
        costSell: 350,
        imagePath: "images/equipment/BraceletOfAshain.png",
        inventorySlot: InventorySlot.Hands
    );

    public static MagicItemData CircletOfWrath => new(
        "Circlet of Wrath",
        "This band of silvered, luminescent metal, worn around the forehead, glistens and gleams with an unnatural light.",
        "This circlet allows the wearer to enter a blood rage of destruction at will. Upon entering this state roll a D6. On a score of 2 or more your Warrior gets double Attacks. On a score of a 1 your Warrior gets double Attacks but must move towards the nearest Warrior it is possible for him to attack and fight him instead of a Monster. In addition, while in this state your Warrior may not be pinned. One use per adventure. Lasts for one turn.",
        treasureTableDiceResults: [63],
        ruleUsages: [RuleUsage.OncePerDungeon],
        new List<HeroCode> { HeroCode.All },
        treasureType: [TreasureType.DungeonTreasureMagicItems],
        magicItemType: [MagicItemType.Item],
        costSell: 400,
        imagePath: "images/equipment/CircletOfWrath.png",
        inventorySlot: InventorySlot.Head
    );

    public static MagicItemData BeltOfGagron => new(
        "Belt of Gagron",
        "This thick leather belt belonged to the Dwarf Gagron the Giantslayer. It possesses the magical property of staunching serious wounds and knitting torn flesh back together.",
        "Each time your Warrior is reduced to zero Wounds while wearing this belt roll 1D6 at the end of the turn (as long as your Warrior has taken no other form of healing during the turn). On a score of 1 or 2 the belt has no effect and your Warrior remains unconscious. On a score of 3, 4 or 5 the belt restores 1D6 of your Warrior's Wounds. On a score of 6 the belt restores 2D6 of your Warrior's Wounds. The Belt of Gagron cannot be removed.",
        treasureTableDiceResults: [64],
        ruleUsages: [RuleUsage.None],
        new List<HeroCode> { HeroCode.All },
        treasureType: [TreasureType.DungeonTreasureMagicItems],
        magicItemType: [MagicItemType.Item],
        costSell: 500,
        imagePath: "images/equipment/BeltOfGagron.png",
        inventorySlot: InventorySlot.Waist
    );

    public static MagicItemData StoneOfTransmutation => new(
        "Stone of Transmutation",
        "This small, plain stone hangs from a delicate copper chain.",
        "The item may be used to transmute a single Monster into stone, thereby killing it. To determine whether the stone works roll 1D6 and add your Warrior's Battle-level. If the total is greater than the target Monster's current Wounds it is turned into a statue. If the total is equal to or less than the target Monster's current Wounds the spell fails. Use once, then discard.",
        treasureTableDiceResults: [65],
        ruleUsages: [RuleUsage.OneUseOnly],
        new List<HeroCode> { HeroCode.All },
        treasureType: [TreasureType.DungeonTreasureMagicItems],
        magicItemType: [MagicItemType.Item],
        costSell: 200,
        imagePath: "images/equipment/StoneOfTransmutation.png",
        inventorySlot: InventorySlot.Neck
    );

    public static MagicItemData GauntletOfDamzhar => new(
        "Gauntlet of Damzhar",
        "This thick iron gauntlet is covered with studs in the shape of Dwarf runes.",
        "A Gauntlet of Damzhar gives the wearer +1 Attack at -1 to hit and at +1 to\r\nStrength.\r\nIf your Warrior wears two gauntlets of Damzhar, their combined power gives\r\nan additional +1 Attack (making a total of +3: 1 for each Gauntlet plus +1 for\r\ntheir combined attack) at +1 to hit and causing 4D6 damage.",
        treasureTableDiceResults: [66],
        ruleUsages: [RuleUsage.None],
        new List<HeroCode> { HeroCode.All },
        treasureType: [TreasureType.DungeonTreasureMagicItems],
        magicItemType: [MagicItemType.Item],
        costSell: 500,
        imagePath: "images/equipment/GauntletOfDamzhar.png",
        inventorySlot: InventorySlot.Hands
    );

    public static MagicItemData? GetMagicItemByName(string name)
    {
        var type = typeof(MagicItemLibrary);
        var props = type.GetProperties(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static);

        foreach (var prop in props)
        {
            if (prop.PropertyType == typeof(MagicItemData))
            {
                var item = (MagicItemData)prop.GetValue(null);
                if (item.Name.Equals(name, StringComparison.OrdinalIgnoreCase))
                    return item;
            }
        }
        return null;
    }
}
