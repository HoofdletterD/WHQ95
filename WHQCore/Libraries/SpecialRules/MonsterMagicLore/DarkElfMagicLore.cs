namespace WHQCore.Libraries.SpecialRules.MonsterMagicLore;

public static class DarkElfMagicLore
{
    public static MonsterMagicLore Create()
    {
        return new MonsterMagicLore
        {
            Name = "Dark Elf Magic",

            Description = "A Dark Elf Sorcerers may cast one or more spells at the start of each Monsters' Phase. Roll the relevant number of D6 according to the Sorcerer's Magic Rating to determine which spells are cast.",

            Spells =
            [
                new MonsterMagicSpell
                {
                    Roll = "2-4",
                    Name = "Failure",
                    Description = "The Sorcerer fails to cast this spell."
                },

                new MonsterMagicSpell
                {
                    Roll = "5",
                    Name = "Battle Lust",
                    Description = "The Sorcerer gives an extra (1 × Dungeon Level) Attacks to the Monsters in combat with the Warriors, distributed as evenly as possible."
                },

                new MonsterMagicSpell
                {
                    Roll = "6",
                    Name = "Doombolt",
                    Description = "A bolt of black fire bursts from the Sorcerer's palm towards one of the Warriors. Draw a Warrior counter to determine which Warrior is hit. The Doombolt inflicts (2 × Dungeon Level) Wounds, with no modifiers for Toughness or armour."
                },

                new MonsterMagicSpell
                {
                    Roll = "7",
                    Name = "Hand of Dust",
                    Description = "The Sorcerer may attack any single adjacent Warrior. If there is more than one eligible target, take a Warrior counter to determine who the Sorcerer attacks. Roll 1D6 for the chosen Warrior and add his Strength to the score. Roll 2D6 for the Sorcerer and add his Strength to the score. The highest score wins. If the Warrior wins the spell fails. If the Sorcerer wins the Warrior suffers (2 × Dungeon Level) Wounds with no modifiers for Toughness or armour. If the Chaos Sorcerer is not in hand-to-hand combat, ignore this result and re-roll on this table."
                },

                new MonsterMagicSpell
                {
                    Roll = "8",
                    Name = "Blade Wind",
                    Description = "The Sorcerer summons a storm of slashing blades. Take a Warrior counter to determine who is affected. That Warrior suffers (Dungeon Level) D6 Wounds, modified for Toughness and armour as usual."
                },

                new MonsterMagicSpell
                {
                    Roll = "9",
                    Name = "Soul Drain",
                    Description = "The Sorcerer creates a storm of dark magic. Roll 1D6 for each Warrior, adding his Toughness to the score. If the total is equal to or greater than the Dungeon Level he suffers no ill effects. If the score is less than the Dungeon Level the Warrior suffers (1D6 + Dungeon Level) Wounds and the Sorcerer gains the same amount. The Sorcerer may never gain more Wounds than he started with. Any excess Wounds are lost in the warp. A Warrior reduced to zero Wounds by this spell is immediately killed and may not be brought back to life except by effects that raise the dead."
                },

                new MonsterMagicSpell
                {
                    Roll = "10",
                    Name = "Arnizipal's Black Horror",
                    Description = "A black cloud issues from the Sorcerer's mouth, engulfing the Warriors in darkness. Roll 1D6 for each Warrior, adding his Strength to the score. If the total is 7 or more he suffers no ill effects. If the score is 6 or less he suffers (Dungeon Level) D6 Wounds, with no modifier for armour."
                },

                new MonsterMagicSpell
                {
                    Roll = "11",
                    Name = "Malediction of Nagash",
                    Description = "The Sorcerer causes cuts to open up on the body of one of the Warriors. Draw a Warrior counter to determine which Warrior is hit. For 1 turn that Warrior is unable to move, fire a missile weapon, and is at -2 to all of his to hit rolls in close combat. Now, and at the start of each subsequent turn, the same Warrior loses (1 × Dungeon Level) Wounds, with no modifiers for Toughness or armour, until the Sorcerer is dead."
                },

                new MonsterMagicSpell
                {
                    Roll = "12",
                    Name = "The Transformation of Kadon",
                    Description = "The Sorcerer transforms himself into one of the following monsters: 1-2 Wyvern, 3-4 Chimera, 5 Manticore, 6 Hydra. If the transformation turns the Sorcerer into a Monster of less value than himself, re-roll the spell. The Sorcerer remains transformed until either he or all of the Warriors are dead. While transformed he may not cast any further spells."
                }
            ]
        };
    }
}