using System.Reflection;
using WHQCore.Models;

namespace WHQCore.Libraries.SpecialRules;

public static class MonsterSpecialRulesLibrary
{
    public static SpecialRule MagicSource()
    {
        return new SpecialRule(
            "Magic Source",
            "Doubles the Wizard's Power roll.",
            "While this Monster remains on the board, the Wizard doubles his Power roll on anything except a natural 1. A natural 1 still generates 1 Power as normal.",
            null,
            ["Magic", "Daemon", "Tzeentch"],
            "images/magic_source_icon.png"
        );
    }

    public static SpecialRule Hellblade()
    {
        return new SpecialRule(
            "Hellblade",
            "Causes extra magical damage.",
            "A Hellblade causes an extra 1D3 Wounds on the target, with no modifiers for Toughness or armour.",
            null,
            ["Weapon", "Daemon"],
            "images/hellblade_icon.png"
        );
    }

    public static SpecialRule AxeOfKhorne()
    {
        return new SpecialRule(
            "Axe of Khorne",
            "Causes extra damage and devastating critical hits.",
            "Causes +2 Wounds. In addition, if the to hit roll of a blow made with an Axe of Khorne is a natural 6 the blow causes double damage.",
            null,
            ["Weapon", "Khorne"],
            "images/axe_of_khorne_icon.png"
        );
    }

    public static SpecialRule DaemonWhip()
    {
        return new SpecialRule(
            "Daemon Whip",
            "Drags Warriors into combat.",
            "At the start of each turn draw a Warrior counter to determine who the Bloodthirster ensnares with the Daemon Whip. That model is immediately moved to a square adjacent to the Bloodthirster, moving other models out of the way as necessary. If the Bloodthirster manages to kill a Warrior and still has some Attacks left he may switch to another target to use them.",
            null,
            ["Weapon", "Khorne"],
            "images/daemon_whip_icon.png"
        );
    }

    public static SpecialRule DrainPower()
    {
        return new SpecialRule(
            "Drain Power",
            "Consumes the Wizard's Power.",
            "As a powerful servant of Khorne, a Bloodthirster detests magic and has the ability to drain it from nearby spellcasters. At the start of each Monsters' Phase roll 3D6. The Wizard immediately loses that many points of Power. Each point over the amount required to drain all the Wizard's Power inflicts 1 Wound, with no modifiers for Toughness and armour. The Wizard may give up any or all of his Power Tokens to fulfil the deficit if he wishes.",
            null,
            ["Magic", "Khorne"],
            "images/drain_power_icon.png"
        );
    }

    public static SpecialRule AuraOfSlaanesh()
    {
        return new SpecialRule(
            "Aura of Slaanesh",
            "Prevents escape and hinders attacks.",
            "A Fiend of Slaanesh has an Aura of Slaanesh that it can use to beguile and hypnotise its foes, holding them immobile while it attacks them. Once in combat with a Fiend of Slaanesh a Warrior cannot try to escape from pinning (and that includes the Elf!) and is at -1 to all his to hit rolls",
            null,
            ["Slaanesh", "Psychological"],
            "images/aura_of_slaanesh_icon.png"
        );
    }

    public static SpecialRule SlimeTrail()
    {
        return new SpecialRule(
            "Slime Trail",
            "Poisonous slime damages nearby Warriors.",
            "Beasts of Nurgle secrete a Slime Trail around them as they move. Any Warrior who finishes his turn in a square adjacent to a Beast of Nurgle suffers 1 Wound, with no modifiers for Toughness or armour, as the poisonous gunk attacks his flesh.",
            null,
            ["Nurgle", "Poison"],
            "images/slime_trail_icon.png"
        );
    }

    public static SpecialRule StreamOfCorruption()
    {
        return new SpecialRule(
            "Stream of Corruption",
            "Projects a deadly wave of corruption.",
            "Great Unclean Ones have a special type of attack where they vomit a foul smelling mass of pus over their foes. This is called a Stream of Corruption. A Great Unclean One may use this attack once per turn, at the start of the Monsters' Phase. Any Warrior on the same board section as the Great Unclean One may be attacked with the Stream of Corruption. Draw a Warrior counter to determine which Warrior is targeted. Draw a line from the centre of the Great Unclean One's Square to the target square: every square that this line passes through is affected by the Stream of Corruption (see the diagram). Roll 2D6 for each Warrior standing in a targeted square. If the score is equal to or less than his Initiative he manages to dodge the Stream and suffers no ill effects. If the score is greater than the Warrior's Initiative he suffers 3D6 Wounds, with no modifiers for Toughness or armour. If a Warrior is reduced to 0 Wounds by the Stream of Corruption his Toughness is permanently reduced by -1. If a Warrior is reduced to 0 Toughness he is killed and is removed from play.",
            null,
            ["Nurgle", "Attack"],
            "images/stream_of_corruption_icon.png"
        );
    }

