using WHQCore.Cards.Events;
using WHQCore.Helpers;

namespace WHQCore.Adventures;

public class CardEventGenerator : IEventGenerator
{
    public EventGenerationResult Generate(
        AdventureSettings settings)
    {
        // The Event deck is a single combined deck of Encounter cards and
        // Wandering Monster cards, so every individual card has an equal
        // chance of being drawn regardless of which pile it came from.
        var encounterCount = CoreEncounterCards.Cards.Count;
        var monsterCount = CoreMonsterCards.Cards.Count;

        var index = Random.Shared.Next(encounterCount + monsterCount);

        if (index < encounterCount)
        {
            var card = CoreEncounterCards.Cards[index];

            return new()
            {
                EventName = card.CardName,
                Description = card.SpecialRules ?? string.Empty,
                IsMonsterEncounter = false
            };
        }

        var monsterCard = CoreMonsterCards.Cards[index - encounterCount];

        var monsters = new List<EncounterMonster>();
        var profile =
            MonsterProfileHelper.GetById(
                monsterCard.MonsterProfileId);
        {
            monsters.Add(new EncounterMonster
            {
                Quantity = monsterCard.Quantity,
                MonsterProfile = MonsterProfileHelper.GetById(monsterCard.MonsterProfileId)
            });
        }

        return new()
        {
            EventName = monsterCard.CardName,
            Description = monsterCard.SpecialRules ?? string.Empty,
            IsMonsterEncounter = true,
            Monsters = monsters
        };
    }
}