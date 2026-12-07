using WHQCore.Libraries.Equipment.ShopStockItems;
using WHQCore.Models.Enums;
using WHQCore.Models.SettlementModels;

namespace WHQCore.Libraries.Equipment.Shops;

public static class AnimalTraderShop
{
    public static ShopModel Shop => new()
    {
        Name = "Animal Trader",
        Trader = Trader.AnimalTrader,
        Items = AnimalTraderShopItems.All.ToList()
    };
}