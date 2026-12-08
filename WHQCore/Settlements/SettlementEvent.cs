namespace WHQCore.Settlements;

public sealed class SettlementEvent
{
    public required string EventName { get; init; }
    public required int D66Roll { get; init; }
    public required string Result { get; init; }
}
