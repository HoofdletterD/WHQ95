using System.Reflection;
using System.Text.RegularExpressions;
﻿using WHQCore.Models;

namespace WHQCore.Libraries.SpecialRules;

public static class SpecialRulesLibrary
{

    public static SpecialRule Ambush(string value)
    {
        return new SpecialRule(
            "Ambush",
            $"Placed monsters will attack out of sequence.",
            "Some Monsters are able to Ambush the Warriors, springing from the darkness and attacking them before they have the chance to react. Each type of Monster with the Ambush ability has an Ambush Rating (n) that shows the score they need on 106 to successfully spring their Ambush. Daemonettes of Slaanesh, for instance, have Ambush 5+, and therefore need a score of 5 or 6 on 1D6 to successfully Ambush the Warriors. An Ambush Rating of 'A' indicates that the Monster automatically succeeds in making its Ambush and doesn't need to roll. Monsters that successfully carry out an Ambush may ignore the rule about waiting until the next Monsters' Phase before they attack. If the Monsters appear in the Power Phase, for instance, they are placed and make one set of attacks in that phase and attack in the Monsters' Phase. Once such Monsters have sprung their ambush they fight only in the Monsters' Phase from then on, as normal. Note that as any sort of attach may be an Ambush, special abilities that are also Ambushes are indicated with the suffix 'Ambush' in the Monster Tables. A Hydra, for instance, has the Breathe Fire 4 (Ambush A) Special Ability, indicating that it makes an automatically successful Ambush with its 4D6 damage Breathe Fire attack when it is first placed on the board",
            categories: ["Monster", "Placement"],
            imagePath: "images/Ambush_Icon.png"
        );
    }
    
    public static SpecialRule Fear(int rating)
    {
        return new SpecialRule(
            "Fear",
            $"Causes Fear with rating {rating}.",
            "Models affected by Fear must take a Leadership test at the start of their turn. Failure means they cannot move or attack that turn. The rating indicates the Leadership difficulty.",
            rating,
            ["Psychological", "Morale"],
            "images/fear_icon.png"
        );
    }

    public static SpecialRule Pinning(string value)
    {
        return new SpecialRule(
            "Pinning",
            $"Break from combat rolling {value}.",
            "If there is a Monster in a square adjacent to your Warrior at the start of the Warriors' Phase then your Warrior is 'pinned' by the Monster, and may not move. To escape from pinning you must roll a dice and score at least your pinning value (For this hero, {value}. If successful, the Warrior dodges out of the fight and is free to move normally. If unsuccessful, the Warrior must stay where he is and fight the Monster in hand-to-hand combat. He may not use a missile weapon while he is pinned. Note: No matter how many Monsters pin a Warrior in place, he only has to make one Pinning roll to escape.",
            categories: ["Combat", "Buff"],
            imagePath: "images/berserk_icon.png"
        );
    }

