using System;
using System.Runtime.CompilerServices;
using Server.Gumps;
using Server.Mobiles;

namespace Server.Engines.Virtues;

public static class SacrificeVirtue
{
    private const int LossAmount = 500;
    public static readonly TimeSpan GainDelay = TimeSpan.FromDays(1.0);
    public static readonly TimeSpan LossDelay = TimeSpan.FromDays(7.0);

    public static void Initialize()
    {
        VirtueGump.Register(110, OnVirtueUsed);
    }

    public static void OnVirtueUsed(PlayerMobile from)
    {
        if (from.Hidden)
        {
            from.SendLocalizedMessage(1052015); // You cannot do that while hidden.
        }
        else if (!from.Alive)
        {
            Resurrect(from);
        }
    }

    public static void CheckAtrophy(PlayerMobile pm)
    {
        var virtues = VirtueSystem.GetVirtues(pm);
        if (virtues?.Sacrifice > 0 && CanAtrophy(virtues))
        {
            if (VirtueSystem.Atrophy(pm, VirtueName.Sacrifice, LossAmount))
            {
                pm.SendLocalizedMessage(1052041); // You have lost some Sacrifice.
            }

            var level = VirtueSystem.GetLevel(pm, VirtueName.Sacrifice);

            virtues.AvailableResurrects = (int)level;
            virtues.LastSacrificeLoss = Core.Now;
        }
    }

    public static void Resurrect(PlayerMobile from)
    {
        if (from.Alive)
        {
            return;
        }

        if (from.Criminal)
        {
            from.SendLocalizedMessage(1052007); // You cannot use this ability while flagged as a criminal.
        }
        else if (!VirtueSystem.IsSeeker(from, VirtueName.Sacrifice))
        {
            from.SendLocalizedMessage(1052004); // You cannot use this ability.
        }
        else
        {
            var virtues = VirtueSystem.GetVirtues(from);
            if (virtues?.AvailableResurrects > 0)
            {
                /*
                 * We need to wait for them to accept the gump or they can just use
                 * Sacrifice and cancel to have items in their backpack for free.
                 */
                from.SendGump(new ResurrectGump(from, fromSacrifice: true));
            }
            else
            {
                from.SendLocalizedMessage(1052005); // You do not have any resurrections left.
            }
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool CanGain(VirtueContext context) => Core.Now >= context.LastSacrificeGain + GainDelay;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool CanAtrophy(VirtueContext context) => context.LastSacrificeLoss + LossDelay < Core.Now;

}
