using WHQCore.Libraries.Equipment.ShopStockItems;
using WHQCore.Models.Enums;
using WHQCore.Models.SettlementModels;

namespace WHQCore.Libraries.Equipment.Shops;

public static class GeneralStoreShop
{
    public static ShopModel Shop => new()
    {
        Name = "General Store",
        Trader = Trader.GeneralStore,
        Items = GeneralStoreItems.All.ToList()
    };
}