    public static SpecialRule MagicArmour()
    {
        return new SpecialRule(
            "Magic Armour",
            $"Additional Magical protection.",
            "Some Monsters wear Magic Armour that confers special abilities on them, just like the magic armour that the Warriors possess. In the Monsters' case though these hell-forged items are evil and corrupted and will destroy any Warrior who tries to wear or take them. If the Monster's entry indicates that it has magic armour roll 1D6 on the following table to determine what it is. A group of the same type of Monsters has the same magic armour, so you should roll for the group as a whole. 1: Chaos Armour. Every time the wearer is struck roll 1D6. On a score of 4, 5 or 6 the blow causes no damage. In addition, the wearer has Magic Resistance 5+. 2: Armour of Cursed Iron. This armour adds the value of the attacker's Strength to the wearer's Toughness, effectively cancelling it out. If the attacker has a Strength of 5, for instance, the armour gives the wearer +5 Toughness. 3: Armour of Doom. The magical field surrounding this armour and its wearer slows down any Warrior attacking the wearer. Any Warrior attacking a Monster who wears Armour of Doom suffers -1 to hit and -1 attacks. 4. Arcane Armour of Destruction. The powerful dark energies flowing within this armour strike back at its attackers. Each time a Warrior attacks a Monster wearing this armour and causes damage roll 1D6. On a score of a 1 the blow is thrown back at the Warrior as a blast of magical energy. He immediately suffers the Wounds he has just inflicted instead, modified for Toughness and armour. 5: Venom Armour. At the end of every turn in which a Warrior remains adjacent to the wearer of this armour he stands a chance of being poisoned by the venom that constantly oozes from it. Roll 1D6. If the score is a 1. 2 or 3 your Warrior takes 1D6 Wounds, with no modifiers for Toughness or armour. This attack is Fatal Damage. 6. Armour of Carnage. This armour gives the wearer +2 Toughness. In addition, it has a bloodthirsty will of its own, and forces its wearer into battle, even if he is actually dead. While the wearer lives the armour gives him +1 Attacks. Upon the wearer's death, roll 1D6 at the start of every subsequent turn. On a score of 1 or 2 the armour crashes to the floor, empty and dead. On a score of 3, 4, 5 or 6 the armour keeps fighting by itself, animated by the powerful magic within it. The armour has the same profile as the wearer, but only has one Attack. Any further Wounds inflicted on the armour have no effect at all. Note that Warriors' weapons that bypass armour only ignore the Toughness bonus the armour confers, not any other magic qualities it may possess. For example, a Bull Centaur Champion has Armour 2, and 'Magic Armour'. This means that as well as having armour that gives it +2 Toughness, the Bull Centaur's armour is magic too. If a Warrior using a sword that ignores armour hits the Bull Centaur, he ignores the Toughness bonus, but not any special magic abilities of the Monster's armour.",
            categories: ["Combat", "Defensive"],
            imagePath: "images/magic_armour.png"
        );
    }

    public static SpecialRule MagicAmbush()
    {
        return MagicAmbush("A");
    }

    public static SpecialRule MagicAmbush(string value)
    {
        return new SpecialRule(
            "Magic Ambush",
            $"May launch a magical ambush ({value}) before combat begins.",
            "Some Monsters are blindingly fast at making their attacks, and can make a Magic Ambush. A Magic Ambush works in exactly the same way as an Ambush, above, except that if the Monsters succeed it is impossible even for the Wizard (or any other spellcaster) to unleash a spell before their attacks start! In addition, if the Monster making the Magic Ambush is a spellcaster, in the first turn it may cast an extra set of spells as soon as it is placed. Those special abilities that are also Magical Ambushes are given the suffix 'Ambush, Magic'.",
            null,
            ["Combat", "Magic", "Ambush"],
            "images/magic_ambush_icon.png"
        );
    }

    public static SpecialRule ArmedWith(string weapon, int? strengthModifier = null)
    {
        return new SpecialRule(
            "Armed With",
            strengthModifier.HasValue
                ? $"Armed with {weapon} (STR {strengthModifier.Value})."
                : $"Armed with {weapon}.",
            "Some Monsters may be Armed With a choice of weapons. This entry indicates that on a 1D6 roll in the range a-b these Monsters are armed with weapon 1 and in the range c-d they are armed with weapon 2. For example, entry 43 on the Level 2 Monster Table for Goblins reads: Armed with [1-3] Bows (Str 1) or [4-6] Spears (Fight In Ranks). This indicates that on a 1D6 roll of 1, 2 or 3 all of the Goblins in the group are armed with Bows of Strength 1, while on a 4, 5 or 6 they are armed with Spears.",
            strengthModifier,
            ["Equipment", "Weapon"],
            "images/armed_with_icon.png")
        {
            Parameters = new RuleParameters()
                .Add("Weapon", weapon)
                .Add("StrengthModifier", strengthModifier ?? 0)
        };
    }

    public static SpecialRule Assassinate(int triggerRoll)
    {
        return new SpecialRule(
            "Assassinate",
            $"Ignores armour and ignores Toughness on a natural roll of {triggerRoll}+.",
            "A successful attack ignores armour. If the natural to-hit roll equals or exceeds the specified value, the attack also ignores the target's Toughness.",
            triggerRoll,
            ["Combat", "Damage"],
            "images/assassinate_icon.png"
        );
    }

    public static SpecialRule Break()
    {
        return new SpecialRule(
            "Break",
            "May flee when casualties are sustained.",
            "At the end of any turn in which one or more of these Monsters are killed, roll 1D6. If the score is greater than or equal to the number of remaining Monsters of that type, they flee and are removed from play. No Gold is awarded for Monsters that break and run.",
            null,
            ["Morale", "Psychological"],
            "images/break_icon.png"
        );
    }

