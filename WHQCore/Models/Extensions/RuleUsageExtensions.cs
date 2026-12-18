using WHQCore.Models.Enums;

namespace WHQCore.Models.Extensions;

public static class RuleUsageExtensions
{
    public static string ToDisplayName(this RuleUsage usage)
    {
        return usage switch
        {
            RuleUsage.None => "None",
            RuleUsage.PassiveEffect => "Passive Effect",
            RuleUsage.RequiresAction => "Requires Action",
            RuleUsage.OneUseOnly => "One Use Only",
            RuleUsage.OncePerTurn => "Once Per Turn",
            RuleUsage.OncePerDungeon => "Once Per Dungeon",
            RuleUsage.UnlimitedUses => "Unlimited Uses",
            RuleUsage.DiscardAfterUse => "Discard After Use",
            RuleUsage.Permanent => "Permanent",
            RuleUsage.DiscardAfterD6Uses => "Discard after D6 Uses",
            RuleUsage.Rechargeable => "Rechargeable",
            RuleUsage.DiscardAfterBreakage => "Discard after Breakage",
            RuleUsage.DiscardAfter2D6Uses => "Discard after 2D6 uses",
            RuleUsage.D6Uses => "D6 Uses",
            _ => usage.ToString()
        };
    }
}