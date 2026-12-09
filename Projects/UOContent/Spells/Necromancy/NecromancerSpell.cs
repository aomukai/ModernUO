using Server.Items;

namespace Server.Spells.Necromancy;

public abstract class NecromancerSpell : Spell
{
    public NecromancerSpell(Mobile caster, Item scroll, SpellInfo info) : base(caster, scroll, info)
    {
    }

    public abstract double RequiredSkill { get; }
    public abstract int RequiredMana { get; }

    public override SkillName CastSkill => SkillName.Necromancy;
    public override SkillName DamageSkill => SkillName.SpiritSpeak;

    public override bool ClearHandsOnCast => false;

    // Necromancer spells are not affected by fast cast items, though they are by fast cast recovery
    public override double CastDelayFastScalar => Core.SE ? base.CastDelayFastScalar : 0;

    public override void GetCastSkills(out double min, out double max)
    {
        min = RequiredSkill;
        max = Scroll != null ? min : RequiredSkill + 40.0;
    }

    public override bool ConsumeReagents() => base.ConsumeReagents() || ArcaneGem.ConsumeCharges(Caster, 1);

    public override int GetMana() => RequiredMana;
}