namespace WHQCore.MonsterTables;

public static class BattleLevelMonsterTableResolver
{
    public static MonsterTableEntry? Resolve(
        int battleLevel,
        int d66Roll)
    {
        return GetEntriesForLevel(battleLevel)
            .FirstOrDefault(e => e.D66Roll == d66Roll);
    }

    public static List<MonsterTableEntry> ResolveAll(
        int battleLevel,
        int d66Roll)
    {
        return GetEntriesForLevel(battleLevel)
            .Where(e => e.D66Roll == d66Roll)
            .ToList();
    }

    public static IReadOnlyList<MonsterTableEntry> GetAllEntries()
    {
        return Enumerable.Range(1, 10)
            .SelectMany(GetEntriesForLevel)
            .ToList();
    }

    private static IReadOnlyList<MonsterTableEntry> GetEntriesForLevel(int battleLevel)
    {
        return battleLevel switch
        {
            1 => MonsterTableLevel1.Entries,
            2 => MonsterTableLevel2.Entries,
            3 => MonsterTableLevel3.Entries,
            4 => MonsterTableLevel4.Entries,
            5 => MonsterTableLevel5.Entries,
            6 => MonsterTableLevel6.Entries,
            7 => MonsterTableLevel7.Entries,
            8 => MonsterTableLevel8.Entries,
            9 => MonsterTableLevel9.Entries,
            10 => MonsterTableLevel10.Entries,

            _ => []
        };
    }
}