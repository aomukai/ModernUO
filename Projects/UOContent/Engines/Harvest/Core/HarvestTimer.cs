using System;

namespace Server.Engines.Harvest
{
    public class HarvestTimer : Timer
    {
        private readonly int m_Count;
        private readonly HarvestDefinition m_Definition;
        private readonly Mobile m_From;
        private readonly object m_Locked;
        private readonly HarvestSystem m_System;
        private readonly object m_ToHarvest;
        private readonly Item m_Tool;
        private int m_Index;
        private readonly TimeSpan _soundDelay;

        public HarvestTimer(
            Mobile from, Item tool, HarvestSystem system, HarvestDefinition def, object toHarvest,
            object locked
        ) : base(TimeSpan.Zero, def.EffectDelay)
        {
            m_From = from;
            m_Tool = tool;
            m_System = system;
            m_Definition = def;
            m_ToHarvest = toHarvest;
            m_Locked = locked;
            m_Count = def.EffectCounts.RandomElement();
            var original = TimeSpan.FromTicks((m_Count - 1) * def.EffectDelay.Ticks + def.EffectSoundDelay.Ticks);
            var duration = Server.Mobiles.ClassFoodHooks.HarvestDuration?.Invoke(from, def, original) ?? original;
            var factor = original.Ticks > 0 ? duration.Ticks / (double)original.Ticks : 1;
            Interval = TimeSpan.FromTicks((long)(def.EffectDelay.Ticks * factor));
            _soundDelay = original.Ticks > 0 ? TimeSpan.FromTicks((long)(def.EffectSoundDelay.Ticks * factor)) : duration;
        }

        protected override void OnTick()
        {
            if (!m_System.OnHarvesting(m_From, m_Tool, m_Definition, m_ToHarvest, m_Locked, ++m_Index == m_Count, _soundDelay))
            {
                Stop();
            }
        }
    }
}
