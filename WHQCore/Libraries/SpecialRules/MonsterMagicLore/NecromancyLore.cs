namespace WHQCore.Libraries.SpecialRules.MonsterMagicLore;

public static class NecromancyLore
{
    public static MonsterMagicLore Create()
    {
        return new MonsterMagicLore
        {
            Name = "Necromantic Magic",

            Description = "At the start of each Monsters' Phase, a Necromancer may cast one or more spells, depending on his Magic Rating. Roll the relevant number of D6 on the Necromantic Magic table to determine which spells are cast.",

            Spells =
            [
                new MonsterMagicSpell
                {
                    Roll = "1",
                    Name = "Winds of Death",
                    Description = "Reduces all of the Warriors' Attacks by -1 for the next Warriors' Phase."
                },

                new MonsterMagicSpell
                {
                    Roll = "2",
                    Name = "Soul Drain",
                    Description = "Inflicts 2D6 Wounds, with no modifiers for Toughness or armour, on a single Warrior. Use the Warrior counters to determine which Warrior is affected."
                },

                new MonsterMagicSpell
                {
                    Roll = "3",
                    Name = "Deathchill",
                    Description = "Reduces a single Warrior's Toughness by -2. If this reduces his Toughness to 0 he is killed and may not be healed by any means except spells and magic items that can resurrect the dead. Use the Warrior counters to determine which Warrior is affected. If the Necromancer and all of his followers are destroyed, any surviving Warriors whose Toughness was reduced during the combat immediately recover the lost Toughness."
                },

                new MonsterMagicSpell
                {
                    Roll = "4",
                    Name = "Summon Skeletons",
                    Description = "The Necromancer summons 6 Skeletons. They are placed on the board immediately and may move and fight this turn."
                },

                new MonsterMagicSpell
                {
                    Roll = "5",
                    Name = "Summon Ghouls",
                    Description = "The Necromancer summons 6 Ghouls. They are placed on the board immediately and may move and fight this turn."
                },

                new MonsterMagicSpell
                {
                    Roll = "6",
                    Name = "Summon Mummies",
                    Description = "The Necromancer summons 1D6 Mummies. They are placed on the board immediately and may move and fight this turn."
                }
            ]
        };
    }
}