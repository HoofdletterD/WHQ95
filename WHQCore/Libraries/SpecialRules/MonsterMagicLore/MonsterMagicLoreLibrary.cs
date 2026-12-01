namespace WHQCore.Libraries.SpecialRules.MonsterMagicLore;

public static class MonsterMagicLoreLibrary
{
    public static MonsterMagicLore? GetByName(string name)
    {
        return name.ToLowerInvariant() switch
        {
            "beastman magic" => BeastmanMagicLore.Create(),
            "chaos magic" => ChaosMagicLore.Create(),
            "chaos dwarf magic" => ChaosDwarfMagicLore.Create(),
            "dark elf magic" => DarkElfMagicLore.Create(),
            "goblin magic" => GoblinMagicLore.Create(),
            "necromantic magic" => NecromancyLore.Create(),
            "orc magic" => OrcMagicLore.Create(),
            "skaven magic" => SkavenMagicLore.Create(),
            _ => null
        };
    }
}