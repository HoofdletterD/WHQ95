using System.Diagnostics.CodeAnalysis;
using WHQCore.Helpers;
using WHQCore.Models;

namespace WHQCore.Heroes.ElfWarrior;

public class ElfWarriorProgressionService : BaseHeroProgressionService
{
    protected override Skill? GetSkillByRoll(string roll)
    {
        return ElfWarriorSkillsLibrary.GetSkillByValue(roll);
    }

    protected override bool TryGetProgression(int level, [NotNullWhen(true)] out ILevelProgression? progression)
    {
        return ElfWarriorLevelProgressionTable.Progression.TryGetValue(level, out progression);
    }
}