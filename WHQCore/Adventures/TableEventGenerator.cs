using WHQCore.Helpers;
using WHQCore.Logic;
using WHQCore.MonsterTables;
using WHQCore.Events;

namespace WHQCore.Adventures;

public class TableEventGenerator : IEventGenerator
{
    public TableEventGenerationResult GenerateMonsterEncounter(AdventureSettings settings)
    {
        while (true)
        {
            var d66Roll = DiceRoller.RollD66Int();
            var entries = BattleLevelMonsterTableResolver.ResolveAll(
                settings.HighestBattleLevel,
                d66Roll);
            var monsters = entries
                .Where(entry => !string.IsNullOrWhiteSpace(entry.MonsterProfileId))
                .Select(entry => new TableMonsterResult
                {
                    MonsterProfileId = entry.MonsterProfileId,
                    Quantity = entry.Quantity
                })
                .ToList();

            if (monsters.Count == 0)
            {
                continue;
            }

            return new TableEventGenerationResult
            {
                Type = "monster",
                EventName = "Monster Encounter",
                BattleLevel = settings.HighestBattleLevel,
                D66Roll = d66Roll,
                Monsters = monsters
            };
        }
    }

    public TableEventGenerationResult GenerateDungeonEvent(AdventureSettings settings)
    {
        var eventRoll = DiceRoller.RollD66Int();
        var dungeonEvent = DungeonEventTable.Events.FirstOrDefault(entry => entry.Roll == eventRoll);

        return new TableEventGenerationResult
        {
            Type = "encounter",
            EventName = dungeonEvent?.EventName ?? "Unknown Dungeon Event",
            Description = dungeonEvent?.Description ?? string.Empty,
            BattleLevel = settings.HighestBattleLevel,
            D66Roll = eventRoll
        };
    }

    public TableEventGenerationResult GenerateTableResult(AdventureSettings settings)
    {
        if (Random.Shared.Next(100) < TableEventConfiguration.MonsterEncounterChancePercent)
        {
            var d66Roll = DiceRoller.RollD66Int();
            var entries = BattleLevelMonsterTableResolver.ResolveAll(settings.HighestBattleLevel, d66Roll);

            if (entries.Count == 0 || entries.All(entry => string.IsNullOrWhiteSpace(entry.MonsterProfileId)))
            {
                return new TableEventGenerationResult
                {
                    Type = "special",
                    EventName = entries.FirstOrDefault()?.Notes ?? "No Encounter",
                    Description = entries.FirstOrDefault()?.Notes ?? string.Empty,
                    BattleLevel = settings.HighestBattleLevel,
                    D66Roll = d66Roll
                };
            }

            return new TableEventGenerationResult
            {
                Type = "monster",
                EventName = "Monster Encounter",
                BattleLevel = settings.HighestBattleLevel,
                D66Roll = d66Roll,
                Monsters =
                [
                    .. entries
                        .Where(entry => !string.IsNullOrWhiteSpace(entry.MonsterProfileId))
                        .Select(entry => new TableMonsterResult
                        {
                            MonsterProfileId = entry.MonsterProfileId,
                            Quantity = entry.Quantity
                        })
                ]
            };
        }

        var eventRoll = DiceRoller.RollD66Int();
        var dungeonEvent = DungeonEventTable.Events.FirstOrDefault(entry => entry.Roll == eventRoll);

        return new TableEventGenerationResult
        {
            Type = "encounter",
            EventName = dungeonEvent?.EventName ?? "Unknown Dungeon Event",
            Description = dungeonEvent?.Description ?? string.Empty,
            BattleLevel = settings.HighestBattleLevel,
            D66Roll = eventRoll
        };
    }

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