using System.Collections.Generic;
using Core.Core.BuffV2.Context;
using Core.Core.BuffV2.Feature;
using System;

namespace Core.Core.BuffV2.Runtime
{
    public sealed class BuffPeriodicScheduler
    {
        private readonly IBuffTemplateRepository templateRepository;
        private readonly IBuffRuntimeStore runtimeStore;
        private readonly IBuffTagSetStore tagSetStore;
        private readonly IBuffFeatureResolver featureResolver;
        private readonly BuffPeriodicStateStore periodicStateStore;
        private readonly Func<Arch.Core.Entity, int> tagSetResolver;

        public BuffPeriodicScheduler(
            IBuffTemplateRepository templateRepository,
            IBuffRuntimeStore runtimeStore,
            IBuffTagSetStore tagSetStore,
            IBuffFeatureResolver featureResolver,
            BuffPeriodicStateStore periodicStateStore,
            Func<Arch.Core.Entity, int> tagSetResolver)
        {
            this.templateRepository = templateRepository;
            this.runtimeStore = runtimeStore;
            this.tagSetStore = tagSetStore;
            this.featureResolver = featureResolver;
            this.periodicStateStore = periodicStateStore;
            this.tagSetResolver = tagSetResolver;
        }

        public void Tick(int containerId, int ownerTagSetId, float now, BuffDeferredCommandBuffer commandBuffer)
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

                if (template.Periodics.Length == 0 || !periodicStateStore.TryGet(instance.InstanceId, out float[] nextTimes))
                {
                    continue;
                }

                var periodicEvent = new BuffEventContext(
                    BuffEventKind.OnPeriodic,
                    instance.Owner,
                    instance.Source,
                    instance.Owner,
                    instance.TemplateId,
                    instance.InstanceId,
                    0f,
                    0,
                    0);

                for (int j = 0; j < template.Periodics.Length; j++)
                {
                    PeriodicDefinition periodic = template.Periodics[j];
                    if (j >= nextTimes.Length || now < nextTimes[j])
                    {
                        continue;
                    }

                    int sourceTagSetId = tagSetResolver != null ? tagSetResolver(instance.Source) : 0;
                    if (!TryPassCondition(periodic.Condition, instance, in periodicEvent, ownerTagSetId, sourceTagSetId, ownerTagSetId))
                    {
                        AdvanceNextTime(nextTimes, j, periodic.Interval, now);
                        continue;
                    }

                    if (featureResolver.TryGetAction(periodic.Action.TypeId, out IBuffActionExecutor executor))
                    {
                        var actionContext = new BuffActionExecutionContext(instance, periodicEvent, ownerTagSetId, tagSetStore);
                        executor.Execute(in actionContext, in periodic.Action, commandBuffer);
                    }

                    AdvanceNextTime(nextTimes, j, periodic.Interval, now);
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

        private static void AdvanceNextTime(float[] nextTimes, int index, float interval, float now)
        {
            float safeInterval = interval <= 0f ? 0.01f : interval;
            float next = nextTimes[index];
            while (next <= now)
            {
                next += safeInterval;
            }

            nextTimes[index] = next;
        }
    }
}
