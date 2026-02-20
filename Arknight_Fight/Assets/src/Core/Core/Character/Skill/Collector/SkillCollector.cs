using System;
using Core.Core.Collector;
using Core.Core.Skill;

namespace Core.Core.StatModifier.Skill.Collector
{
    public static class SkillCollector
    {
        private static readonly TypeCollector<SkillToken,  Core.Skill.BaseSkill> collector =
            new TypeCollector<SkillToken,  Core.Skill.BaseSkill>(id => new SkillToken(id));

        /// <summary>注册一个角色类型，需在 Build 前调用。</summary>
        public static void Register(Type characterType)
        {
            collector.Register(characterType);
        }

        public static SkillToken GetToken<T>() where T : Core.Skill.BaseSkill
        {
            return collector.GetToken<T>();
        }

        public static SkillToken GetToken(Type type)
        {
            return collector.GetToken(type);
        }

        public static bool TryGetInstance(SkillToken token, out  Core.Skill.BaseSkill instance)
        {
            return collector.TryGetInstance(token, out instance);
        }

        public static bool TryReturnInstance( Core.Skill.BaseSkill instance)
        {
            return collector.TryReturnInstance(instance);
        }
    }
}