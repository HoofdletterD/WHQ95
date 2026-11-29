using System.Diagnostics.CodeAnalysis;
using WHQCore.Helpers;
using WHQCore.Models;

namespace WHQCore.Heroes.Barbarian;

public class BarbarianProgressionService : BaseHeroProgressionService
{
    protected override Skill? GetSkillByRoll(string roll)
    {
        return BarbarianSkillsLibrary.GetSkillByValue(roll);
    }

    protected override bool TryGetProgression(int level, [NotNullWhen(true)] out ILevelProgression? progression)
    {
        return BarbarianProgressionTable.Progression.TryGetValue(level, out progression);
    }
}