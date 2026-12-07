using WHQCore.Models.Enums;

namespace WHQCore.Models.SettlementModels;


public sealed class ShopModel
{
    public Trader Trader { get; init; }

    public string Name { get; init; } = string.Empty;

    public IReadOnlyList<EquipmentData> Items { get; init; }
        = [];
}
