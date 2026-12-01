using System.Text.RegularExpressions;

namespace WHQCore.Monsters;

public static class MonsterAllegianceExtensions
{
    // Overrides for allegiances whose display name isn't just a spaced-out version of the enum name.
    private static readonly Dictionary<MonsterAllegiance, string> DisplayNameOverrides = new()
    {
        [MonsterAllegiance.Greenskins] = "Orcs & Goblins",
        [MonsterAllegiance.DaemonsOfChaos] = "Daemons of Chaos"
    };

    /// <summary>Human-readable allegiance name, e.g. "ChaosDwarfs" becomes "Chaos Dwarfs".</summary>
    public static string GetDisplayName(this MonsterAllegiance allegiance)
    {
        if (DisplayNameOverrides.TryGetValue(allegiance, out var overrideName))
        {
            return overrideName;
        }

        return Regex.Replace(allegiance.ToString(), "(?<!^)(?=[A-Z])", " ");
    }
}