    public static SpecialRule BreatheFire(int strengthRating)
    {
        return new SpecialRule(
            "Breathe Fire",
            $"Breathes fire for {strengthRating}D6 Wounds.",
            $"At the start of each turn roll 1D6 to determine how many Warriors are engulfed in flames. Each affected Warrior suffers {strengthRating}D6 Wounds with no armour modifier.",
            strengthRating,
            ["Combat", "Fire", "Area Effect"],
            "images/breathe_fire_icon.png"
        );
    }

    public static SpecialRule Chill(int rating)
    {
        return new SpecialRule(
            "Chill",
            $"Causes {rating}D6 Wounds that ignore Toughness and armour.",
            $"Instead of making a normal damage roll, this attack causes {rating}D6 Wounds with no modifiers for Toughness or armour. Any Warrior reduced to 0 Wounds by a Chill attack is killed outright and may only be restored by effects that raise the dead.",
            rating,
            ["Combat", "Cold", "Damage"],
            "images/chill_icon.png"
        );
    }

    public static SpecialRule Daemonic(int modifier)
    {
        return new SpecialRule(
            "Daemonic",
            $"Non-magical attacks suffer {modifier} to hit.",
            $"Attacks made with non-magical weapons suffer a {modifier} penalty to hit this Monster. Magical weapons are unaffected.",
            modifier,
            ["Magic", "Defence"],
            "images/daemonic_icon.png"
        );
    }

    public static SpecialRule Dodge(int rating)
    {
        return new SpecialRule(
            "Dodge",
            $"Dodges attacks on a roll of {rating}+.",
            $"Whenever this Monster is hit, roll 1D6. On a result of {rating}+ the attack is completely avoided.",
            rating,
            ["Defence", "Agility"],
            "images/dodge_icon.png"
        );
    }

    public static SpecialRule Ethereal(int modifier)
    {
        return new SpecialRule(
            "Ethereal",
            $"Cannot be pinned and non-magical attacks suffer {modifier} to hit.",
            $"This Monster can never be pinned and may move through other models and obstacles. Non-magical attacks suffer a {modifier} penalty to hit. Magical weapons attack normally.",
            modifier,
            ["Magic", "Movement", "Defence"],
            "images/ethereal_icon.png"
        );
    }

    public static SpecialRule FatalDamage()
    {
        return new SpecialRule(
            "Fatal Damage",
            "Damage is resolved after all healing.",
            "Fatal Damage is applied at the very end of the turn after all healing has been completed. A Warrior reduced to 0 Wounds by Fatal Damage is killed immediately.",
            null,
            ["Damage", "Special"],
            "images/fatal_damage_icon.png"
        );
    }

    public static SpecialRule FightInRanks()
    {
        return new SpecialRule(
            "Fight In Ranks",
            "Can attack from up to 2 squares away.",
            "This Monster may make hand-to-hand attacks from 2 squares away provided the intervening square is empty or occupied by a friendly model.",
            null,
            ["Combat", "Reach"],
            "images/fight_in_ranks_icon.png"
        );
    }

    public static SpecialRule Fly()
    {
        return new SpecialRule(
            "Fly",
            "Ignores obstacles and cannot be pinned.",
            "This Monster may move to any empty square within its Movement allowance, ignoring obstacles. It cannot be pinned and may choose a different target each turn.",
            null,
            ["Movement", "Flying"],
            "images/fly_icon.png"
        );
    }

    public static SpecialRule Frenzy(int rating)
    {
        return new SpecialRule(
            "Frenzy",
            $"Gains double attacks on a roll of {rating}+.",
            $"At the start of combat each turn, roll 1D6. On a result of {rating}+ this Monster enters a frenzy and gains double its normal number of Attacks for the remainder of the combat.",
            rating,
            ["Combat", "Psychological"],
            "images/frenzy_icon.png"
        );
    }

    public static SpecialRule GangUp()
    {
        return new SpecialRule(
            "Gang Up",
            "Combines attacks when surrounding a target.",
            "Monsters with this rule are placed around individual Warriors and attack as a group. For every additional Monster beyond the first, the attack gains +1 Strength and +1 to hit.",
            null,
            ["Combat", "Formation"],
            "images/gang_up_icon.png"
        );
    }

