using WHQCore.Models;

namespace WHQCore.Libraries.SpecialRules;

public static class SpecialRuleResolver
{
    public static SpecialRule? FindByProfileText(string text)
    {
        return SpecialRulesLibrary.FindByProfileText(text)
               ?? MonsterSpellSpecialRulesLibrary.FindByProfileText(text)
               ?? MonsterSpecialRulesLibrary.FindByProfileText(text);
    }

    public static SpecialRule? GetSpecialRuleByName(string name)
    {
        return SpecialRulesLibrary.GetSpecialRuleByName(name)
               ?? MonsterSpellSpecialRulesLibrary.GetSpecialRuleByName(name)
               ?? MonsterSpecialRulesLibrary.GetSpecialRuleByName(name);
    }
}