using System;
using Arch.Tools;
using Attributes;
using Core.Core.Entity.Enemy.Buff;
using Core.Core.StatModifier.Buff.Collector;

namespace Core.Core.Tool
{
    [AttributeUsage(AttributeTargets.Class)]
    public class BuffAttribute : BaseAttribute
    {
        
    }
    
    public class BuffAttributeSystem : AttributeSystem<BuffAttribute>
    {
        public override void Process(BuffAttribute attribute, Type directType)
        {
            if (typeof(IStatBuffEffect).IsAssignableFrom(directType))
            {
                ArchLog.LogError($"{directType} 实现了 IStatBuffEffect，不能使用 BuffAttribute，请改用 StatBuffEffectAttribute");
                return;
            }

            if (directType.IsAbstract)
            {
                ArchLog.LogError($"{directType} 不能是抽象类");
            }
            else
            {
                BuffCollector.Register(directType);
                ArchLog.LogInfo($"状态机{directType.Name}已经完成注册");
            }
        }
    }
}
