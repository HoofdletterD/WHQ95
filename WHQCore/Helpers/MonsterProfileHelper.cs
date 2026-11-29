using WHQCore.Monsters;
using WHQCore.Monsters.MonsterProfiles;

namespace WHQCore.Helpers;

public static class MonsterProfileHelper
{
    private static readonly List<MonsterProfile> AllProfiles =
    [
        .. CoreMonsterProfiles.Profiles,

        .. BeastmenMonsterProfiles.Profiles,
        .. ChaosMonsterProfiles.Profiles,
        .. ChaosDwarfsMonsterProfiles.Profiles,
        .. DarkElvesMonsterProfiles.Profiles,
        .. GreenskinsMonsterProfiles.Profiles,
        .. SkavenMonsterProfiles.Profiles,
        .. VampireCountsMonsterProfiles.Profiles,
        .. NeutralMonsterProfiles.Profiles,
        .. DaemonsOfChaosMonsterProfiles.Profiles,
        .. TombKingsMonsterProfiles.Profiles
    ];

    public static MonsterProfile GetById(string id)
    {
        var profile =
            AllProfiles.FirstOrDefault(p => p.Id == id);

        if (profile is null)
        {
            throw new InvalidOperationException(
                $"Monster profile '{id}' was not found.");
        }

        return profile;
    }

    public static bool Exists(string id)
    {
        return AllProfiles.Any(p => p.Id == id);
    }

    public static IReadOnlyList<MonsterProfile> GetAll()
    {
        return AllProfiles;
    }
}