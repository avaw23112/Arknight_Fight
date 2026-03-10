using System.Collections.Generic;
using Core.Core.BuffV2.Context;
using Core.Core.BuffV2.Feature;

namespace Core.Core.BuffV2.Runtime
{
    public sealed class BuffEventRouter
    {
        private readonly IBuffTemplateRepository templateRepository;
        private readonly IBuffRuntimeStore runtimeStore;
        private readonly IBuffTagSetStore tagSetStore;
        private readonly IBuffFeatureResolver featureResolver;

        public BuffEventRouter(
            IBuffTemplateRepository templateRepository,
            IBuffRuntimeStore runtimeStore,
            IBuffTagSetStore tagSetStore,
            IBuffFeatureResolver featureResolver)
        {
            this.templateRepository = templateRepository;
            this.runtimeStore = runtimeStore;
            this.tagSetStore = tagSetStore;
            this.featureResolver = featureResolver;
        }

        public void Route(
            int containerId,
            int ownerTagSetId,
            int sourceTagSetId,
            int targetTagSetId,
            in BuffEventContext eventContext,
            BuffDeferredCommandBuffer commandBuffer)
        {
            IReadOnlyList<BuffInstanceState> instances = runtimeStore.GetInstances(containerId);
            for (int i = 0; i < instances.Count; i++)
            {
                BuffInstanceState instance = instances[i];
                if ((instance.Flags & BuffStateFlags.Active) == 0)
                {
                    continue;
                }

                if (!templateRepository.TryGet(instance.TemplateId, out BuffTemplate template))
                {
                    continue;
                }

                TriggerDefinition[] triggers = template.Triggers;
                for (int j = 0; j < triggers.Length; j++)
                {
                    TriggerDefinition trigger = triggers[j];
                    if (trigger.EventKind != eventContext.EventKind)
                    {
                        continue;
                    }

                    if (!TryPassCondition(trigger.Condition, instance, in eventContext, ownerTagSetId, sourceTagSetId, targetTagSetId))
                    {
                        continue;
                    }

                    if (!featureResolver.TryGetAction(trigger.Action.TypeId, out IBuffActionExecutor executor))
                    {
                        continue;
                    }

                    var actionContext = new BuffActionExecutionContext(instance, eventContext, ownerTagSetId, tagSetStore);
                    executor.Execute(in actionContext, in trigger.Action, commandBuffer);
                }
            }
        }

        private bool TryPassCondition(
            BuffConditionDefinition condition,
            in BuffInstanceState instance,
            in BuffEventContext eventContext,
            int ownerTagSetId,
            int sourceTagSetId,
            int targetTagSetId)
        {
            if (!featureResolver.TryGetCondition(condition.TypeId, out IBuffConditionEvaluator evaluator))
            {
                return false;
            }

            var conditionContext = new BuffModifierExecutionContext(instance, eventContext, ownerTagSetId, sourceTagSetId, targetTagSetId, tagSetStore);
            return evaluator.Evaluate(in conditionContext, in condition);
        }
    }
}
