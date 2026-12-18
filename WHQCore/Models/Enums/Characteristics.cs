using System.ComponentModel;

namespace WHQCore.Models.Enums;

public enum Characteristics
{
    [Description("Movement")]
    M,

    [Description("Wounds")]
    W,

    [Description("Attacks")]
    A,

    [Description("Leadership")]
    Ld,

    [Description("Luck")]
    L,

    [Description("Initiative")]
    I,

    [Description("Strength")]
    S,

    [Description("Ballistic Skill")]
    BS,

    [Description("Weapon Skill")]
    WS,

    [Description("Toughness")]
    T,

    [Description("Willpower")]
    WP
}