    public static SpecialRule GreaterDaemon(int terrorValue)
    {
        return new SpecialRule(
            "Greater Daemon",
            $"Terrifies Warriors with Terror Value {terrorValue}.",
            $"Non-magical attacks suffer -2 to hit and magical attacks suffer -1 to hit. Each Warrior must make a Greater Daemon Terror test against Terror Value {terrorValue}. Failed tests impose additional combat penalties and may completely incapacitate the Warrior.",
            terrorValue,
            ["Daemonic", "Terror", "Magic"],
            "images/greater_daemon_icon.png"
        );
    }

    public static SpecialRule Guards(string protectedMonster)
    {
        return new SpecialRule(
            "Guards",
            $"Protects {protectedMonster}.",
            $"These Monsters surround and protect {protectedMonster}. They do not advance toward the Warriors while their charge remains alive. If the protected Monster is slain they gain +1 Attack for the rest of the combat.",
            null,
            ["Combat", "Protection"],
            "images/guards_icon.png"
        );
    }

    public static SpecialRule Hate(string race)
    {
        return new SpecialRule(
            "Hate",
            $"Hates {race}.",
            $"When fighting {race}, this Monster gains +1 Attack but suffers -1 to hit due to its reckless fury.",
            null,
            ["Combat", "Psychological"],
            "images/hate_icon.png")
        {
            Parameters = new RuleParameters()
                .Add(RuleParameterKeys.Race, race)
        };
    }

    public static SpecialRule Hypnotise(int rating)
    {
        return new SpecialRule(
            "Hypnotise",
            $"Prevents escape from pinning on a roll of {rating}+.",
            $"On a successful roll of {rating}+, the target is hypnotised. Hypnotised Warriors may fight normally but cannot attempt to escape pinning.",
            rating,
            ["Psychological", "Control"],
            "images/hypnotise_icon.png"
        );
    }

    public static SpecialRule IgnoreBlows(int rating)
    {
        return new SpecialRule(
            "Ignore Blows",
            $"Ignores hits on a roll of {rating}+.",
            $"Whenever this Monster is hit, roll 1D6. On a result of {rating}+ the attack is ignored and causes no damage.",
            rating,
            ["Defence"],
            "images/ignore_blows_icon.png"
        );
    }

    public static SpecialRule IgnorePain(int rating)
    {
        return new SpecialRule(
            "Ignore Pain",
            $"Reduces damage taken by {rating}.",
            $"After Toughness and armour are applied, reduce any remaining damage by {rating}.",
            rating,
            ["Defence", "Damage Reduction"],
            "images/ignore_pain_icon.png"
        );
    }

    public static SpecialRule LargeMonster()
    {
        return new SpecialRule(
            "Large Monster",
            "A gigantic creature that dominates the battlefield.",
            "Large Monsters are placed specially on the board, may continue attacking new targets if they kill a Warrior before using all their Attacks, and require extra Power to target with offensive spells.",
            null,
            ["Large", "Combat", "Magic"],
            "images/large_monster_icon.png"
        );
    }

    public static SpecialRule Magic(int rating)
    {
        return new SpecialRule(
            "Magic",
            $"Can cast {rating} spell(s) per turn.",
            $"This Monster is a spellcaster and may cast {rating} spell(s) each turn from its available spell list. Magic-using Monsters are normally placed before other Monsters and all missile attacks against them suffer a -1 to hit penalty.",
            rating,
            ["Magic", "Spellcaster"],
            "images/magic_icon.png"
        )
        {
            Parameters = new RuleParameters()
                .Add("MagicRating", rating)
        };
    }

    public static SpecialRule MagicDispel(int rating)
    {
        return new SpecialRule(
            "Magic Dispel",
            $"Dispels spells on a roll of {rating}+.",
            $"Whenever a spell is cast, roll 1D6. On a result of {rating}+ the spell is completely negated and any Power spent is lost.",
            rating,
            ["Magic", "Defence"],
            "images/magic_dispel_icon.png"
        )
        {
            Parameters = new RuleParameters()
                .Add("DispelRating", rating)
        };
    }

