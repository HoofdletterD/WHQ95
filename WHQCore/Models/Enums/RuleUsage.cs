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
    Permanent
}