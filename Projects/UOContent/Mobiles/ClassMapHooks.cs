// SPDX-License-Identifier: GPL-3.0-or-later
using System;
using Server.Items;

namespace Server.Mobiles;

public static class ClassMapHooks
{
    public static Func<Item, bool> FishingCargo { get; set; }
    public static Func<Item, bool> TreasureItem { get; set; }
    public static Func<Mobile, TreasureMap, bool> TreasureUsed { get; set; }
    public static Func<Mobile, int, Map, Item> TreasureFished { get; set; }
    public static Action<Mobile> LocationChanged { get; set; }
    public static Action<BaseCreature, Map> ParagonSpawning { get; set; }
    public static Action<BaseCreature, Point3D, Map> CreatureSpawning { get; set; }
    public static Func<Mobile, bool> BoatOperationAllowed { get; set; }
    public static Action<PlayerMobile, Point3D, Map> TeleportFollowers { get; set; }
    public static Func<Mobile, int, int> SearchRange { get; set; }
    public static Func<Mobile, Mobile, bool> StoryMobileVisible { get; set; }
    public static Func<PlayerMobile, Item, bool> StoryItemVisible { get; set; }
    public static Func<PublicMoongate, Mobile, bool> PublicGateAllowed { get; set; }
    public static Func<PMList[]> PublicGateCatalogue { get; set; }
    public static Func<Mobile, PMList[]> PublicGateWorlds { get; set; }
    public static Action<PublicMoongate, Mobile> PublicGateTraveled { get; set; }
    public static Action<Mobile, RunebookEntry> RunebookTravel { get; set; }
}
