
using WHQCore.Models.Enums;

namespace WHQCore.Models;

public class RoleplayWarriorAction
{
    public string Name { get; init; } = string.Empty;

    public string Description { get; init; } = string.Empty;

    public string Test { get; init; } = string.Empty;

    public string Notes { get; init; } = string.Empty;

    public Dictionary<HeroCode, int> SuggestedModifiers { get; init; } = new();
}