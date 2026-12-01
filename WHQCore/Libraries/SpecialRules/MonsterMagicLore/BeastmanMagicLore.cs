namespace WHQCore.Libraries.SpecialRules.MonsterMagicLore;

public static class BeastmanMagicLore
{
    public static MonsterMagicLore Create()
    {
        return new MonsterMagicLore
        {
            Name = "Beastman Magic",

            Description = "A Beastman Shaman may cast spells at the start of each Monsters' Phase. Roll 2D6 on the Beastman Magic table to determine which spell is cast.",

            Spells =
            [
                new MonsterMagicSpell
                {
                    Roll = "2-5",
                    Name = "Failure",
                    Description = "The Shaman fails to cast a spell."
                },

                new MonsterMagicSpell
                {
                    Roll = "6",
                    Name = "Battle Lust",
                    Description = "The Shaman gives an extra (1 × Dungeon Level) Attacks to the Monsters in combat with the Warriors, distributed as evenly as possible."
                },

                new MonsterMagicSpell
                {
                    Roll = "7",
                    Name = "Doombolt",
                    Description = "A bolt of black fire bursts from the Shaman's palm towards one of the Warriors. Draw a Warrior counter to determine which Warrior is hit. The Doombolt inflicts (2 × Dungeon Level) Wounds, with no modifiers for Toughness or armour."
                },

                new MonsterMagicSpell
                {
                    Roll = "8",
                    Name = "Hand of Dust",
                    Description = "The Shaman may attack any single adjacent Warrior. If there is more than one eligible target, take a Warrior counter to determine which one the Shaman attacks. Roll 1D6 for the chosen Warrior and add his Strength to the score. Roll 2D6 for the Shaman and add his Strength to the score. The highest score wins. If the Warrior wins the spell fails. If the Shaman wins, the Warrior suffers (2 × Dungeon Level) Wounds with no modifiers for Toughness or armour. If the Shaman is not in hand-to-hand combat, ignore this result and re-roll on this table."
                },

                new MonsterMagicSpell
                {
                    Roll = "9",
                    Name = "Blade Wind",
                    Description = "The Shaman summons a storm of slashing blades. Take a Warrior counter to determine who is affected. That Warrior suffers (Dungeon Level) D6 Wounds, modified for Toughness and armour as usual."
                },

                new MonsterMagicSpell
                {
                    Roll = "10",
                    Name = "Soul Drain",
                    Description = "The Shaman creates a storm of dark magic. Roll 1D6 for each Warrior, adding his Toughness to the score. If the total is equal to or greater than the Dungeon Level he suffers no ill effects. If the score is less than the Dungeon Level the Warrior suffers (1D6 + Dungeon Level) Wounds and the Shaman gains the same amount. The Shaman may never gain more Wounds than he started with. Any excess Wounds are lost in the warp. A Warrior reduced to zero Wounds by this spell is immediately killed and may not be brought back to life except by effects that raise the dead."
                },

                new MonsterMagicSpell
                {
                    Roll = "11",
                    Name = "Arnizipal's Black Horror",
                    Description = "A black cloud issues from the Shaman's mouth, engulfing the Warriors in darkness. Roll 1D6 for each Warrior, adding his Strength to the score. If the total is 7 or more he suffers no ill effects. If the score is 6 or less he suffers (Dungeon Level) D6 Wounds, with no modifier for armour."
                },

                new MonsterMagicSpell
                {
                    Roll = "12",
                    Name = "Malediction of Nagash",
                    Description = "The Shaman causes cuts to open up on the body of one of the Warriors. Draw a Warrior counter to determine which Warrior is hit. For 1 turn that Warrior is unable to move, fire a missile weapon, and is at -2 to all of his to hit rolls in close combat. Now, and at the start of each subsequent turn, the same Warrior loses (1 × Dungeon Level) Wounds, with no modifiers for Toughness or armour, until the Shaman is dead."
                }
            ]
        };
    }
}