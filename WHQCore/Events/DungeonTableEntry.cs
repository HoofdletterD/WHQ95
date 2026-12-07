namespace WHQCore.Events;

public class HazardTableEntry
{
    public int Roll { get; init; }

    public string EventName { get; init; } = string.Empty;

    public string Description { get; init; } = string.Empty;
    public int JourneyWeeksModifier { get; init; }
    public bool EndsJourney { get; init; }
    public bool RestartsJourney { get; init; }
    public string? FinalDestination { get; init; }
    public string LogMessage { get; init; } = string.Empty;
}