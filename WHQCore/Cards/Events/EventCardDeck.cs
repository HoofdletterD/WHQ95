namespace WHQCore.Cards.Events;

public sealed class EventCardDraw
{
    public EventCardMonster? MonsterCard { get; init; }

    public EventCardEncounter? EncounterCard { get; init; }

    public bool IsMonsterEncounter => MonsterCard is not null;
}

public static class EventCardDeck
{
    public static EventCardDraw Draw()
    {
        var encounterCount = CoreEncounterCards.Cards.Count;
        var index = Random.Shared.Next(encounterCount + CoreMonsterCards.Cards.Count);

        if (index < encounterCount)
        {
            return new EventCardDraw
            {
                EncounterCard = CoreEncounterCards.Cards[index]
            };
        }

        return new EventCardDraw
        {
            MonsterCard = CoreMonsterCards.Cards[index - encounterCount]
        };
    }
}
