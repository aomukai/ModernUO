using System;
using Server.Mobiles;

namespace Server.Engines.Insurance;

public static class InsuranceContentHooks
{
    public static Func<Mobile, Item, int> Cost { get; set; }
    public static Func<Mobile, Item, bool> Eligible { get; set; }
    public static Action<Mobile, Item, bool> Toggle { get; set; }
    public static Action<Mobile> OpenMenu { get; set; }
    public static Action<Mobile> BeforeDeath { get; set; }
    public static Func<PlayerMobile, Item, bool> DeathItem { get; set; }
    public static Action<Mobile> AfterDeath { get; set; }
    public static Action<Mobile, Item> Received { get; set; }
    public static Action<PlayerMobile> Deleted { get; set; }
}