    public static SpecialRule FlamerOfTzeentchAttack()
    {
        return new SpecialRule(
            "Flamer of Tzeentch Attack",
            "Engulfs an entire board section in magical fire.",
            "Flamers never make a normal hand-to-hand attack. Instead, they set light to any board section that the Warriors are standing on, immolating the area with the pink fire of Tzeentch. Roll 1D6 per Flamer for each model on that board section to determine how many Wounds it suffers (normal modifiers for Toughness and armour apply). If there are 5 Flamers attacking, for instance, roll 5D6 for each model on that board section. Each Flamer can make this attack once per turn (unless of course it Ambushes successfully) and they themselves are immune to the fire's effects.",
            null,
            ["Tzeentch", "Fire", "Magic"],
            "images/flamer_of_tzeentch_icon.png"
        );
    }

    public static SpecialRule DieBlueHorrors()
    {
        return new SpecialRule(
            "Die → Blue Horrors",
            "Pink Horrors split into Blue horrors when slain.",
            "Every time a Pink Horror is killed, two Blue Horrors spring up in its place. The Blue Horrors are placed next to the Warrior that killed the Pink Horror that spawned them. If this is not possible they can be placed in the nearest empty squares. As soon as each pair of Blue Horrors appear, make a Fear roll for each Warrior to see if he is afraid of them.",
            null,
            ["Tzeentch", "Summoning"],
            "images/blue_horrors_icon.png"
        );
    }

    public static SpecialRule PowerOfTzeentch()
    {
        return new SpecialRule(
            "Power of Tzeentch",
            "Superior magical defence and spell deflection.",
            "A Lord of Change has the ability to Dispel Magic in the surrounding area, just like some other Monsters, but to a much greater degree. This ability works exactly like the normal Magic Dispel in that the Lord of Change can actively interfere with and nullify any spell cast on the board, not just those cast directly against it. When dispelling magic cast against the Lord of Change's minions the spell is dispelled on a 1D6 roll of 4 or 5, and deflected back against the caster on a roll of 6. Furthermore, when dispelling beneficial magic cast by the Warriors against themselves the spell is dispelled on a 1D6 roll of 4 or 5, and affects the Lord of Change on a roll of 6. A Lord of Change also has Magic Resistance just like some other Monsters, but to a much greater degree. The Lord of Change has a Magic Resistance Rating of 4+. In addition, if the Resistance roll scores a 5 or 6 the spell is deflected rather than simply resisted and affects the Warrior who cast it instead. Note that Magic Resistance only protects of the Lord of Change from spells, not from blows by magical weapons and the like.",
            null,
            ["Tzeentch", "Magic", "Defence"],
            "images/power_of_tzeentch_icon.png"
        );
    }

    public static SpecialRule ChaosDwarfBlunderbusses()
    {
        return new SpecialRule(
            "Chaos Dwarf Blunderbusses",
            "Area-effect missile attack.",
            "Some Chaos Dwarfs, as indicated on the Monster Tables, use huge blunderbusses to fire a hail of deadly metal shards at the Warriors. Chaos Dwarfs armed with blunderbusses are placed like missile troops. Note that unlike normal Chaos Dwarfs, Chaos Dwarfs armed with blunderbusses do not get the 1D6 damage bonus in hand-to-hand combat on a natural 6 to hit and only have 1 point of armour. A blunderbuss attack is different from a normal missile attack: it fires a spread of lead shot at multiple targets in a single direction, making a single to hit roll to determine if none or all of the targets in the area are hit. Each blast causes 1D6 Wounds, modified for Toughness and armour, on each of the Warriors in the area of effect. For example, three Chaos Dwarfs with blunderbusses open fire on the Warriors. Their to hit dice score a 3, a 5 and a 6. With a 5+ to hit this gives them 2 shots on target. Each Warrior in the area of effect therefore suffers 2D6 Wounds. Note that the Chaos Dwarfs' allies are not affected by the shot as they always seem able to dodge out of the way. Perhaps they have some arcane and magical warning signals...",
            null,
            ["Missile", "Chaos Dwarfs"],
            "images/chaos_dwarf_blunderbuss_icon.png"
        );
    }

    public static SpecialRule Deathleap()
    {
        return new SpecialRule(
            "Deathleap",
            "Special attack used by Giant Rats.",
            "Giant Rats make a special attack, called a Deathleap. Roll the Rat's attack as normal, but roll 2D6+2 for damage. Once a Giant Rat has attacked your Warrior, roll 1D6. On a result of 3, 4, 5 or 6 the Giant Rat's suicidal, frenzied attack has opened it up to your Warrior's attack and he automatically kills it - place it on his Adventure Record Sheet.",
            null,
            ["Skaven"],
            "images/deathleap_icon.png"
        );
    }

