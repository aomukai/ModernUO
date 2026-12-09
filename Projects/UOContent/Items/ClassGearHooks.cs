// SPDX-License-Identifier: GPL-3.0-or-later
using System;
using Server.Items;
using Server.Mobiles;

namespace Server;

public enum ClassGearStat
{
    MinDamage, MaxDamage, StrengthRequirement, DexterityRequirement, IntelligenceRequirement,
    Defense, StrengthBonus, DexterityBonus, IntelligenceBonus
}

public interface IClassEquipTransaction : IDisposable
{
    bool Allowed { get; }
    void Complete(bool equipped);
}

public static class ClassGearHooks
{
    public static Func<PlayerMobile, Item, IClassEquipTransaction> EquipTransaction { get; set; }
    public static Func<Mobile, Item, Item, bool?> ConflictingLayer { get; set; }
    public static Func<Item, bool> IgnoreAppearanceRestrictions { get; set; }
    public static Func<Mobile, Item, bool> FortifyUsed { get; set; }
    public static Func<Mobile, Mobile, int, int, int, int, int, int, int?> SpellResistedDamage { get; set; }
    public static Func<Mobile, Mobile, int, int> DirectSpellDamage { get; set; }
    public static Func<Mobile, int, int, int, int, int, int, int?> ResistedDamage { get; set; }
    public static Action<Mobile, Mobile, int, bool> WeaponHit { get; set; }
    public static Func<Item, bool> Unidentified { get; set; }
    public static Func<Item, bool> KeepBroken { get; set; }
    public static Func<Item, bool> WearAllowed { get; set; }
    public static Func<PlayerMobile, int> LightBonus { get; set; }
    public static Func<Mobile, bool> CanRegenerateHits { get; set; }
    public static Func<Mobile, bool> CanRegenerateMana { get; set; }
    public static Func<Mobile, bool> CanRegenerateStamina { get; set; }
    public static Func<BaseCreature,int,int?> StaminaMaximum { get; set; }
    public static Action<Item> DurabilityChanged { get; set; }
    public static Func<Mobile, double, double> MovementDelay { get; set; }
    public static Func<Mobile, TimeSpan, TimeSpan> AttackDelay { get; set; }
    public static Func<Item, bool> CanEnhance { get; set; }
    public static Func<Item, bool> PersistResource { get; set; }
    public static Func<Item, int?> NativeDurabilityBonus { get; set; }
    public static Func<Item, ClassGearStat, int?> Stat { get; set; }
    public static Func<Item, Mobile, bool?> CanEquip { get; set; }
    public static Func<Item, IPropertyList, bool> Properties { get; set; }
    public static Func<BaseAttributes, int, int?> Attribute { get; set; }
    public static Func<Mobile, AosAttribute, int?> MobileAttribute { get; set; }
    public static Func<PlayerMobile, ResistanceType, int?> Resistance { get; set; }
}
