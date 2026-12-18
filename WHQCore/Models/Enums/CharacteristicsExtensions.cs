using System.ComponentModel;
using System.Reflection;
using System.Text.RegularExpressions;

namespace WHQCore.Models.Enums;

public static class CharacteristicsExtensions
{
    private static readonly IReadOnlyDictionary<string, Characteristics> Aliases =
        new Dictionary<string, Characteristics>(StringComparer.OrdinalIgnoreCase)
        {
            ["M"] = Characteristics.M,
            ["W"] = Characteristics.W,
            ["A"] = Characteristics.A,
            ["Ld"] = Characteristics.Ld,
            ["L"] = Characteristics.L,
            ["I"] = Characteristics.I,
            ["S"] = Characteristics.S,
            ["Str"] = Characteristics.S,
            ["BS"] = Characteristics.BS,
            ["WS"] = Characteristics.WS,
            ["T"] = Characteristics.T,
            ["WP"] = Characteristics.WP,
            ["Wp"] = Characteristics.WP
        };

    public static string GetDisplayName(this Characteristics characteristic)
    {
        return characteristic
            .GetType()
            .GetField(characteristic.ToString())?
            .GetCustomAttribute<DescriptionAttribute>()?
            .Description ?? characteristic.ToString();
    }

    public static string ExpandCharacteristics(this string value)
    {
        if (string.IsNullOrWhiteSpace(value) || value == "-")
        {
            return value;
        }

        var withoutToHit = Regex.Replace(value, @"\s+to\s+hit\b", string.Empty, RegexOptions.IgnoreCase);

        return Regex.Replace(
            withoutToHit,
            @"\b(WS|BS|WP|Str|Ld|M|W|A|L|I|S|T)\b",
            match => Aliases.TryGetValue(match.Value, out var characteristic)
                ? characteristic.GetDisplayName()
                : match.Value,
            RegexOptions.IgnoreCase);
    }
}