    public static SpecialRule SorcerousExhalation()
    {
        return new SpecialRule(
            "Sorcerous Exhalation",
            "A Lammasu breathes out whirling tendrils of magic.",
            "A Lammasu breathes out whirling tendrils of magic that provide protection against magical attacks. All attacks made with a magical weapon against a Lammasu have a -2 modifier on the to hit roll.",
            null,
            ["Magic", "Defence"],
            "images/sorcerous_exhalation_icon.png"
        );
    }
    public static SpecialRule BeastHandler()
    {
        return new SpecialRule(
            "Beast Handler",
            "Dark Elf Beastmasters control packs of beasts in combat.",
            "Dark Elf Beastmasters control a pack of beasts in combat, directing them towards the Warriors using whips. Roll 1D6 to determine the composition of each Beastmaster's pack. On a score of 1-3 he has 1D6 Chaos Hounds. On a score of 4-6 he has 1D6 Warhounds. When placing the Beastmaster on the table, his beasts are always placed first.",
            null,
            ["Dark Elves"],
            "images/beast_handler_icon.png"
        );
    }
    public static SpecialRule WildSquigAttack()
    {
        return new SpecialRule(
            "Wild Squig Attack",
            "Wild Squigs behave unpredictably.",
            "At the start of the phase during which they appear, and each Monsters' Phase thereafter, roll 1D6 for each Wild Squig. On a score of 1 the Squig falls asleep and does nothing this turn. On a score of 2, 3 or 4 it immediately attacks one of the Warriors. Draw a Warrior counter to see which Warrior is attacked. On a score of 5 or 6 the Squig bounds off and immediately attacks the nearest Monster. If there is more than one potential target use a dice to determine which Monster is attacked.",
            null,
            ["Orcs & Goblins"],
            "images/wild_squig_attack_icon.png"
        );
    }

    public static SpecialRule ManticoreSting()
    {
        return new SpecialRule(
            "Manticore Sting",
            "Special poisonous sting attack.",
            "During the Monsters' Phase, in addition to making its normal attacks and after it has moved, a Manticore may make a special poisonous Sting attack. Each Warrior adjacent to the Manticore is automatically hit and suffers 3D6 Wounds, modified for armour and Toughness. As this attack is poisonous, all the rules for the Poison Special Ability also apply.",
            null,
            ["Poison"],
            "images/manticore_sting_icon.png"
        );
    }

    public static SpecialRule DragAndRend()
    {
        return new SpecialRule(
            "Drag and Rend",
            "The Wyvern drags victims into range before attacking.",
            "At the start of each turn draw a Warrior counter to determine which Warrior the Wyvern attacks. The Wyvern stretches out its long neck and attempts to ensnare and drag him nearer. The Wyvern makes a normal to hit roll. If it succeeds it doesn't cause any damage, but instead has clutched the Warrior and dragged him. That model is immediately moved to the nearest square adjacent to the Wyvern, moving other models out of the way as necessary. All of the Wyvern's normal attacks are then carried out against the captured Warrior as normal. If 2 or more of these remaining attacks hit home, the Warrior has been stung. Note that the targeted Warrior may only attempt to dodge the initial grab and not any subsequent attacks.",
            null,
            ["Monster Attack"],
            "images/drag_and_rend_icon.png"
        );
    }

    //TODO: Web Attacks, and everything from page 106 onwards

    public static SpecialRule? FindByProfileText(string text)
    {
        var trimmed = text.Trim();
        var rule = GetSpecialRuleByName(trimmed);
        if (rule != null)
        {
            return rule;
        }

        // Some Monster-specific weapons are listed on profiles as "Armed with <weapon>", e.g.
        // "Armed with Axe of Khorne"; fall back to matching the weapon name on its own.
        const string armedWithPrefix = "Armed with ";
        if (trimmed.StartsWith(armedWithPrefix, StringComparison.OrdinalIgnoreCase))
        {
            rule = GetSpecialRuleByName(trimmed[armedWithPrefix.Length..].Trim());
        }

        return rule;
    }

    public static SpecialRule? GetSpecialRuleByName(string name)
    {
        var methods = typeof(MonsterSpecialRulesLibrary)
            .GetMethods(BindingFlags.Public | BindingFlags.Static);

        foreach (var method in methods)
        {
            if (method.ReturnType != typeof(SpecialRule))
            {
                continue;
            }

            if (method.GetParameters().Length > 0)
            {
                continue;
            }

            if (method.Invoke(null, null) is SpecialRule rule &&
                rule.Name.Equals(name, StringComparison.OrdinalIgnoreCase))
            {
                return rule;
            }
        }

        return null;
    }
}