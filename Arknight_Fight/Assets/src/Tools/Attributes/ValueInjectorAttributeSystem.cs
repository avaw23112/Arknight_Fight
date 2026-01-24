using System;
using Arch.Tools;
using Attributes;
using InjectPipeline;

namespace Tools.Attributes
{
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
                LocalInjectorCollector.Add(Activator.CreateInstance(directType) as LocalInjector);
            }
        }
    }
}