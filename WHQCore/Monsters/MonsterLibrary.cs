using WHQCore.Helpers;
using WHQCore.Logic;
using WHQCore.MonsterTables;

namespace WHQCore.Monsters;

public sealed class MonsterLibraryEntry
{
    public required MonsterProfile Profile { get; init; }

    public int? LowestBattleLevel { get; init; }

    /// <summary>
    /// The largest number of this monster that can ever appear together in a single
    /// encounter roll, i.e. how many miniatures are needed to cover every table entry.
    /// Null when no table entry gives this monster a fixed/rollable quantity.
    /// </summary>
    public int? MaxQuantity { get; init; }
}

/// <summary>
/// Combines every known monster profile with the lowest Battle Level
/// (across MonsterTableLevel1-10) on which it can be encountered.
/// </summary>
public static class MonsterLibrary
{
    public static IReadOnlyList<MonsterLibraryEntry> GetAll()
    {
        var allEntries = BattleLevelMonsterTableResolver.GetAllEntries();

        var lowestBattleLevelByProfileId =
            allEntries
                .Where(e => !string.IsNullOrWhiteSpace(e.MonsterProfileId))
                .GroupBy(e => e.MonsterProfileId)
                .ToDictionary(g => g.Key, g => g.Min(e => e.BattleLevel));

        var maxQuantityByProfileId =
            allEntries
                .Where(e => !string.IsNullOrWhiteSpace(e.MonsterProfileId))
                // A single D66 roll can place the same monster in more than one group
                // (e.g. two separate "1D3 Cave Squigs" rolls on the same table entry),
                // so sum the maximum of every group that is rolled together before
                // comparing across the different rolls/battle levels.
                .GroupBy(e => (e.BattleLevel, e.D66Roll, e.MonsterProfileId))
                .Select(rollGroup => new
                {
                    rollGroup.Key.MonsterProfileId,
                    MaxForRoll = GetMaxQuantityForRoll(rollGroup)
                })
                .Where(x => x.MaxForRoll is not null)
                .GroupBy(x => x.MonsterProfileId)
                .ToDictionary(g => g.Key, g => g.Max(x => x.MaxForRoll!.Value));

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
                            : null,
                    MaxQuantity =
                        maxQuantityByProfileId.TryGetValue(profile.Id, out var quantity)
                            ? quantity
                            : null
                })
        ];
    }

    private static int? GetMaxQuantityForRoll(IEnumerable<MonsterTableEntry> entriesForSameRoll)
    {
        var maxValues =
            entriesForSameRoll
                .Select(e => DiceRoller.GetMaxValue(e.Quantity))
                .ToList();

        return maxValues.All(v => v is null)
            ? null
            : maxValues.Sum(v => v ?? 0);
    }
}
