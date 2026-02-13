using System;
using Arch.Tools;
using Attributes;
using Core.Core.Entity.Boss;
using Core.Core.Entity.Boss.Collector;

namespace Core.Core.Tool
{
    [AttributeUsage(AttributeTargets.Class)]
    public class BossArchetypeAttribute : BaseAttribute
    {
    }

    public class BossArchetypeAttributeSystem : AttributeSystem<BossArchetypeAttribute>
    {
        public override void Process(BossArchetypeAttribute attribute, Type directType)
        {
            if (directType.IsAbstract)
            {
                ArchLog.LogError($"{directType} 不能是抽象类");
                return;
            }
            if (!typeof(BossArchetype).IsAssignableFrom(directType))
            {
                ArchLog.LogError($"{directType} 必须继承 BossArchetype");
                return;
            }

            BossArchetypeCollector.Register(directType);
            ArchLog.LogInfo($"BossArchetype {directType.Name} 已注册");
        }
    }
}