    public static SpecialRule MagicDrain(int rating)
    {
        return new SpecialRule(
            "Magic Drain",
            $"Drains all Power on a roll of {rating}+.",
            $"During the Power Phase, roll 1D6. On a result of {rating}+ the Wizard loses all available Power for that turn.",
            rating,
            ["Magic", "Power"],
            "images/magic_drain_icon.png"
        )
        {
            Parameters = new RuleParameters()
                .Add("DrainRating", rating)
        };
    }

    public static SpecialRule MagicResistance(int rating)
    {
        return new SpecialRule(
            "Magic Resistance",
            $"Ignores spells on a roll of {rating}+.",
            $"Each time a spell affects this Monster, roll 1D6. On a result of {rating}+ the spell's effects are ignored for this Monster.",
            rating,
            ["Magic", "Defence"],
            "images/magic_resistance_icon.png"
        )
        {
            Parameters = new RuleParameters()
                .Add("ResistanceRating", rating)
        };
    }


    public static SpecialRule MagicItem()
    {
        return new SpecialRule(
            "Magic Item",
            "Carries one or more cursed magic items.",
            "Roll on the Magic Item table to determine which cursed item the Monster carries. All Monsters in the group carry the same item. Item effects cannot be dispelled.",
            null,
            ["Equipment", "Magic"],
            "images/magic_item_icon.png"
        );
    }

    public static SpecialRule MagicWeapon()
    {
        return new SpecialRule(
            "Magic Weapon",
            "Carries a cursed magical weapon.",
            "Roll on the Magic Weapon table to determine the weapon carried. All Monsters in the group use the same weapon.",
            null,
            ["Equipment", "Weapon", "Magic"],
            "images/magic_weapon_icon.png"
        );
    }

    public static SpecialRule NeverPinned()
    {
        return new SpecialRule(
            "Never Pinned",
            "May move freely in combat.",
            "This Monster is never pinned and may move around the battlefield freely, selecting new targets as appropriate.",
            null,
            ["Movement", "Combat"],
            "images/never_pinned_icon.png"
        );
    }

    public static SpecialRule Paralysis()
    {
        return new SpecialRule(
            "Paralysis",
            "Successful attacks may reduce Movement.",
            "Each time a Warrior is wounded by this Monster he loses 1 Movement. A Warrior reduced to 0 Movement is killed. The effect may wear off naturally or be cured by magical healing.",
            null,
            ["Disease", "Control"],
            "images/paralysis_icon.png"
        );
    }

    public static SpecialRule Parry(int rating)
    {
        return new SpecialRule(
            "Parry",
            $"Negates attacks on a roll of {rating}+.",
            $"Whenever this Monster is hit in hand-to-hand combat, roll 1D6. On a result of {rating}+ the attack is turned aside and causes no damage.",
            rating,
            ["Combat", "Defence"],
            "images/parry_icon.png"
        )
        {
            Parameters = new RuleParameters()
                .Add("ParryRating", rating)
        };
    }

    public static SpecialRule Petrify()
    {
        return new SpecialRule(
            "Petrify",
            "Can turn victims to stone.",
            "Warriors attacking this Monster suffer -2 to hit. A natural 1 on the attack roll triggers the Petrify effect, causing severe damage and permanent movement loss. This Monster also has Magic Resistance 4+.",
            null,
            ["Magic", "Control", "Petrification"],
            "images/petrify_icon.png"
        );
    }

