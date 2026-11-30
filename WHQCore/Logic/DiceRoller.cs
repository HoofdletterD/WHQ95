using System.Text.RegularExpressions;

namespace WHQCore.Logic;

public static class DiceRoller
{
    private static readonly Random _random = new();

    public static int RollD6()
    {
        return _random.Next(1, 7);
    }

    public static int Roll2D6()
    {
        return RollD6() + RollD6();
    }

    public static int RollD66Int()
    {
        var tens = _random.Next(1, 7);
        var ones = _random.Next(1, 7);

        return (tens * 10) + ones;
    }

    public static DiceRollResult RollD6WithRerollIfOne(out int first, out int reroll)
    {
        first = RollD6();

        if (first == 1)
        {
            reroll = RollD6();
            return new DiceRollResult
            {
                FirstRoll = first,
                Reroll = reroll
            };
        }

        reroll = 0; // no reroll needed
        return new DiceRollResult
        {
            FirstRoll = first,
            Reroll = null
        };
    }

    public static int RollDie(int sides)
    {
        return _random.Next(1, sides + 1);
    }


    public class DiceRollResult
    {
        public int FirstRoll { get; set; }
        public int? Reroll { get; set; }

        public int Total => Reroll.HasValue ? Reroll.Value : FirstRoll;

        public override string ToString()
        {
            return Reroll.HasValue
                ? $"Rolled {FirstRoll} → rerolled to {Reroll.Value}"
                : $"Rolled {FirstRoll}";
        }
    }

    public static class SpellDiceCombiner
    {
        public static List<List<int>> GenerateAllCastingCombinations(List<int> dice)
        {
            var results = new List<List<int>>();
            Generate(dice, [], results);
            return results;
        }

        private static void Generate(List<int> remaining, List<int> current, List<List<int>> results)
        {
            if (remaining.Count == 0)
            {
                results.Add([..current]);
                return;
            }

            for (var i = 1; i <= remaining.Count; i++)
            {
                var subset = remaining.Take(i).ToList();
                var sum = subset.Sum();

                var rest = remaining.Skip(i).ToList();

                var next = new List<int>(current) { sum };

                Generate(rest, next, results);
            }
        }
    }

    public static List<int> GetPossibleCastingNumbers(List<int> dice)
    {
        var results = new HashSet<int>();

        var n = dice.Count;
        for (var mask = 1; mask < (1 << n); mask++)
        {
            var sum = 0;
            for (var i = 0; i < n; i++)
            {
                if ((mask & (1 << i)) != 0)
                    sum += dice[i];
            }
            results.Add(sum);
        }

        return results.ToList();
    }

    public static bool RemoveDiceForCastingNumber(List<int> dice, int target)
    {
        var n = dice.Count;

        // Try all subsets to find one that sums to target
        for (var mask = 1; mask < (1 << n); mask++)
        {
            var sum = 0;
            var indices = new List<int>();
            for (var i = 0; i < n; i++)
            {
                if ((mask & (1 << i)) != 0)
                {
                    sum += dice[i];
                    indices.Add(i);
                }
            }

            if (sum == target)
            {
                // Remove dice starting from highest index so removal doesn't shift earlier ones
                foreach (var idx in indices.OrderByDescending(x => x))
                {
                    dice.RemoveAt(idx);
                }
                return true;
            }
        }

        return false; // No combination found
    }

    public static string RollD666()
    {
        var hundreds = RollD6();
        var tens = RollD6();
        var ones = RollD6();
        return $"{hundreds}{tens}{ones}";
    }

    private static readonly Regex DiceExpressionPattern = new(
        @"^(?<count>\d+)D(?<sides>\d+)(?<modifier>[+-]\d+)?$",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    public static int? RollExpression(string expression)
    {
        if (string.IsNullOrWhiteSpace(expression))
            return null;

        var trimmed = expression.Trim();

        // "n/a", "-" and "Special" entries have no fixed/rollable quantity
        // (e.g. redirect or unique narrative entries in the monster tables).
        if (trimmed is "n/a" or "-" or "Special")
            return null;

        if (int.TryParse(trimmed, out var fixedValue))
            return fixedValue;

        var match = DiceExpressionPattern.Match(trimmed);
        if (!match.Success)
            throw new ArgumentException($"Unsupported dice expression: {expression}. Add support to DiceRoller class.");

        var count = int.Parse(match.Groups["count"].Value);
        var sides = int.Parse(match.Groups["sides"].Value);
        var modifier = match.Groups["modifier"].Success ? int.Parse(match.Groups["modifier"].Value) : 0;

        var total = 0;
        for (var i = 0; i < count; i++)
            total += RollDie(sides);

        return total + modifier;
    }

    /// <summary>
    /// Returns the highest value a quantity expression (e.g. "2D6", "1D3+1", "12")
    /// can ever produce, without rolling. Returns null for non-numeric entries
    /// such as "Special" that have no fixed maximum.
    /// </summary>
    public static int? GetMaxValue(string expression)
    {
        if (string.IsNullOrWhiteSpace(expression))
            return null;

        var trimmed = expression.Trim();

        if (trimmed is "n/a" or "-" or "Special")
            return null;

        if (int.TryParse(trimmed, out var fixedValue))
            return fixedValue;

        var match = DiceExpressionPattern.Match(trimmed);
        if (!match.Success)
            return null;

        var count = int.Parse(match.Groups["count"].Value);
        var sides = int.Parse(match.Groups["sides"].Value);
        var modifier = match.Groups["modifier"].Success ? int.Parse(match.Groups["modifier"].Value) : 0;

        return (count * sides) + modifier;
    }
}

