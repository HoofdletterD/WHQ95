namespace WHQCore.Models.Enums;

public enum RuleUsage
{
    None,

    PassiveEffect,
    RequiresAction,
    OneUseOnly,
    OncePerTurn,
    OncePerDungeon,
    UnlimitedUses,
    DiscardAfterUse,
    Permanent,
    DiscardAfterD6Uses,
    DiscardAfter2D6Uses,
    Rechargeable,
    DiscardAfterBreakage,
    D6Uses,
}