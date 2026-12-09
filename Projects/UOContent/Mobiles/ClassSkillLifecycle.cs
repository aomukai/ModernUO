using ModernUO.CodeGeneratedEvents;

namespace Server.Mobiles;

public static class ClassSkillLifecycle
{
    [OnEvent(nameof(CreatureEvents.CreatureDeathEvent))]
    [OnEvent(nameof(CreatureEvents.CreatureDeletedEvent))]
    public static void EndEffects(BaseCreature creature) => ClassCombatHooks.CreatureEffectsEnded?.Invoke(creature);
}
