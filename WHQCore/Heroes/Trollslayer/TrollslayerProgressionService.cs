using System.Diagnostics.CodeAnalysis;
using WHQCore.Helpers;
using WHQCore.Models;

namespace WHQCore.Heroes.Trollslayer;

public class TrollslayerProgressionService : BaseHeroProgressionService
{
    protected override Skill? GetSkillByRoll(string roll)
    {
        return TrollslayerSkillsLibrary.GetSkillByValue(roll);
    }

    protected override bool TryGetProgression(int level, [NotNullWhen(true)] out ILevelProgression? progression)
    {
        return TrollslayerProgressionTable.Progression.TryGetValue(level, out progression);
    }
}