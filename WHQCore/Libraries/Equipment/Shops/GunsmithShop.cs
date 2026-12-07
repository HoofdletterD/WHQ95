using WHQCore.Libraries.Equipment.ShopStockItems;
using WHQCore.Models.Enums;
using WHQCore.Models.SettlementModels;

namespace WHQCore.Libraries.Equipment.Shops;

public static class GunSmithShop
{
    public static ShopModel Shop => new()
    {
        Name = "Gunsmith",
        Trader = Trader.Gunsmith,
        Items = GunsmithShopItems.All.ToList()
    };
}