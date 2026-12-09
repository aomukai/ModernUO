// SPDX-License-Identifier: GPL-3.0-or-later
using System;
using System.Collections.Generic;
using Server.Collections;
using Server.ContextMenus;
using Server.Mobiles;

namespace Server;

public delegate void VendorServiceEntries(BaseVendor vendor, Mobile from, ref PooledRefList<ContextMenuEntry> entries);

public static class ClassEconomyHooks
{
    public static VendorServiceEntries ServiceEntries { get; set; }
    public static Func<BaseVendor, IBuyItemInfo[]> Stock { get; set; }
    public static Action<BaseVendor, Mobile> PurchaseOpened { get; set; }
    public static Func<BaseVendor, Mobile, bool, bool> ShopListOpened { get; set; }
    public static Func<BaseVendor, Mobile, int, int> PurchasePrice { get; set; }
    public static Func<BaseVendor, IShopSellInfo[], IShopSellInfo[]> SellInfo { get; set; }
    public static Func<BaseVendor, Mobile, List<BuyItemResponse>, bool?> BuyItems { get; set; }
    public static Func<BaseVendor, Mobile, List<SellItemResponse>, bool?> SellItems { get; set; }
    public static Func<Item, bool> SellAllowed { get; set; }
    public static Func<Item, bool> ResaleAllowed { get; set; }
    public static Func<Item, int, int> SellPrice { get; set; }
    public static Func<Mobile, Item, bool> LegacySalvageAllowed { get; set; }
    public static bool AllowLegacySalvage(Mobile from, Item item) => LegacySalvageAllowed?.Invoke(from, item) ?? true;
}
