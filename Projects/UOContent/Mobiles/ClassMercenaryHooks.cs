// SPDX-License-Identifier: GPL-3.0-or-later
using System;
using Server.Collections;
using Server.ContextMenus;

namespace Server.Mobiles;

public delegate void MercenaryContextEntries(BaseCreature healer, Mobile owner, ref PooledRefList<ContextMenuEntry> entries);
public static class ClassMercenaryHooks
{
    public static Func<BaseCreature, bool> KeepEquipment { get; set; }
    public static Func<BaseCreature, bool> ResurrectionAllowed { get; set; }
    public static Func<PlayerMobile, BaseCreature, OrderType?> RestoredOrder { get; set; }
    public static MercenaryContextEntries ContextEntries { get; set; }
    public static Action<BaseCreature, Mobile, string> Conversation { get; set; }
    public static Action<BaseCreature, Mobile> TradeOpened { get; set; }
    public static Func<BaseCreature, Mobile, bool> ReleaseOrder { get; set; }
}
