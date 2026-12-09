using System;
using Server.Mobiles;
using Server.Network;

namespace Server.Items;

public static class CorpseRecoveryHooks
{
    public static Func<Corpse, bool> ManagedDecay;
    public static Action<Corpse> Created;
    public static Action<Corpse> Loaded;
    public static Action<Corpse> Deleted;
    public static Func<Corpse, bool> Available;
    public static Func<Corpse, bool> CanAnimate;
    public static Func<BaseCreature, bool> SmallBody;
    public static Action<Corpse, NetState> SendAppearance;
    public static Action<Mobile, Banker> Open;
}
