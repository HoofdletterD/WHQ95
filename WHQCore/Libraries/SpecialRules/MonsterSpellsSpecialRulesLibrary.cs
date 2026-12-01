using System.Text.RegularExpressions;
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
            ["Necromantic Magic"] = NecromanticMagic,
            ["Orc Magic"] = OrcMagic,
            ["Skaven Magic"] = SkavenMagic
        };

    public static SpecialRule? GetSpecialRuleByName(string name)
    {
        return Rules.TryGetValue(name, out var rule)
            ? rule()
            : null;
    }

    public static SpecialRule? FindByProfileText(string text)
    {
        var trimmed = text.Trim();

        // Profile text includes the caster's Magic Rating, e.g. "Chaos Dwarf Magic 1".
        var withoutRating = Regex.Replace(trimmed, @"\s+[A-Za-z0-9]+\+?$", string.Empty).Trim();

        return GetSpecialRuleByName(withoutRating) ?? GetSpecialRuleByName(trimmed);
    }

    public static SpecialRule BeastmanMagic()
    {
        return new SpecialRule(
            "Beastman Magic",
            "Uses the Beastman Magic spell table.",
            "A Beastman Shaman casts spells from the Beastman Magic table. The number mentioned in his special rules reflect how many spells he may cast each monster phase.",
            null,
            ["Magic"],
            "images/beastman_magic_icon.png"
        )
        {
            Parameters = new RuleParameters()
                .Add(RuleParameterKeys.MagicLore, "Beastman Magic")
        };
    }

    public static SpecialRule ChaosMagic()
    {
        return new SpecialRule(
            "Chaos Magic",
            "Uses the Chaos Magic spell table.",
            "A Chaos Sorcerer casts spells from the Chaos Magic table. The number mentioned in his special rules reflect how many spells he may cast each monster phase.",
            null,
            ["Magic"],
            "images/chaos_magic_icon.png"
        )
        {
            Parameters = new RuleParameters()
                .Add(RuleParameterKeys.MagicLore, "Chaos Magic")
        };
    }

    public static SpecialRule ChaosDwarfMagic()
    {
        return new SpecialRule(
            "Chaos Dwarf Magic",
            "Uses the Chaos Dwarf Magic spell table.",
            "A Chaos Dwarf Sorcerer casts spells from the Chaos Dwarf Magic table. The number mentioned in his special rules reflect how many spells he may cast each monster phase.",
            null,
            ["Magic"],
            "images/chaos_dwarf_magic_icon.png"
        )
        {
            Parameters = new RuleParameters()
                .Add(RuleParameterKeys.MagicLore, "Chaos Dwarf Magic")
        };
    }

    public static SpecialRule DarkElfMagic()
    {
        return new SpecialRule(
            "Dark Elf Magic",
            "Uses the Dark Elf Magic spell table.",
            "A Dark Elf Sorcerer casts spells from the Dark Elf Magic table. The number mentioned in his special rules reflect how many spells he may cast each monster phase.",
            null,
            ["Magic"],
            "images/dark_elf_magic_icon.png"
        )
        {
            Parameters = new RuleParameters()
                .Add(RuleParameterKeys.MagicLore, "Dark Elf Magic")
        };
    }

    public static SpecialRule GoblinMagic()
    {
        return new SpecialRule(
            "Goblin Magic",
            "Uses the Goblin Magic spell table.",
            "A Goblin Shaman casts spells from the Goblin Magic table. The number mentioned in his special rules reflect how many spells he may cast each monster phase.",
            null,
            ["Magic"],
            "images/goblin_magic_icon.png"
        )
        {
            Parameters = new RuleParameters()
                .Add(RuleParameterKeys.MagicLore, "Goblin Magic")
        };
    }

    public static SpecialRule NecromanticMagic()
    {
        return new SpecialRule(
            "Necromantic Magic",
            "Uses the Necromantic Magic spell table.",
            "A Necromancer casts spells from the Necromantic Magic table. The number mentioned in his special rules reflect how many spells he may cast each monster phase.",
            null,
            ["Magic", "Undead"],
            "images/necromantic_magic_icon.png"
        )
        {
            Parameters = new RuleParameters()
                .Add(RuleParameterKeys.MagicLore, "Necromantic Magic")
        };
    }

    public static SpecialRule OrcMagic()
    {
        return new SpecialRule(
            "Orc Magic",
            "Uses the Orc Magic spell table.",
            "An Orc Shaman casts spells from the Orc Magic table. The number mentioned in his special rules reflect how many spells he may cast each monster phase.",
            null,
            ["Magic"],
            "images/orc_magic_icon.png"
        )
        {
            Parameters = new RuleParameters()
                .Add(RuleParameterKeys.MagicLore, "Orc Magic")
        };
    }

    public static SpecialRule SkavenMagic()
    {
        return new SpecialRule(
            "Skaven Magic",
            "Uses the Skaven Magic spell table.",
            "A Skaven spellcaster casts spells from the Skaven Magic table. The number mentioned in his special rules reflect how many spells he may cast each monster phase.",
            null,
            ["Magic"],
            "images/skaven_magic_icon.png"
        )
        {
            Parameters = new RuleParameters()
                .Add(RuleParameterKeys.MagicLore, "Skaven Magic")
        };
    }
}