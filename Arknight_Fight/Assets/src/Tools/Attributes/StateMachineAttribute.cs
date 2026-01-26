using System;
using Arch.Tools;
using Attributes;
using Core.Core.StateMachine.Collector;

namespace Core.Core.Tool
{
    [AttributeUsage(AttributeTargets.Class)]
    public class StateMachineAttribute : BaseAttribute
    {
        
    }
    
    public class StateMachineAttributeSystem : AttributeSystem<StateMachineAttribute>
    {
        public override void Process(StateMachineAttribute attribute, Type directType)
        {
            if (directType.IsAbstract)
            {
                ArchLog.LogError($"{directType} 不能是抽象类");
            }
            else
            {
                StateMachineRegistrar.Register(directType);
                ArchLog.LogInfo($"状态机{directType.Name}已经完成注册");
            }
        }
    }
}
