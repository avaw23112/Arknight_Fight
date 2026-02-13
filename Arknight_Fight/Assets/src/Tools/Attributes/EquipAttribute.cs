using System;
using Arch.Tools;
using Attributes;
using Core.Core.StatModifier.Equip.Collector;

namespace Core.Core.Tool
{
    [AttributeUsage(AttributeTargets.Class)]
    public class EquipAttribute : BaseAttribute
    {
        
    }
    
    public class EquipAttributeSystem : AttributeSystem<EquipAttribute>
    {
        public override void Process(EquipAttribute attribute, Type directType)
        {
            if (directType.IsAbstract)
            {
                ArchLog.LogError($"{directType} 不能是抽象类");
            }
            else
            {
                EquipCollector.Register(directType);
                ArchLog.LogInfo($"状态机{directType.Name}已经完成注册");
            }
        }
    }
}