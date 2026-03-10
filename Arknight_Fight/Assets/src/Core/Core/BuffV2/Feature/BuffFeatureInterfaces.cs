using Core.Core.BuffV2.Context;
using Core.Core.BuffV2.Runtime;

namespace Core.Core.BuffV2.Feature
{
    public interface IBuffFeatureModule
    {
        void Register(IBuffFeatureRegistry registry);
    }

    public interface IBuffFeatureRegistry
    {
        void RegisterCondition(IBuffConditionEvaluator evaluator);
        void RegisterValueProvider(IBuffValueProvider provider);
        void RegisterAction(IBuffActionExecutor executor);
    }

    public interface IBuffFeatureResolver
    {
        bool TryGetCondition(int typeId, out IBuffConditionEvaluator evaluator);
        bool TryGetValueProvider(int typeId, out IBuffValueProvider provider);
        bool TryGetAction(int typeId, out IBuffActionExecutor executor);
    }

    public interface IBuffConditionEvaluator
    {
        int TypeId { get; }
        bool Evaluate(in BuffModifierExecutionContext context, in BuffConditionDefinition condition);
    }

    public interface IBuffValueProvider
    {
        int TypeId { get; }
        float Evaluate(in BuffModifierExecutionContext context, in BuffValueProviderDefinition definition);
    }

    public interface IBuffActionExecutor
    {
        int TypeId { get; }
        void Execute(in BuffActionExecutionContext context, in BuffActionDefinition action, BuffDeferredCommandBuffer commandBuffer);
    }
}
