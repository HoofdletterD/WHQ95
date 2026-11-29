using WHQCore.Helpers;
using WHQCore.Logic;
using WHQCore.MonsterTables;

namespace WHQCore.Adventures;

public class TableEventGenerator : IEventGenerator
{
    public EventGenerationResult Generate(
        AdventureSettings settings)
    {
        var d66Roll =
            DiceRoller.RollD66Int();

        var entries =
            BattleLevelMonsterTableResolver.ResolveAll(
                settings.HighestBattleLevel,
                d66Roll);

        if (entries.Count == 0)
        {
            return new()
            {
                EventName = "No Encounter",
                BattleLevel = settings.HighestBattleLevel,
                D66Roll = d66Roll
            };
        }

        var firstEntry = entries.First();

        if (string.IsNullOrWhiteSpace(firstEntry.MonsterProfileId))
        {
            return new()
            {
                EventName = firstEntry.Notes ?? "Special Event",
                BattleLevel = settings.HighestBattleLevel,
                D66Roll = d66Roll,
                Description = firstEntry.Notes ?? string.Empty
            };
        }

        var monsters =
            entries
                .Where(e => !string.IsNullOrWhiteSpace(e.MonsterProfileId))
                .Select(e => new EncounterMonster
                {
                    Quantity = e.Quantity,
                    MonsterProfile =
                        MonsterProfileHelper.GetById(
                            e.MonsterProfileId)
                })
                .ToList();

        return new()
        {
            EventName = "Monster Encounter",
            BattleLevel = settings.HighestBattleLevel,
            D66Roll = d66Roll,
            IsMonsterEncounter = true,
            Monsters = monsters
        };
    }
}