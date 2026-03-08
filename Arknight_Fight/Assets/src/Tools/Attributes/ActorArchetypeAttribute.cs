using System;
using Arch.Tools;
using Attributes;
using Core.Core.Actor;
using Core.Core.Actor.InteractiveInterface;

namespace Tools.Attributes
{
    [AttributeUsage(AttributeTargets.Class)]
    public class ActorArchetypeAttribute : BaseAttribute
    {
    }

    public class ActorArchetypeAttributeSystem : AttributeSystem<ActorArchetypeAttribute>
    {
        public override void Process(ActorArchetypeAttribute attribute, Type directType)
        {
            if (directType.IsAbstract)
            {
                ArchLog.LogError($"{directType} cannot be abstract");
                return;
            }

            bool canDamage = typeof(IDamageable).IsAssignableFrom(directType);
            bool canImpact = typeof(IImpactable).IsAssignableFrom(directType);
            if (!canDamage && !canImpact)
            {
                ArchLog.LogError($"{directType} must implement IDamageable or IImpactable");
                return;
            }

            ActorArchetypeCollector.Register(directType);
            ArchLog.LogInfo($"ActorArchetype {directType.Name} registered");
        }
    }
}
