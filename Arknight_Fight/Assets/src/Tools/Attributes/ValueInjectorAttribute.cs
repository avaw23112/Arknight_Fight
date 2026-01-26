using System;
using Arch.Tools;
using Attributes;
using InjectPipeline;

namespace Tools.Attributes
{
    [AttributeUsage(AttributeTargets.Class)]
    public class ValueInjectorAttribute : BaseAttribute
    {
        
    }
    public class ValueInjectorAttributeSystem : AttributeSystem<ValueInjectorAttribute>
    {
        public override void Process(ValueInjectorAttribute attribute, Type directType)
        {
            if (directType.IsClass || directType.IsAbstract)
            {
                ArchLog.LogError($"{directType} is not struct");
            }
            else
            {
                ArchLog.LogInfo($"注入器{directType.Name}已经完成注册");
                LocalInjectorCollector.Add(Activator.CreateInstance(directType) as LocalInjector);
            }
        }
    }
}