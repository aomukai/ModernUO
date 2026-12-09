using System;
using Server.Items;
namespace Server.Mobiles;
public static class ClassLootHooks
{
    public static Func<BaseCreature, bool> SuppressDrops { get; set; }
    public static Func<BaseCreature, Container, bool> PreserveCorpse { get; set; }
    public static Func<BaseCreature, Container, bool> RetainOriginal { get; set; }
    public static Func<BaseCreature, bool> IsRetainedOriginal { get; set; }
    public static Action<BaseCreature> BeforeDeath { get; set; }
    public static Action<BaseCreature, Container> CreatureDied { get; set; }
    public static Action<Mobile, Corpse> Carved { get; set; }
    public static Action<Corpse> ContentsChanged { get; set; }
    // A null result leaves the container on its native rules.
    public static Func<LockableContainer, bool?> WorldChestLocked { get; set; }
    public static Func<Mobile, LockableContainer, bool?> OpenWorldChest { get; set; }
}
