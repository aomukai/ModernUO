using System;
using Server.Engines.CannedEvil;
using Server.Mobiles;
using Server.Text;

namespace Server.Misc
{
    public static class Titles
    {
        private static readonly string[,] m_Levels =
        {
            { "Neophyte", "Neophyte", "Neophyte" },
            { "Novice", "Novice", "Novice" },
            { "Apprentice", "Apprentice", "Apprentice" },
            { "Journeyman", "Journeyman", "Journeyman" },
            { "Expert", "Expert", "Expert" },
            { "Adept", "Adept", "Adept" },
            { "Master", "Master", "Master" },
            { "Grandmaster", "Grandmaster", "Grandmaster" },
            { "Elder", "Tatsujin", "Shinobi" },
            { "Legendary", "Kengo", "Ka-ge" }
        };

        // Compatibility for stock content scripts. Reputation awards have no gameplay effect.
        public static void AwardFame(Mobile m, int offset, bool message) { }
        public static void AwardKarma(Mobile m, int offset, bool message) { }
        public static void SetKarma(Mobile m, int newKarma, bool message) { }

        public static string ComputeTitle(Mobile beholder, Mobile beheld)
        {
            if (beheld is PlayerMobile player && CharacterTitleHooks.Display?.Invoke(player) is { } display)
            {
                return display.Paperdoll(player.Name ?? "");
            }
            using var title = ValueStringBuilder.Create();

            title.Append(beheld.Name);
            var showSkillTitle = beheld.ShowFameTitle && beholder == beheld;

            if (beheld is PlayerMobile mobile && mobile.DisplayChampionTitle)
            {
                var titleLabel = ChampionTitleSystem.GetChampionTitleLabel(mobile);
                if (titleLabel > 0)
                {
                    // Should this be translated to the receivers language? Prefix titles aren't?
                    title.Append($": {Localization.GetText(titleLabel)}");

                    // Do not display the skills title
                    return title.ToString();
                }
            }

            var customTitle = beheld.Title?.Trim();

            if (customTitle?.Length > 0)
            {
                title.Append($" {customTitle}");
            }
            else if (showSkillTitle && beheld.Player)
            {
                var skillTitle = GetSkillTitle(beheld);

                if (skillTitle != null)
                {
                    title.Append($", {skillTitle}");
                }
            }

            return title.ToString();
        }

        public static string GetSkillTitle(Mobile mob)
        {
            var highest = GetHighestSkill(mob); // beheld.Skills.Highest;

            if (highest?.BaseFixedPoint >= 300)
            {
                var skillLevel = GetSkillLevel(highest);
                var skillTitle = highest.Info.Title;

                if (mob.Female && skillTitle.EndsWithOrdinal("man"))
                {
                    return $"{skillLevel} {skillTitle.AsSpan(0, skillTitle.Length - 3)}woman";
                }

                return $"{skillLevel} {skillTitle}";
            }

            return null;
        }

        private static Skill GetHighestSkill(Mobile m)
        {
            var skills = m.Skills;

            if (!Core.AOS)
            {
                return skills.Highest;
            }

            Skill highest = null;

            for (var i = 0; i < m.Skills.Length; ++i)
            {
                var check = m.Skills[i];

                if (highest == null || check.BaseFixedPoint > highest.BaseFixedPoint)
                {
                    highest = check;
                }
                else if (highest.Lock != SkillLock.Up && check.Lock == SkillLock.Up &&
                         check.BaseFixedPoint == highest.BaseFixedPoint)
                {
                    highest = check;
                }
            }

            return highest;
        }

        private static string GetSkillLevel(Skill skill) => m_Levels[GetTableIndex(skill), GetTableType(skill)];

        private static int GetTableType(Skill skill)
        {
            return skill.SkillName switch
            {
                SkillName.Bushido  => 1,
                SkillName.Ninjitsu => 2,
                _                  => 0
            };
        }

        private static int GetTableIndex(Skill skill)
        {
            var fp = Math.Min(skill.BaseFixedPoint, 1200);

            return (fp - 300) / 100;
        }
    }

}
