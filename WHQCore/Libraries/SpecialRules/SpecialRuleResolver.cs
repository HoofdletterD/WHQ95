using WHQCore.Models;

namespace WHQCore.Libraries.SpecialRules;

public static class SpecialRuleResolver
{
    public static SpecialRule? FindByProfileText(string text)
    {
        // Monster- and spell-specific rules are checked first since they require closer-to-exact
        // matches (e.g. "Axe of Khorne"); the generic library below matches broader patterns
        // (e.g. "Armed With X") and would otherwise shadow the more descriptive, specific rule.
        return MonsterSpellSpecialRulesLibrary.FindByProfileText(text)
               ?? MonsterSpecialRulesLibrary.FindByProfileText(text)
               ?? SpecialRulesLibrary.FindByProfileText(text);
    }

    public static SpecialRule? GetSpecialRuleByName(string name)
    {
        return MonsterSpellSpecialRulesLibrary.GetSpecialRuleByName(name)
               ?? MonsterSpecialRulesLibrary.GetSpecialRuleByName(name)
               ?? SpecialRulesLibrary.GetSpecialRuleByName(name);
    }
}