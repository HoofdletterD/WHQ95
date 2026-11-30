using WHQCore.Helpers;
using WHQCore.MonsterTables;

namespace WHQCore.Monsters;

public sealed class MonsterLibraryEntry
{
    public required MonsterProfile Profile { get; init; }

    public int? LowestBattleLevel { get; init; }
}

/// <summary>
/// Combines every known monster profile with the lowest Battle Level
/// (across MonsterTableLevel1-10) on which it can be encountered.
/// </summary>
public static class MonsterLibrary
{
    public static IReadOnlyList<MonsterLibraryEntry> GetAll()
    {
        var lowestBattleLevelByProfileId =
            BattleLevelMonsterTableResolver.GetAllEntries()
                .Where(e => !string.IsNullOrWhiteSpace(e.MonsterProfileId))
                .GroupBy(e => e.MonsterProfileId)
                .ToDictionary(g => g.Key, g => g.Min(e => e.BattleLevel));

        return
        [
            .. MonsterProfileHelper.GetAll()
                // Some monster profiles are accidentally declared more than once across
                // the profile files; only expose each unique monster id once.
                .DistinctBy(profile => profile.Id)
                .Select(profile => new MonsterLibraryEntry
                {
                    Profile = profile,
                    LowestBattleLevel =
                        lowestBattleLevelByProfileId.TryGetValue(profile.Id, out var level)
                            ? level
                            : null
                })
        ];
    }
}
