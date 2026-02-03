using System;
using Arch.Tools;
using Attributes;
using Core.Core.Collector;
using Core.Core.StateMachine.Collector;
using UnityEngine;

namespace Core.Core.Tool
{
    [AttributeUsage(AttributeTargets.Class)]
    public class CharacterAttribute : BaseAttribute
    {
        
    }
    
    public class CharacterAttributeSystem : AttributeSystem<CharacterAttribute>
    {
        public override void Process(CharacterAttribute attribute, Type directType)
        {
            if (directType.IsAbstract)
            {
                ArchLog.LogError($"{directType} 不能是抽象类");
            }
            else
            {
                CharacterCollector.Register(directType);
                ArchLog.LogInfo($"状态机{directType.Name}已经完成注册");
            }
        }
    }
}