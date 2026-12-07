using WHQCore.Libraries.Equipment.ShopStockItems;
using WHQCore.Models.Enums;
using WHQCore.Models.SettlementModels;

namespace WHQCore.Libraries.Equipment.Shops;

public static class FletcherShop
{
    public static ShopModel Shop => new()
    {
        Name = "Fletcher",
        Trader = Trader.Fletcher,
        Items = FletcherShopItems.All.ToList()
    };
}