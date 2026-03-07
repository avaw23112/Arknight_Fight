using System;
using Arch.Tools;
using Attributes;
using Core.Core.Entity.Enemy.Buff;
using Core.Core.Entity.Enemy.Collector;
using Core.Core.StatModifier.Buff;

namespace Core.Core.Tool
{
    [AttributeUsage(AttributeTargets.Class)]
    public class StatBuffEffectAttribute : BaseAttribute
    {
    }

    public class StatBuffEffectAttributeSystem : AttributeSystem<StatBuffEffectAttribute>
    {
        public override void Process(StatBuffEffectAttribute attribute, Type directType)
        {
            if (directType.IsAbstract)
            {
                ArchLog.LogError($"{directType} 不能是抽象类");
                return;
            }

            if (!typeof(IStatBuffEffect).IsAssignableFrom(directType))
            {
                ArchLog.LogError($"{directType} 没有实现 IStatBuffEffect，不能使用 StatBuffEffectAttribute");
                return;
            }

            if (typeof(BaseBuff).IsAssignableFrom(directType))
            {
                ArchLog.LogError($"{directType} 不能同时作为 BaseBuff 与 StatBuffEffect，请拆分类型");
                return;
            }

            StatBuffEffectCollector.Register(directType);
            ArchLog.LogInfo($"StatBuffEffect {directType.Name} 已注册");
        }
    }
}
