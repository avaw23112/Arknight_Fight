using System;
using Arch.Tools;
using Attributes;
using Core.Core.Entity.Enemy.Collector;
using Core.Core.Entity.Enemy;

namespace Core.Core.Tool
{
    [AttributeUsage(AttributeTargets.Class)]
    public class EnemyArchetypeAttribute : BaseAttribute
    {
    }

    public class EnemyArchetypeAttributeSystem : AttributeSystem<EnemyArchetypeAttribute>
    {
        public override void Process(EnemyArchetypeAttribute attribute, Type directType)
        {
            if (directType.IsAbstract)
            {
                ArchLog.LogError($"{directType} 不能是抽象类");
                return;
            }
            if (!typeof(EnemyArchetype).IsAssignableFrom(directType))
            {
                ArchLog.LogError($"{directType} 必须继承 EnemyArchetype");
                return;
            }

            EnemyArchetypeCollector.Register(directType);
            ArchLog.LogInfo($"EnemyArchetype {directType.Name} 已注册");
        }
    }
}
