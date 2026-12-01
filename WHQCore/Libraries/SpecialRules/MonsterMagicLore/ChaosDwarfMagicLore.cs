namespace WHQCore.Libraries.SpecialRules.MonsterMagicLore;

public static class ChaosDwarfMagicLore
{
    public static MonsterMagicLore Create()
    {
        return new MonsterMagicLore
        {
            Name = "Chaos Dwarf Magic",

            Description = "A Chaos Dwarf Sorcerer may cast one or more spells at the start of each Monsters' Phase, depending on his Magic Rating. Roll the relevant number of D6 on the Chaos Dwarf Magic table to determine which spells are cast.",

            Spells =
            [
                new MonsterMagicSpell
                {
                    Roll = "1",
                    Name = "Doomroar",
                    Description = "The Chaos Dwarf Sorcerer takes on the shape of the mighty Bull God Hashut and, with a shake of his horned head, gives a terrifying roar that goads his minions into action. This turn all Monsters gain +1 Attacks."
                },

                new MonsterMagicSpell
                {
                    Roll = "2",
                    Name = "Eruption",
                    Description = "The ground beneath one of the Warrior's feet erupts in a plume of magma. Draw a Warrior counter to determine which Warrior is affected. He suffers 5D6 Wounds, modified for Toughness and armour as usual."
                },

                new MonsterMagicSpell
                {
                    Roll = "3",
                    Name = "Ash Cloud",
                    Description = "The dungeon is suddenly filled with clouds of smoke and ash. All Warriors suffer -2 to their to hit rolls for the next Warriors' Phase."
                },

                new MonsterMagicSpell
                {
                    Roll = "4",
                    Name = "Sorcerer's Curse",
                    Description = "Cackling hideously, the Chaos Dwarf Sorcerer utters a terrible curse on one of the Warriors. Draw a Warrior counter to determine who is affected. Unless he is given a healing potion or a healing spell is cast on him immediately, the Warrior is turned to stone and removed from the game. If treated, roll 1D6. On a score of 1-4 the Warrior suffers -1 Movement, -1 Initiative and -1 to hit until the Sorcerer dies. On a score of 5-6 the spell has no effect."
                },

                new MonsterMagicSpell
                {
                    Roll = "5",
                    Name = "Lava Storm",
                    Description = "With a majestic sweep of his arm, the Sorcerer creates a stream of molten lava balls. There are 2D6 lava balls, distributed as evenly as possible amongst the Warriors. Each causes 2D6 Wounds with no modifier for armour."
                },

                new MonsterMagicSpell
                {
                    Roll = "6",
                    Name = "Flames of Azgorh",
                    Description = "The Sorcerer breathes out whirling tendrils of flame. Draw a Warrior counter to determine the primary target. The target and every model adjacent to him, whether friend or foe, suffers 2D6 Wounds with no modifiers for Toughness or armour. The Chaos Dwarf Sorcerer himself is immune to the effects of this spell."
                }
            ]
        };
    }
}