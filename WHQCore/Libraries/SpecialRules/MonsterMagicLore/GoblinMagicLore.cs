namespace WHQCore.Libraries.SpecialRules.MonsterMagicLore;

public static class GoblinMagicLore
{
    public static MonsterMagicLore Create()
    {
        return new MonsterMagicLore
        {
            Name = "Goblin Magic",

            Description = "A Goblin Shaman may cast one spell at the start of each Monsters' Phase. Roll 2D6 on the Goblin Magic table to determine which spell is cast.",

            Spells =
            [
                new MonsterMagicSpell
                {
                    Roll = "2-4",
                    Name = "Failure",
                    Description = "The Shaman fails to cast a spell."
                },

                new MonsterMagicSpell
                {
                    Roll = "5",
                    Name = "'Ere We Go",
                    Description = "The Shaman floods his allies with power. All Orcs and Goblins on the board gain +1 Attack this turn and +1 Toughness next turn."
                },

                new MonsterMagicSpell
                {
                    Roll = "6",
                    Name = "Waaagh!",
                    Description = "Roll 2D6 for each Warrior spellcaster on the board. If the score is equal to or greater than the Warrior's Battle-level he is knocked to the ground for 1 turn, during which time he may do nothing."
                },

                new MonsterMagicSpell
                {
                    Roll = "7",
                    Name = "Brain Bursta",
                    Description = "A bolt of power erupts from the Shaman's head. Draw a Warrior counter to determine which Warrior is targeted. Roll 2D6. If the score is greater than the target's Battle-level he is hit. Roll 1D6: 1 = the Warrior's head explodes and he is killed instantly, 2-5 = the Warrior suffers (2 × Dungeon Level) Wounds with no modifiers for Toughness or armour, 6 = the Warrior suffers 1D6 Wounds with no modifiers for Toughness or armour."
                },

                new MonsterMagicSpell
                {
                    Roll = "8",
                    Name = "Hand of Gork",
                    Description = "This spell moves the Shaman and any allied Monsters using missile weapons out of hand-to-hand combat with the Warriors. Move the Monsters so they are no longer adjacent to the Warriors, moving other Monsters to make room if necessary. If the Shaman is not in hand-to-hand combat, re-roll this result."
                },

                new MonsterMagicSpell
                {
                    Roll = "9",
                    Name = "Fist of Gork",
                    Description = "The Shaman's arms become enwrapped with glowing bands of power. Draw a Warrior counter to determine which Warrior is targeted. That Warrior suffers 1D6 hits at the Shaman's Strength +4."
                },

                new MonsterMagicSpell
                {
                    Roll = "10",
                    Name = "Da Krunch",
                    Description = "One of the Warriors is stamped on by the mighty Foot of Gork. Draw a Warrior counter to determine which Warrior is targeted. That Warrior suffers 1D6+10 Wounds."
                },

                new MonsterMagicSpell
                {
                    Roll = "11",
                    Name = "Mork Save Uz!",
                    Description = "Roll 1D6 for each spellcasting Warrior. On a score of 4, 5 or 6 all of that Warrior's remaining Power points are lost this turn. This does not affect any innate stored Power."
                },

                new MonsterMagicSpell
                {
                    Roll = "12",
                    Name = "'Eadbutt",
                    Description = "The Shaman magically 'eadbutts one of the Warrior spellcasters. If there is more than one spellcaster, draw a Warrior counter to determine which Warrior is targeted. Roll (1D6 + Dungeon Level) for the Shaman and (1D6 + Battle-level) for the target. If the Shaman wins or the result is a draw, add the two dice together. The target suffers that many Wounds with no modifiers for Toughness or armour and may not cast spells next turn. If the Warrior wins, the spell has no effect."
                }
            ]
        };
    }
}