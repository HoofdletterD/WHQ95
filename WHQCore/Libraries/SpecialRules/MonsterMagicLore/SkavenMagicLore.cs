namespace WHQCore.Libraries.SpecialRules.MonsterMagicLore;

public static class SkavenMagicLore
{
    public static MonsterMagicLore Create()
    {
        return new MonsterMagicLore
        {
            Name = "Skaven Magic",

            Description = "A Skaven spellcaster may cast one or more spells at the start of each Monsters' Phase. Roll the relevant number of D6 according to the spellcaster's Magic Rating to determine which spells are cast.",

            Spells =
            [
                new MonsterMagicSpell
                {
                    Roll = "1",
                    Name = "Warp Power",
                    Description = "The Skaven uses the power of the warp to heal himself, curing 2D6 Wounds up to a maximum of his Starting Wounds. If the Skaven is already at his Starting Wounds score, re-roll this result."
                },

                new MonsterMagicSpell
                {
                    Roll = "2",
                    Name = "Pestilent Breath",
                    Description = "The Skaven opens its jaws and black, pestilential fumes pour out and flood into the dungeon. Roll 1D6 for each Warrior and add his Toughness to the score. If the total is greater than 7 he is unaffected. If the total is 7 or less he suffers (1D3 × Dungeon Level) Wounds, with no modifiers for Toughness or armour."
                },

                new MonsterMagicSpell
                {
                    Roll = "3",
                    Name = "Warp Lightning",
                    Description = "Screeching in fury, the Skaven points its clawed hand at one of the Warriors and blasts him with a streak of warp lightning. Draw a Warrior counter to determine who is targeted. The bolt causes (2D6 + Dungeon Level) Wounds, with no modifier for armour."
                },

                new MonsterMagicSpell
                {
                    Roll = "4",
                    Name = "Wither",
                    Description = "A greenish pallid glow spreads from the Skaven's outstretched paw. All adjacent Warriors suffer (1D6 + Dungeon Level) Wounds, with no modifiers for Toughness or armour. If there are no Warriors adjacent to the Skaven, re-roll this result."
                },

                new MonsterMagicSpell
                {
                    Roll = "5",
                    Name = "Putrefy",
                    Description = "The Warriors see their surroundings begin to rot and decay, with worms and maggots writhing upon the bodies of the dead and wounded. Roll 1D6 for each Warrior. On a score of 5 or 6 that Warrior is unaffected. On a score of 1, 2, 3 or 4 that Warrior may do nothing at all in the next Warriors' Phase."
                },

                new MonsterMagicSpell
                {
                    Roll = "6",
                    Name = "Scorch",
                    Description = "Flames engulf one of the Warriors, turning him into an incandescent column of fire. Draw a Warrior counter to determine who is targeted. The flames cause 4D6 Wounds, with no modifiers for Toughness or armour."
                }
            ]
        };
    }
}