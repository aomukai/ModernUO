using System;
using Server.Network;

namespace Server;

public delegate int NotorietyHandler(Mobile source, Mobile target);

public static class Notoriety
{
    public const int Innocent = 1;
    public const int Ally = 2;
    public const int CanBeAttacked = 3;
    public const int Criminal = 4;
    public const int Enemy = 5;
    public const int Murderer = 6;
    public const int Invulnerable = 7;

    public static NotorietyHandler Handler { get; set; }
    public static NotorietyHandler NameStyleHandler { get; set; }
    public static Action<NetState, Mobile, Mobile> SendNameStyle { get; set; }

    public static int[] Hues { get; set; } =
    {
        0x000,
        0x059,
        0x03F,
        0x3B2,
        0x3B2,
        0x090,
        0x022,
        0x035
    };

    public static int GetHue(int noto) => noto < 0 || noto >= Hues.Length ? 0 : Hues[noto];

    public static int Compute(Mobile source, Mobile target) => Handler?.Invoke(source, target) ?? CanBeAttacked;

    public static int GetNameHue(Mobile source, Mobile target)
    {
        int style = NameStyleHandler?.Invoke(source, target) ?? 0;
        if (style != 0)
        {
            return GetHue(style);
        }

        return target.NameHue != -1 ? target.NameHue : target.AccessLevel > AccessLevel.Player
            ? 11 : GetHue(Compute(source, target));
    }
}
