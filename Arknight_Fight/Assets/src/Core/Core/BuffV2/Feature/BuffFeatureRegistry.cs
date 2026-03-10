using System.Collections.Generic;

namespace Core.Core.BuffV2.Feature
{
    public sealed class BuffFeatureRegistry : IBuffFeatureRegistry, IBuffFeatureResolver
    {
        private readonly Dictionary<int, IBuffConditionEvaluator> conditions = new Dictionary<int, IBuffConditionEvaluator>(16);
        private readonly Dictionary<int, IBuffValueProvider> valueProviders = new Dictionary<int, IBuffValueProvider>(16);
        private readonly Dictionary<int, IBuffActionExecutor> actions = new Dictionary<int, IBuffActionExecutor>(16);

        public void RegisterCondition(IBuffConditionEvaluator evaluator)
        {
            conditions[evaluator.TypeId] = evaluator;
        }

        public void RegisterValueProvider(IBuffValueProvider provider)
        {
            valueProviders[provider.TypeId] = provider;
        }

        public void RegisterAction(IBuffActionExecutor executor)
        {
            actions[executor.TypeId] = executor;
        }

        public bool TryGetCondition(int typeId, out IBuffConditionEvaluator evaluator)
        {
            return conditions.TryGetValue(typeId, out evaluator);
        }

        public bool TryGetValueProvider(int typeId, out IBuffValueProvider provider)
        {
            return valueProviders.TryGetValue(typeId, out provider);
        }

        public bool TryGetAction(int typeId, out IBuffActionExecutor executor)
        {
            return actions.TryGetValue(typeId, out executor);
        }
    }
}
