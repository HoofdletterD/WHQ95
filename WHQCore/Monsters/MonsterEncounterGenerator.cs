using WHQCore.Logic;
using WHQCore.Models.MonsterModels;
using WHQCore.MonsterTables;

namespace WHQCore.Monsters;

public static class MonsterEncounterGenerator
{
    public static Encounter GenerateEncounter(int battleLevel, int d66Roll)
    {
        var entries = BattleLevelMonsterTableResolver.ResolveAll(battleLevel, d66Roll);

        return new Encounter
        {
            MonsterGroups =
            [
                .. entries
                    // Some table entries are redirect/special-event notes (e.g. "Roll on
                    // Level 2 Monster Table") with no monster to place; skip those here.
                    .Where(x => !string.IsNullOrWhiteSpace(x.MonsterProfileId))
                    .Select(x => new MonsterGroup
                    {
                        MonsterProfileId = x.MonsterProfileId,
                        QuantityExpression = x.Quantity
                    })
            ]
        };
    }

    public static GeneratedEncounter GenerateEncounterWithQuantities(int battleLevel, int d66Roll)
    {
        var encounter = GenerateEncounter(battleLevel, d66Roll);

        return new GeneratedEncounter
        {
            MonsterGroups =
            [
                .. encounter.MonsterGroups
                    .Select(x => new GeneratedMonsterGroup
                    {
                        MonsterProfileId = x.MonsterProfileId,
                        Quantity = DiceRoller.RollExpression(x.QuantityExpression)
                    })
            ]
        };
    }
}
