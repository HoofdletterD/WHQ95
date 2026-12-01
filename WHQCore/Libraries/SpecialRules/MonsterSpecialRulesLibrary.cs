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

    public static SpecialRule? FindByProfileText(string text)
    {
        return GetSpecialRuleByName(text.Trim());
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