    public static SpecialRule Plague()
    {
        return new SpecialRule(
            "Plague",
            "May permanently reduce Toughness.",
            "A Warrior reduced to 0 Wounds by this Monster permanently loses 1 Toughness when healed. A Warrior reduced to 0 Toughness is killed.",
            null,
            ["Disease"],
            "images/plague_icon.png"
        );
    }
    public static SpecialRule Poison()
    {
        return new SpecialRule(
            "Poison",
            "May permanently reduce Strength.",
            "Any Warrior reduced to 0 Wounds by a Poison attack permanently loses 1 Strength when healed. A Warrior reduced to 0 Strength is killed.",
            null,
            ["Poison", "Disease"],
            "images/poison_icon.png"
        );
    }
    public static SpecialRule ProtectionRing(int bonusToughness)
    {
        return new SpecialRule(
            "Protection Ring",
            $"+{bonusToughness} Toughness.",
            $"This magical ring grants the wearer +{bonusToughness} Toughness.",
            bonusToughness,
            ["Magic", "Defence", "Equipment"],
            "images/protection_ring_icon.png"
        )
        {
            Parameters = new RuleParameters()
                .Add("BonusToughness", bonusToughness)
        };
    }
    public static SpecialRule Regenerate(int rating)
    {
        return new SpecialRule(
            "Regenerate",
            $"Regains {rating}D6 Wounds each turn.",
            $"At the end of each turn this Monster regains {rating}D6 Wounds. It cannot regenerate if reduced to 0 Wounds or fewer and cannot exceed its starting Wounds total.",
            rating,
            ["Healing", "Regeneration"],
            "images/regenerate_icon.png"
        )
        {
            Parameters = new RuleParameters()
                .Add("RegenerationRating", rating)
        };
    }
    public static SpecialRule Sting(string damage)
    {
        return new SpecialRule(
            "Sting",
            $"Inflicts {damage} and Poison.",
            $"If all of the Monster's normal attacks hit in a turn it may make a Sting attack that causes {damage}. Sting attacks are also treated as Poison attacks.",
            null,
            ["Poison", "Combat"],
            "images/sting_icon.png"
        )
        {
            Parameters = new RuleParameters()
                .Add("Damage", damage)
        };
    }
    public static SpecialRule Tattoos(int rating)
    {
        return new SpecialRule(
            "Tattoos",
            $"Ignores hits on a roll of {rating}+.",
            $"Each time this Monster is hit, roll 1D6. On a result of {rating}+ the attack has no effect.",
            rating,
            ["Defence", "Magic"],
            "images/tattoos_icon.png"
        )
        {
            Parameters = new RuleParameters()
                .Add("TattooRating", rating)
        };
    }

    public static SpecialRule Terror(int rating)
    {
        return new SpecialRule(
            "Terror",
            $"Causes Terror with rating {rating}.",
            $"Warriors must make a Terror test against Terror Value {rating}. Failure causes -2 to hit. Wizards who fail increase spell Casting Numbers by +2.",
            rating,
            ["Psychological", "Morale"],
            "images/terror_icon.png"
        )
        {
            Parameters = new RuleParameters()
                .Add(RuleParameterKeys.TerrorRating, rating)
        };
    }
    public static SpecialRule Throw(int strength)
    {
        return new SpecialRule(
            "Throw",
            $"Makes a single thrown attack at Strength {strength}.",
            $"Immediately when placed, this Monster makes a special missile attack using a thrown weapon. The attack has Strength {strength}, after which the Monster fights normally.",
            strength,
            ["Missile", "Combat"],
            "images/throw_icon.png"
        )
        {
            Parameters = new RuleParameters()
                .Add("Strength", strength)
        };
    }
    public static SpecialRule TombRot(int diceSize)
    {
        return new SpecialRule(
            "Tomb Rot",
            $"Adjacent Warriors suffer 1D{diceSize} Fatal Damage.",
            $"Any Warrior ending the turn adjacent to this Monster suffers 1D{diceSize} Wounds with no modifiers for Toughness or armour. This is Fatal Damage.",
            diceSize,
            ["Disease", "Fatal Damage"],
            "images/tomb_rot_icon.png"
        )
        {
            Parameters = new RuleParameters()
                .Add("DiceSize", diceSize)
        };
    }

    public static SpecialRule Vomit()
    {
        return new SpecialRule(
            "Vomit",
            "May destroy armour or inflict corrosive damage.",
            "On a roll of 5 or 6, this Monster vomits on its target. The victim either loses a piece of armour or suffers 1D6+2 Wounds with no Toughness deduction.",
            null,
            ["Combat", "Acid"],
            "images/vomit_icon.png"
        );
    }
    public static SpecialRule Web(int diceSize)
    {
        return new SpecialRule(
            "Web",
            $"Webbed victims suffer 1D{diceSize} Wounds per bite.",
            $"A successful attack may web the target. Webbed Warriors cannot act and may be bitten automatically for 1D{diceSize} Wounds with no Toughness or armour modifiers until they escape.",
            diceSize,
            ["Control", "Poison"],
            "images/web_icon.png"
        )
        {
            Parameters = new RuleParameters()
                .Add("DiceSize", diceSize)
        };
    }
    public static SpecialRule WeepingBlade()
    {
        return new SpecialRule(
            "Weeping Blade",
            "A poisonous weapon.",
            "Weeping Blades are treated as Poison attacks and follow all Poison rules.",
            null,
            ["Weapon", "Poison"],
            "images/weeping_blade_icon.png"
        );
    }



