using WHQCore.Cards.Events;
using WHQCore.Helpers;

namespace WHQCore.Adventures;

public class CardEventGenerator : IEventGenerator
{
    public EventGenerationResult Generate(
        AdventureSettings settings)
    {
        var draw = EventCardDeck.Draw();
        if (draw.EncounterCard is { } card)
        {
            return new()
            {
                EventName = card.CardName,
                Description = card.SpecialRules ?? string.Empty,
                IsMonsterEncounter = false
            };
        }

        var monsterCard = draw.MonsterCard!;
        var monsters = new List<EncounterMonster>
        {
            new()
            {
                Quantity = monsterCard.Quantity,
                MonsterProfile = MonsterProfileHelper.GetById(monsterCard.MonsterProfileId)
            }
        };

        return new()
        {
            EventName = monsterCard.CardName,
            Description = monsterCard.SpecialRules ?? string.Empty,
            IsMonsterEncounter = true,
            Monsters = monsters
        };
    }
}