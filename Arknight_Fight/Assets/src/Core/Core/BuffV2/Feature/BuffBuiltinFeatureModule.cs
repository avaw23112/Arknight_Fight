using Arch;
using Arch.Core.Extensions;
using Core.Core.BuffV2;
using Core.Core.BuffV2.Component;
using Core.Core.BuffV2.Context;
using Core.Core.BuffV2.Event;
using Core.Core.BuffV2.Runtime;

namespace Core.Core.BuffV2.Feature
{
    public static class BuffBuiltInTypeIds
    {
        public const int AlwaysCondition = 0;
        public const int SubjectHasTagCondition = 1;
        public const int ContextValueAtLeastCondition = 2;
        public const int CriticalCondition = 3;

        public const int ConstantValueProvider = 0;
        public const int PerStackValueProvider = 1;
        public const int ContextValueScaleProvider = 2;

        public const int ApplyBuffAction = 1;
        public const int RemoveSelfAction = 2;

        public const int OwnerHasTagCondition = SubjectHasTagCondition;
        public const int EventValueAtLeastCondition = ContextValueAtLeastCondition;
    }

    [BuffFeature]
    public sealed class BuffBuiltinFeatureModule : IBuffFeatureModule
    {
        public void Register(IBuffFeatureRegistry registry)
        {
            registry.RegisterCondition(new AlwaysConditionEvaluator());
            registry.RegisterCondition(new SubjectHasTagConditionEvaluator());
            registry.RegisterCondition(new ContextValueAtLeastConditionEvaluator());
            registry.RegisterCondition(new CriticalConditionEvaluator());

            registry.RegisterValueProvider(new ConstantValueProvider());
            registry.RegisterValueProvider(new PerStackValueProvider());
            registry.RegisterValueProvider(new ContextValueScaleProvider());

            registry.RegisterAction(new ApplyBuffActionExecutor());
            registry.RegisterAction(new RemoveSelfActionExecutor());
        }
    }

    internal sealed class AlwaysConditionEvaluator : IBuffConditionEvaluator
    {
        public int TypeId => BuffBuiltInTypeIds.AlwaysCondition;

        public bool Evaluate(in BuffModifierExecutionContext context, in BuffConditionDefinition condition)
        {
            return true;
        }
    }

    internal sealed class SubjectHasTagConditionEvaluator : IBuffConditionEvaluator
    {
        public int TypeId => BuffBuiltInTypeIds.SubjectHasTagCondition;

        public bool Evaluate(in BuffModifierExecutionContext context, in BuffConditionDefinition condition)
        {
            int tagSetId = context.ResolveSubjectTagSetId(condition.Subject);
            return tagSetId > 0 && context.TagSetStore.HasTag(tagSetId, condition.IntValue);
        }
    }

    internal sealed class ContextValueAtLeastConditionEvaluator : IBuffConditionEvaluator
    {
        public int TypeId => BuffBuiltInTypeIds.ContextValueAtLeastCondition;

        public bool Evaluate(in BuffModifierExecutionContext context, in BuffConditionDefinition condition)
        {
            BuffContextValueKind kind = condition.IntValue == 0
                ? BuffContextValueKind.EventValue
                : (BuffContextValueKind)condition.IntValue;
            return context.TryGetContextValue(kind, out float value) && value >= condition.FloatValue;
        }
    }

    internal sealed class CriticalConditionEvaluator : IBuffConditionEvaluator
    {
        public int TypeId => BuffBuiltInTypeIds.CriticalCondition;

        public bool Evaluate(in BuffModifierExecutionContext context, in BuffConditionDefinition condition)
        {
            return context.IsCritical;
        }
    }

    internal sealed class ConstantValueProvider : IBuffValueProvider
    {
        public int TypeId => BuffBuiltInTypeIds.ConstantValueProvider;

        public float Evaluate(in BuffModifierExecutionContext context, in BuffValueProviderDefinition definition)
        {
            return definition.FloatValue;
        }
    }

    internal sealed class PerStackValueProvider : IBuffValueProvider
    {
        public int TypeId => BuffBuiltInTypeIds.PerStackValueProvider;

        public float Evaluate(in BuffModifierExecutionContext context, in BuffValueProviderDefinition definition)
        {
            return definition.FloatValue * context.Instance.StackCount;
        }
    }

    internal sealed class ContextValueScaleProvider : IBuffValueProvider
    {
        public int TypeId => BuffBuiltInTypeIds.ContextValueScaleProvider;

        public float Evaluate(in BuffModifierExecutionContext context, in BuffValueProviderDefinition definition)
        {
            BuffContextValueKind kind = (BuffContextValueKind)definition.IntValue;
            return context.TryGetContextValue(kind, out float value)
                ? value * definition.FloatValue
                : 0f;
        }
    }

    internal sealed class ApplyBuffActionExecutor : IBuffActionExecutor
    {
        public int TypeId => BuffBuiltInTypeIds.ApplyBuffAction;

        public void Execute(in BuffActionExecutionContext context, in BuffActionDefinition action, BuffDeferredCommandBuffer commandBuffer)
        {
            Arch.Core.Entity target = ResolveTarget(action.Target, in context);
            if (!target.isVaild() || !action.TemplateId.IsValid)
            {
                return;
            }

            commandBuffer.Enqueue(new LocalBuffApplyRequest(
                target,
                context.Instance.Source.isVaild() ? context.Instance.Source : context.EventContext.Source,
                action.TemplateId,
                action.StackDelta <= 0 ? (short)1 : action.StackDelta,
                action.DurationOverride));
        }

        private static Arch.Core.Entity ResolveTarget(BuffActionTarget target, in BuffActionExecutionContext context)
        {
            switch (target)
            {
                case BuffActionTarget.Source:
                    return context.EventContext.Source;
                case BuffActionTarget.Target:
                    return context.EventContext.Target;
                default:
                    return context.Instance.Owner;
            }
        }
    }

    internal sealed class RemoveSelfActionExecutor : IBuffActionExecutor
    {
        public int TypeId => BuffBuiltInTypeIds.RemoveSelfAction;

        public void Execute(in BuffActionExecutionContext context, in BuffActionDefinition action, BuffDeferredCommandBuffer commandBuffer)
        {
            commandBuffer.Enqueue(new LocalBuffRemoveRequest(context.Instance.Owner, context.Instance.InstanceId, BuffRemoveReason.Manual));
        }
    }
}
