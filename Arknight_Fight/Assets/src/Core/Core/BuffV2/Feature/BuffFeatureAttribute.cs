using System;
using Arch.Tools;
using Attributes;

namespace Core.Core.BuffV2.Feature
{
    [AttributeUsage(AttributeTargets.Class)]
    public sealed class BuffFeatureAttribute : BaseAttribute
    {
    }

    public sealed class BuffFeatureAttributeSystem : AttributeSystem<BuffFeatureAttribute>
    {
        public override void Process(BuffFeatureAttribute attribute, Type directType)
        {
            if (directType.IsAbstract)
            {
                ArchLog.LogError($"{directType} 不能是抽象类");
                return;
            }

            if (!typeof(IBuffFeatureModule).IsAssignableFrom(directType))
            {
                ArchLog.LogError($"{directType} 必须实现 IBuffFeatureModule");
                return;
            }

            BuffFeatureCollector.Register(directType);
        }
    }
}
