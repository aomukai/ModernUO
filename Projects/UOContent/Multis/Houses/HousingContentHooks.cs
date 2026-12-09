using System;

namespace Server.Multis;

public static class HousingContentHooks
{
    public static Func<Mobile, bool> AcquisitionAllowed { get; set; }
    public static Func<Mobile, Map, bool> PlacementAllowed { get; set; }
    public static Func<Mobile, BaseHouse, bool> DemolitionRequested { get; set; }
    public static bool AccountOwners { get; set; }
    public static Action<BaseHouse, Mobile> OwnershipChanged { get; set; }

    public static bool CanAcquire(Mobile from)
    {
        if (AcquisitionAllowed?.Invoke(from) != false)
        {
            return true;
        }

        from.SendMessage("Someone on your account must receive civic recognition before acquiring a home.");
        return false;
    }

    public static bool CanPlace(Mobile from)
    {
        var isStaff = from.AccessLevel >= AccessLevel.GameMaster;
        if (!(PlacementAllowed?.Invoke(from, from.Map) ?? (isStaff || CanAcquire(from))))
        {
            return false;
        }

        if (!isStaff && BaseHouse.HasAccountHouse(from))
        {
            from.SendLocalizedMessage(501271); // You already own a house, you may not place another!
            return false;
        }

        return true;
    }
}
