using System.Collections.Generic;
using Core.Core.BuffV2.Context;
using UnityEngine;

namespace Core.Core.BuffV2.Runtime
{
    public sealed class BuffStatusApplyAggregator
    {
        private readonly IBuffTemplateRepository templateRepository;
        private readonly IBuffRuntimeStore runtimeStore;
        private readonly IBuffTagSetStore tagSetStore;
        private readonly Feature.IBuffFeatureResolver featureResolver;

        public BuffStatusApplyAggregator(
            IBuffTemplateRepository templateRepository,
            IBuffRuntimeStore runtimeStore,
            IBuffTagSetStore tagSetStore,
            Feature.IBuffFeatureResolver featureResolver)
        {
            this.templateRepository = templateRepository;
            this.runtimeStore = runtimeStore;
            this.tagSetStore = tagSetStore;
            this.featureResolver = featureResolver;
        }

        public BuffStatusApplyResult Evaluate(
            in BuffStatusApplyContext context,
            int sourceContainerId,
            int targetContainerId,
            int sourceTagSetId,
            int targetTagSetId)
        {
            float chanceAdd = 0f;
            float chanceMultiply = 1f;
            float durationAdd = 0f;
            float durationMultiply = 1f;
            int stackAdd = 0;
            bool hasDurationClamp = false;
            float maxDurationClamp = 0f;
            bool isCancelled = false;
            bool bypassImmunity = false;

            Accumulate(
                sourceContainerId,
                sourceTagSetId,
                sourceTagSetId,
                targetTagSetId,
                in context,
                ref chanceAdd,
                ref chanceMultiply,
                ref durationAdd,
                ref durationMultiply,
                ref stackAdd,
                ref hasDurationClamp,
                ref maxDurationClamp,
                ref isCancelled,
                ref bypassImmunity);
            Accumulate(
                targetContainerId,
                targetTagSetId,
                sourceTagSetId,
                targetTagSetId,
                in context,
                ref chanceAdd,
                ref chanceMultiply,
                ref durationAdd,
                ref durationMultiply,
                ref stackAdd,
                ref hasDurationClamp,
                ref maxDurationClamp,
                ref isCancelled,
                ref bypassImmunity);

            float finalChance = Mathf.Clamp01((context.BaseChance + chanceAdd) * chanceMultiply);
            float finalDuration = Mathf.Max(0f, (context.BaseDuration + durationAdd) * durationMultiply);
            if (hasDurationClamp)
            {
                finalDuration = Mathf.Min(finalDuration, maxDurationClamp);
            }

            int stackValue = Mathf.Max(1, context.BaseStacks + stackAdd);
            short finalStacks = (short)Mathf.Clamp(stackValue, 1, short.MaxValue);

            bool ignoreImmunity = (context.Flags & BuffStatusApplyFlags.IgnoreImmunity) != 0;
            if (!ignoreImmunity &&
                !bypassImmunity &&
                context.ImmunityTagId > 0 &&
                targetTagSetId > 0 &&
                tagSetStore.HasTag(targetTagSetId, context.ImmunityTagId))
            {
                isCancelled = true;
            }

            bool ignoreChance = (context.Flags & BuffStatusApplyFlags.IgnoreChance) != 0;
            bool passedChance = !isCancelled &&
                (ignoreChance || finalChance >= 1f || context.RollValue01 <= finalChance);

            return new BuffStatusApplyResult(
                finalChance,
                finalDuration,
                finalStacks,
                isCancelled,
                bypassImmunity,
                passedChance,
                false);
        }

        private void Accumulate(
            int containerId,
            int ownerTagSetId,
            int sourceTagSetId,
            int targetTagSetId,
            in BuffStatusApplyContext statusApplyContext,
            ref float chanceAdd,
            ref float chanceMultiply,
            ref float durationAdd,
            ref float durationMultiply,
            ref int stackAdd,
            ref bool hasDurationClamp,
            ref float maxDurationClamp,
            ref bool isCancelled,
            ref bool bypassImmunity)
        {
            if (containerId <= 0)
            {
                return;
            }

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

                StatusModifierDefinition[] modifiers = template.StatusModifiers;
                for (int j = 0; j < modifiers.Length; j++)
                {
                    StatusModifierDefinition modifier = modifiers[j];
                    if (!TryPassCondition(modifier.Condition, instance, ownerTagSetId, sourceTagSetId, targetTagSetId, in statusApplyContext))
                    {
                        continue;
                    }

                    float value = ResolveValue(modifier.ValueProvider, instance, ownerTagSetId, sourceTagSetId, targetTagSetId, in statusApplyContext);
                    switch (modifier.SemanticPoint)
                    {
                        case BuffSemanticPoint.StatusChanceAdd:
                            chanceAdd += value;
                            break;
                        case BuffSemanticPoint.StatusChanceMultiply:
                            chanceMultiply *= 1f + value;
                            break;
                        case BuffSemanticPoint.StatusDurationAdd:
                            durationAdd += value;
                            break;
                        case BuffSemanticPoint.StatusDurationMultiply:
                            durationMultiply *= 1f + value;
                            break;
                        case BuffSemanticPoint.StatusStackAdd:
                            stackAdd += Mathf.RoundToInt(value);
                            break;
                        case BuffSemanticPoint.StatusMaxDurationClamp:
                            if (!hasDurationClamp || value < maxDurationClamp)
                            {
                                hasDurationClamp = true;
                                maxDurationClamp = Mathf.Max(0f, value);
                            }

                            break;
                        case BuffSemanticPoint.StatusCancel:
                            if (value > 0f)
                            {
                                isCancelled = true;
                            }

                            break;
                        case BuffSemanticPoint.StatusBypassImmunity:
                            if (value > 0f)
                            {
                                bypassImmunity = true;
                            }

                            break;
                    }
                }
            }
        }

        private bool TryPassCondition(
            BuffConditionDefinition condition,
            in BuffInstanceState instance,
            int ownerTagSetId,
            int sourceTagSetId,
            int targetTagSetId,
            in BuffStatusApplyContext statusApplyContext)
        {
            if (!featureResolver.TryGetCondition(condition.TypeId, out Feature.IBuffConditionEvaluator evaluator))
            {
                return false;
            }

            var context = new BuffModifierExecutionContext(instance, statusApplyContext, ownerTagSetId, sourceTagSetId, targetTagSetId, tagSetStore);
            return evaluator.Evaluate(in context, in condition);
        }

        private float ResolveValue(
            BuffValueProviderDefinition definition,
            in BuffInstanceState instance,
            int ownerTagSetId,
            int sourceTagSetId,
            int targetTagSetId,
            in BuffStatusApplyContext statusApplyContext)
        {
            if (!featureResolver.TryGetValueProvider(definition.TypeId, out Feature.IBuffValueProvider provider))
            {
                return 0f;
            }

            var context = new BuffModifierExecutionContext(instance, statusApplyContext, ownerTagSetId, sourceTagSetId, targetTagSetId, tagSetStore);
            return provider.Evaluate(in context, in definition);
        }
    }
}
