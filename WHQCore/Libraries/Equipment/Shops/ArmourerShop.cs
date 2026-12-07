using WHQCore.Libraries.Equipment.ShopStockItems;
using WHQCore.Models.Enums;
using WHQCore.Models.SettlementModels;

namespace WHQCore.Libraries.Equipment.Shops;

public static class ArmourerShop
{
    public static ShopModel Shop => new()
    {
        Name = "Armourer",
        Trader = Trader.Armourer,
        Items = ArmourerShopItems.All.ToList()
    };
}