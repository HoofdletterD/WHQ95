using System.Diagnostics.CodeAnalysis;
using WHQCore.Logic;
using WHQCore.Models;

namespace WHQCore.Helpers;

public abstract class BaseHeroProgressionService : IHeroProgression
{

    public virtual LevelUpResult LevelUp(Hero character)
    {
        if (character.BattleLevel >= 10)
        {
            return new LevelUpResult(
                false,
                "Maximum level reached.",
                character.BattleLevel
            );
        }

        var nextLevel = character.BattleLevel + 1;

        if (!Hero.GoldCostPerLevel.TryGetValue(nextLevel, out var cost))
        {
            return new LevelUpResult(
                false,
                "No gold cost found for next level.",
                character.BattleLevel
            );
        }

        if (!HasTrainingFunds(character, cost))
        {
            return new LevelUpResult(
                false,
                $"Not enough {TrainingResourceName} to level up (need {cost}).",
                character.BattleLevel
            );
        }

        if (!TryGetProgression(nextLevel, out _))
        {
            return new LevelUpResult(
                false,
                $"No progression defined for Battle Level {nextLevel}.",
                character.BattleLevel
            );
        }

        SpendTrainingFunds(character, cost);
        character.BattleLevel++;

        ApplyProgression(character);

        return new LevelUpResult(
            true,
            $"Levelled up to Battle Level {character.BattleLevel}.",
            character.BattleLevel
        );
    }

    protected virtual bool HasTrainingFunds(Hero character, int cost) =>
        character.Gold >= cost;

    protected virtual string TrainingResourceName => "gold";

    protected virtual void SpendTrainingFunds(Hero character, int cost)
    {
        character.Gold -= cost;
    }

    protected abstract Skill? GetSkillByRoll(string roll);

    // Only spellcasting heroes (currently the Wizard) support learning spells by roll;
    // other hero types never call this, so a single shared default avoids repeating
    // identical "not supported" overrides on every non-caster hero.
    protected virtual Spell? GetSpellByRoll(string roll)
    {
        throw new NotSupportedException($"{GetType().Name} does not support spell progression.");
    }

    protected virtual void ApplyRandomSkill(Hero character)
    {
        Skill? newSkill = null;
        var existingValues = new HashSet<string>(character.Skills.Select(s => s.Value));
        var attempts = 0;

        do
        {
            if (attempts++ > 10)
                break;

            var roll = DiceRoller.Roll2D6();
            newSkill = GetSkillByRoll(roll.ToString());
        } while (newSkill != null && existingValues.Contains(newSkill.Value));

        if (newSkill != null && !existingValues.Contains(newSkill.Value))
        {
            character.Skills.Add(newSkill);
        }
    }


    
    public virtual void ApplyProgression(Hero character)
    {
        if (!TryGetProgression(character.BattleLevel, out var progression))
            return;

        StatProgressionApplier.Apply(character, progression);

        if (progression.GainsWoundRoll)
            ApplyWoundRoll(character);

        if (progression.GainsRandomSkill)
            ApplyRandomSkill(character);
    }

    protected abstract bool TryGetProgression(int level, [NotNullWhen(true)] out ILevelProgression? progression);

    protected virtual void ApplyWoundRoll(Hero character)
    {
        var roll = DiceRoller.RollDie(6);
        var rerolled = false;

        if (roll == 1)
        {
            roll = DiceRoller.RollDie(6);
            rerolled = true;
        }

        character.StartingWounds += roll;
        character.AddSkillNote($"(rolled {roll}{(rerolled ? " 1 rerolled" : "")})");
    }
}