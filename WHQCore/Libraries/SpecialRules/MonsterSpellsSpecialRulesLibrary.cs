using WHQCore.Models;

namespace WHQCore.Libraries.SpecialRules;

public static class MonsterSpellSpecialRulesLibrary
{
    private static readonly Dictionary<string, Func<SpecialRule>> Rules =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ["Beastman Magic"] = BeastmanMagic,
            ["Chaos Magic"] = ChaosMagic,
            ["Chaos Dwarf Magic"] = ChaosDwarfMagic,
            ["Dark Elf Magic"] = DarkElfMagic,
            ["Goblin Magic"] = GoblinMagic,
            ["Necromancy"] = Necromancy,
            ["Orc Magic"] = OrcMagic,
            ["Skaven Magic"] = SkavenMagic,
            ["Vampire Magic"] = VampireMagic
        };

    public static SpecialRule? GetSpecialRuleByName(string name)
    {
        return Rules.TryGetValue(name, out var rule)
            ? rule()
            : null;
    }

    public static SpecialRule? FindByProfileText(string text)
    {
        return GetSpecialRuleByName(text.Trim());
    }

    public static SpecialRule BeastmanMagic()
    {
        return new SpecialRule(
            "Beastman Magic",
            "Uses the Beastman Magic spell table.",
            "A Beastman spellcaster rolls on the Beastman Magic table when casting spells.",
            null,
            ["Magic", "Beastmen"],
            "images/beastman_magic_icon.png"
        );
    }

    public static SpecialRule ChaosMagic()
    {
        return new SpecialRule(
            "Chaos Magic",
            "Uses the Chaos Magic spell table.",
            "A Chaos spellcaster rolls on the Chaos Magic table when casting spells.",
            null,
            ["Magic", "Chaos"],
            "images/chaos_magic_icon.png"
        );
    }

    public static SpecialRule ChaosDwarfMagic()
    {
        return new SpecialRule(
            "Chaos Dwarf Magic",
            "Uses the Chaos Dwarf Magic spell table.",
            "A Chaos Dwarf spellcaster rolls on the Chaos Dwarf Magic table when casting spells.",
            null,
            ["Magic", "Chaos Dwarfs"],
            "images/chaos_dwarf_magic_icon.png"
        );
    }

    public static SpecialRule DarkElfMagic()
    {
        return new SpecialRule(
            "Dark Elf Magic",
            "Uses the Dark Elf Magic spell table.",
            "A Dark Elf spellcaster rolls on the Dark Elf Magic table when casting spells.",
            null,
            ["Magic", "Dark Elves"],
            "images/dark_elf_magic_icon.png"
        );
    }

    public static SpecialRule GoblinMagic()
    {
        return new SpecialRule(
            "Goblin Magic",
            "Uses the Goblin Magic spell table.",
            "A Goblin spellcaster rolls on the Goblin Magic table when casting spells.",
            null,
            ["Magic", "Goblin"],
            "images/goblin_magic_icon.png"
        );
    }

    public static SpecialRule Necromancy()
    {
        return new SpecialRule(
            "Necromancy",
            "Uses the Necromancy spell table.",
            "The spellcaster rolls on the Necromancy table when casting spells.",
            null,
            ["Magic", "Undead"],
            "images/necromancy_icon.png"
        );
    }

    public static SpecialRule OrcMagic()
    {
        return new SpecialRule(
            "Orc Magic",
            "Uses the Orc Magic spell table.",
            "An Orc spellcaster rolls on the Orc Magic table when casting spells.",
            null,
            ["Magic", "Orc"],
            "images/orc_magic_icon.png"
        );
    }

    public static SpecialRule SkavenMagic()
    {
        return new SpecialRule(
            "Skaven Magic",
            "Uses the Skaven Magic spell table.",
            "A Skaven spellcaster rolls on the Skaven Magic table when casting spells.",
            null,
            ["Magic", "Skaven"],
            "images/skaven_magic_icon.png"
        );
    }

    public static SpecialRule VampireMagic()
    {
        return new SpecialRule(
            "Vampire Magic",
            "Uses the Vampire Magic spell table.",
            "A Vampire rolls on the Vampire Magic table when casting spells.",
            null,
            ["Magic", "Undead", "Vampire"],
            "images/vampire_magic_icon.png"
        );
    }
}