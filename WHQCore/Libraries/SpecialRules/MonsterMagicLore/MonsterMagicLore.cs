namespace WHQCore.Libraries.SpecialRules.MonsterMagicLore;

public class MonsterMagicLore
{
    public string Name { get; init; } = string.Empty;

    public string Description { get; init; } = string.Empty;

    public List<MonsterMagicSpell> Spells { get; init; } = [];
}