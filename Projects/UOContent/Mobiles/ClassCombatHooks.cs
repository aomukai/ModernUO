// SPDX-License-Identifier: GPL-3.0-or-later
using System;
using Server.Items;
namespace Server.Mobiles;
// A content assembly can own player attacks while NPC combat remains independent.
public readonly record struct ClassSkillDamage(int Total, int Physical)
{
    public int? Total256 { get; init; }
    public int Physical256 { get; init; }
    public object WeaponContext { get; init; }
}
// Native fields after the existing chaos allocation; no drain inference.
public readonly record struct ClassUnresistedPacket(int Damage, int Physical, int Fire,
    int Cold, int Poison, int Lightning, int Direct, bool Weapon, bool Ranged);
public static class ClassCombatHooks
{
    public static Func<PlayerMobile, bool> DeathAllowed { get; set; }
    public static Func<BaseCreature, Mobile, bool?> CreatureEnemy { get; set; }
    public static Func<BaseCreature, Mobile, bool?> CreatureFriend { get; set; }
    public static Func<BaseCreature, Mobile, Mobile> CreatureDamageMaster { get; set; }
    public static Func<Mobile, Mobile, int, int> ApplyDamage256 { get; set; }
    public static Func<Mobile, Mobile, IDisposable> WeaponDamageHealth { get; set; }
    public static Func<Mobile, Mobile, bool, IDisposable> MeleeAttempt { get; set; }
    public static Func<Mobile, Mobile, int, bool, Action> PreparedWeaponDamage { get; set; }
    public static Func<Mobile, Mobile, int, bool, object, Action> PreparedWeaponDamageContext { get; set; }
    // A landed contact may supply an effect to run immediately after this packet commits its damage.
    public static Action DispatchPreparedWeaponDamage(Mobile source, Mobile target, int physical256, bool ranged, ClassSkillDamage? hit)
    {
        if (hit?.WeaponContext is { } context && PreparedWeaponDamageContext is { } receive)
        {
            return receive(source, target, physical256, ranged, context);
        }
        else
        {
            return PreparedWeaponDamage?.Invoke(source, target, physical256, ranged);
        }
    }
    public static Func<Mobile, Mobile, Mobile> ProjectileTarget { get; set; }
    public static Action<Mobile, Mobile, string> SkillMissileHit { get; set; }
    public static Action<Mobile> CreatureEffectsEnded { get; set; }
    public static Func<PlayerMobile, int, int> WalkingDelay { get; set; }
    public static Func<Mobile, Mobile, int, int, int, int, int, int, bool, bool, bool, ClassSkillDamage?> SkillResistedDamage { get; set; }
    public static Func<Mobile, Mobile, int, int, bool, bool, ClassSkillDamage?> SkillUnresistedDamage { get; set; }
    public static Func<Mobile, Mobile, ClassUnresistedPacket, ClassSkillDamage?> SkillUnresistedTypedDamage { get; set; }
    public static Action<Mobile, Mobile, int, bool> SkillWeaponHit { get; set; }
    public static Func<BaseCreature, bool> ControlThink { get; set; }
    public static Func<Mobile, Mobile, bool> TargetAllowed { get; set; }
    public static Func<Mobile, int, int> RunningStaminaCost { get; set; }
    public static Func<BaseCreature, bool> PersistentMinion { get; set; }
    public static Action<PlayerMobile> SuspendMinions { get; set; }
    public static Action<PlayerMobile> ResumeMinions { get; set; }
    public static Action<Mobile> OccupancyChanged { get; set; }
    public static Func<Mobile, bool> ActionAllowed { get; set; }
    public static Func<BaseCreature, bool> CreatureSupportAllowed { get; set; }
    public static Func<Mobile, Mobile, bool> PassThrough { get; set; }
    public static Action<BaseCreature, IPoint3D, int> MovementGoal { get; set; }
    public static Func<BaseCreature, IPoint3D, Point3D?> FreeDestination { get; set; }
    public static Func<BaseCreature, bool> OverlapMovement { get; set; }
    public static Func<Mobile, Mobile, bool> Friendly { get; set; }
    public static Action<PlayerMobile, Container> PlayerDied { get; set; }
    public static Action<PlayerMobile, Corpse> PlayerCorpseCreated { get; set; }
    public static Action<PlayerMobile, SkillName, double> SkillChanged { get; set; }
    public static Func<Mobile, Mobile, TimeSpan?> CreatureSwing { get; set; }
    public static Func<Mobile, Mobile, BaseRanged, TimeSpan?> CompanionRangedSwing { get; set; }
    public static Func<BaseCreature, Mobile, bool?> GuardTarget { get; set; }
    public static Func<BaseCreature, int> PetCombatRangeBonus { get; set; }
    public static Func<BaseCreature, bool> SourceWeaponDamage { get; set; }
    public static Func<PlayerMobile, int, int?> ResourceMaximum { get; set; }
    public static Func<BaseCreature, int, int, int?> CreatureResourceMaximum { get; set; }
    public static Func<PlayerMobile, int, int> FinalDamage { get; set; }
    public static Func<PlayerMobile, int, int> RunningDelay { get; set; }
    public static Action<PlayerMobile> EquipmentChanged { get; set; }
    public static Func<Mobile, Mobile, bool?> ClassHitCheck { get; set; }
    public static Action<BaseCreature, IPropertyList> CreatureTooltipProperties { get; set; }
    public static Func<BaseWeapon, IPropertyList, bool> WeaponSpeedProperties { get; set; }
    public static Action<Dagger, IPropertyList> DaggerProperties { get; set; }
    public static Func<PlayerMobile, bool> MovementAllowed { get; set; }
    public static Func<BaseCreature, bool> CreatureMovementAllowed { get; set; }
    public static Func<Mobile, Item, bool> BypassKey { get; set; }
    public static Func<BaseCreature, int, int, int, int, int, int, int?> CreatureResistedDamage { get; set; }
    public static Func<BaseCreature, int> CreatureRecoveryRemaining { get; set; }
    public static Action<BaseCreature, Mobile, int, bool> CreatureDamaged { get; set; }
    public static Action<PlayerMobile, Direction> Moved { get; set; }
    public static Action<PlayerMobile, Map, Point3D> Walked { get; set; }
    public static Func<PlayerMobile, bool> DefenseSuppressed { get; set; }
    public static Func<PlayerMobile, bool> Enabled { get; set; }
    public static Func<PlayerMobile, SkillName, bool> SkillGainAllowed { get; set; }
    public static Action<PlayerMobile, Mobile> AttackRequested { get; set; }
}
