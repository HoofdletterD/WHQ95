using WHQCore.Libraries.Equipment.ShopStockItems;
using WHQCore.Models.Enums;
using WHQCore.Models.SettlementModels;

namespace WHQCore.Libraries.Equipment.Shops;

public static class WeaponsmithShop
{
    public static ShopModel Shop => new()
    {
        Name = "Weaponsmith",
        Trader = Trader.Weaponsmith,
        Items = WeaponsmithShopItems.All.ToList()
    };
}