    public static SpecialRule? FindByProfileText(string text)
    {
        text = text.Trim();
        if (text.Length == 0)
        {
            return null;
        }

        // Strip a leading footnote marker ("*Tattoos 5+") or quantity prefix ("2 x Magic Item")
        // before matching, as neither changes which rule is being referenced.
        text = Regex.Replace(text, @"^\*+\s*", string.Empty);
        text = Regex.Replace(text, @"^\d+\s*x\s+", string.Empty, RegexOptions.IgnoreCase).Trim();

        // A handful of rules carry a free-form value (a letter, a "+" threshold, or nothing at
        // all) rather than a plain number, so they need their own matching before the generic
        // name-plus-number matchers below.
        var magicAmbushMatch = Regex.Match(
            text,
            @"^Ambush,\s*Magic\s+(?<value>A|[2-6]\+)$",
            RegexOptions.IgnoreCase);
        if (magicAmbushMatch.Success)
        {
            return MagicAmbush(magicAmbushMatch.Groups["value"].Value);
        }

        var ambushMatch = Regex.Match(text, @"^Ambush(?:\s+(?<value>.+))?$", RegexOptions.IgnoreCase);
        if (ambushMatch.Success)
        {
            return Ambush(ambushMatch.Groups["value"].Value);
        }

        var pinningMatch = Regex.Match(text, @"^Pinning(?:\s+(?<value>.+))?$", RegexOptions.IgnoreCase);
        if (pinningMatch.Success)
        {
            return Pinning(pinningMatch.Groups["value"].Value);
        }

        var armedWithMatch = Regex.Match(
            text,
            @"^Armed with\s+(?<weapon>.+?)(?:\s*\(Str(?:ength)?\s*(?<str>\d+)\))?$",
            RegexOptions.IgnoreCase);
        if (!armedWithMatch.Success)
        {
            // "Throw" is only treated as a thrown weapon (e.g. "Throw Spears (Str 3)") when
            // followed by a weapon name; a bare number is handled by the Throw(int) rule below.
            armedWithMatch = Regex.Match(
                text,
                @"^Throw\s+(?<weapon>[A-Za-z].*?)(?:\s*\(Str(?:ength)?\s*(?<str>\d+)\))?$",
                RegexOptions.IgnoreCase);
        }

        if (armedWithMatch.Success)
        {
            var weapon = armedWithMatch.Groups["weapon"].Value.Trim();
            var strengthModifier = armedWithMatch.Groups["str"].Success
                ? int.Parse(armedWithMatch.Groups["str"].Value)
                : (int?)null;
            return ArmedWith(weapon, strengthModifier);
        }

        var protectionRingMatch = Regex.Match(text, @"^Protection Ring\s*\(\+?(\d+)T?\)$", RegexOptions.IgnoreCase);
        if (protectionRingMatch.Success && int.TryParse(protectionRingMatch.Groups[1].Value, out var bonusToughness))
        {
            return ProtectionRing(bonusToughness);
        }

        var tombRotMatch = Regex.Match(text, @"^Tomb Rot\s*\(\d+[Dd](\d+)\)$", RegexOptions.IgnoreCase);
        if (tombRotMatch.Success && int.TryParse(tombRotMatch.Groups[1].Value, out var diceSize))
        {
            return TombRot(diceSize);
        }

        // Longest/most specific names are matched first so e.g. "Magic Resistance 6+" isn't
        // mistakenly swallowed by the plain "Magic" rule.
        return
            MatchNumeric(text, "Magic Resistance", MagicResistance) ??
            MatchNumeric(text, "Magic Dispel", MagicDispel) ??
            MatchNumeric(text, "Magic Drain", MagicDrain) ??
            MatchExact(text, "Magic Armour", MagicArmour) ??
            MatchExact(text, "Magic Ambush", MagicAmbush) ??
            MatchExact(text, "Magic Item", MagicItem) ??
            MatchExact(text, "Magic Weapon", MagicWeapon) ??
            MatchNumeric(text, "Magic", Magic) ??
            MatchNumeric(text, "Assassinate", Assassinate) ??
            MatchNumeric(text, "Ignore Blows", IgnoreBlows) ??
            MatchNumeric(text, "Ignore Pain", IgnorePain) ??
            MatchExact(text, "Large Monster", LargeMonster) ??
            MatchExact(text, "Never Pinned", NeverPinned) ??
            MatchExact(text, "Fight In Ranks", FightInRanks) ??
            MatchExact(text, "Gang Up", GangUp) ??
            MatchNumeric(text, "Greater Daemon", GreaterDaemon) ??
            MatchFreeText(text, "Guards", Guards) ??
            MatchFreeText(text, "Hate", Hate) ??
            MatchNumeric(text, "Hypnotise", Hypnotise) ??
            MatchExact(text, "Fatal Damage", FatalDamage) ??
            MatchExact(text, "Fly", Fly) ??
            MatchNumeric(text, "Frenzy", Frenzy) ??
            MatchNumeric(text, "Dodge", Dodge) ??
            MatchNumeric(text, "Ethereal", Ethereal) ??
            MatchNumeric(text, "Daemonic", Daemonic) ??
            MatchNumeric(text, "Chill", Chill) ??
            MatchExact(text, "Break", Break) ??
            MatchNumeric(text, "Breathe Fire", BreatheFire) ??
            MatchNumeric(text, "Fear", Fear) ??
            MatchExact(text, "Paralysis", Paralysis) ??
            MatchNumeric(text, "Parry", Parry) ??
            MatchExact(text, "Petrify", Petrify) ??
            MatchExact(text, "Plague", Plague) ??
            MatchExact(text, "Poison", Poison) ??
            MatchNumeric(text, "Regenerate", Regenerate) ??
            MatchFreeText(text, "Sting", Sting) ??
            MatchNumeric(text, "Tattoos", Tattoos) ??
            MatchNumeric(text, "Terror", Terror) ??
            MatchNumeric(text, "Throw", Throw) ??
            MatchExact(text, "Vomit", Vomit) ??
            MatchNumeric(text, "Web", Web) ??
            MatchExact(text, "Weeping Blade", WeepingBlade);
    }

