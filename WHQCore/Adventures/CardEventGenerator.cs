using System;
using System.Collections.Generic;
using System.Text;
using WHQCore.Cards.Events;

namespace WHQCore.Adventures;

public class CardEventGenerator : IEventGenerator
{
    public EventGenerationResult Generate(
        AdventureSettings settings)
    {
        var card =
            CoreEncounterCards.Cards[
                Random.Shared.Next(
                    CoreEncounterCards.Cards.Count)];


        return new()
        {
            EventName = card.CardName,
            Description = card.SpecialRules ?? string.Empty,
            IsMonsterEncounter = false
        };
    }
}