    // Matches rules with no value, e.g. "Fly". Tolerates a simple trailing plural ("Weeping Blades").
    private static SpecialRule? MatchExact(string text, string name, Func<SpecialRule> factory)
    {
        return string.Equals(text, name, StringComparison.OrdinalIgnoreCase) ||
               string.Equals(text, name + "s", StringComparison.OrdinalIgnoreCase)
            ? factory()
            : null;
    }

    // Matches rules whose value is a trailing number, e.g. "Terror 10" or "Magic Resistance 6+".
    // Tolerates a trailing parenthetical annotation, e.g. "Magic Resistance 5+ (Ring)".
    private static SpecialRule? MatchNumeric(string text, string name, Func<int, SpecialRule> factory)
    {
        var match = Regex.Match(
            text,
            $@"^{Regex.Escape(name)}\s+([+-]?\d+)\+?(?:\s*\(.+\))?$",
            RegexOptions.IgnoreCase);
        return match.Success && int.TryParse(match.Groups[1].Value, out var rating)
            ? factory(rating)
            : null;
    }

    // Matches rules whose value is free-form text, either parenthesised ("Guards (Beastman
    // Shaman)") or trailing ("Hate Elves").
    private static SpecialRule? MatchFreeText(string text, string name, Func<string, SpecialRule> factory)
    {
        var match = Regex.Match(text, $@"^{Regex.Escape(name)}\s*\((.+)\)$", RegexOptions.IgnoreCase);
        if (!match.Success)
        {
            match = Regex.Match(text, $@"^{Regex.Escape(name)}\s+(.+)$", RegexOptions.IgnoreCase);
        }

        return match.Success ? factory(match.Groups[1].Value.Trim()) : null;
    }

    public static SpecialRule? GetSpecialRuleByName(string name)
    {
        var methods = typeof(SpecialRulesLibrary)
            .GetMethods(BindingFlags.Public | BindingFlags.Static)
            .Where(method => method.ReturnType == typeof(SpecialRule) && method.GetParameters().Length == 0);

        foreach (var method in methods)
        {
            if (method.Invoke(null, null) is SpecialRule rule &&
                rule.Name.Equals(name, StringComparison.OrdinalIgnoreCase))
            {
                return rule;
            }
        }

        return null;
    }
}