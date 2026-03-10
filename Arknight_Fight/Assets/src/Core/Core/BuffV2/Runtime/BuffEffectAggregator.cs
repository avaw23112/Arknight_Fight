using System.Collections.Generic;
using Core.Core.BuffV2.Context;
using UnityEngine;

namespace Core.Core.BuffV2.Runtime
{
    public sealed class BuffEffectAggregator
    {
        private readonly IBuffTemplateRepository templateRepository;
        private readonly IBuffRuntimeStore runtimeStore;
        private readonly IBuffTagSetStore tagSetStore;
        private readonly Feature.IBuffFeatureResolver featureResolver;

        public BuffEffectAggregator(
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

        public BuffEffectResult Evaluate(
            in BuffEffectContext context,
            int sourceContainerId,
            int sourceTagSetId,
            int targetContainerId,
            int targetTagSetId)
        {
            float damageFlatAdd = 0f;
            float damagePercentAdd = 0f;
            float damageFinalMultiply = 1f;
            bool hasDamageOverride = false;
            float damageOverride = 0f;

            float poiseFlatAdd = 0f;
            float poisePercentAdd = 0f;
            float poiseFinalMultiply = 1f;
            bool hasPoiseOverride = false;
            float poiseOverride = 0f;

            bool isCancelled = false;

            Accumulate(
                sourceContainerId,
                sourceTagSetId,
                sourceTagSetId,
                targetTagSetId,
                in context,
                ref damageFlatAdd,
                ref damagePercentAdd,
                ref damageFinalMultiply,
                ref hasDamageOverride,
                ref damageOverride,
                ref poiseFlatAdd,
                ref poisePercentAdd,
                ref poiseFinalMultiply,
                ref hasPoiseOverride,
                ref poiseOverride,
                ref isCancelled);
            Accumulate(
                targetContainerId,
                targetTagSetId,
                sourceTagSetId,
                targetTagSetId,
                in context,
                ref damageFlatAdd,
                ref damagePercentAdd,
                ref damageFinalMultiply,
                ref hasDamageOverride,
                ref damageOverride,
                ref poiseFlatAdd,
                ref poisePercentAdd,
                ref poiseFinalMultiply,
                ref hasPoiseOverride,
                ref poiseOverride,
                ref isCancelled);

            if (isCancelled)
            {
                return new BuffEffectResult(0f, 0f, true);
            }

            float finalDamage = (context.BaseDamage + damageFlatAdd) * (1f + damagePercentAdd);
            finalDamage *= damageFinalMultiply;
            if (hasDamageOverride)
            {
                finalDamage = damageOverride;
            }

            float finalPoiseDamage = (context.BasePoiseDamage + poiseFlatAdd) * (1f + poisePercentAdd);
            finalPoiseDamage *= poiseFinalMultiply;
            if (hasPoiseOverride)
            {
                finalPoiseDamage = poiseOverride;
            }

            finalDamage = Mathf.Max(0f, finalDamage);
            finalPoiseDamage = Mathf.Max(0f, finalPoiseDamage);

            return new BuffEffectResult(finalDamage, finalPoiseDamage, false);
        }

        private void Accumulate(
            int containerId,
            int ownerTagSetId,
            int sourceTagSetId,
            int targetTagSetId,
            in BuffEffectContext effectContext,
            ref float damageFlatAdd,
            ref float damagePercentAdd,
            ref float damageFinalMultiply,
            ref bool hasDamageOverride,
            ref float damageOverride,
            ref float poiseFlatAdd,
            ref float poisePercentAdd,
            ref float poiseFinalMultiply,
            ref bool hasPoiseOverride,
            ref float poiseOverride,
            ref bool isCancelled)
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

                EffectModifierDefinition[] modifiers = template.EffectModifiers;
                for (int j = 0; j < modifiers.Length; j++)
                {
                    EffectModifierDefinition modifier = modifiers[j];
                    if (!TryPassCondition(modifier.Condition, instance, ownerTagSetId, sourceTagSetId, targetTagSetId, in effectContext))
                    {
                        continue;
                    }

                    float value = ResolveValue(modifier.ValueProvider, instance, ownerTagSetId, sourceTagSetId, targetTagSetId, in effectContext);
                    switch (modifier.SemanticPoint)
                    {
                        case BuffSemanticPoint.EffectDamageFlatAdd:
                            damageFlatAdd += value;
                            break;
                        case BuffSemanticPoint.EffectDamagePercentAdd:
                            damagePercentAdd += value;
                            break;
                        case BuffSemanticPoint.EffectDamageFinalMultiply:
                            damageFinalMultiply *= 1f + value;
                            break;
                        case BuffSemanticPoint.EffectDamageOverride:
                            hasDamageOverride = true;
                            damageOverride = value;
                            break;
                        case BuffSemanticPoint.EffectPoiseFlatAdd:
                            poiseFlatAdd += value;
                            break;
                        case BuffSemanticPoint.EffectPoisePercentAdd:
                            poisePercentAdd += value;
                            break;
                        case BuffSemanticPoint.EffectPoiseFinalMultiply:
                            poiseFinalMultiply *= 1f + value;
                            break;
                        case BuffSemanticPoint.EffectPoiseOverride:
                            hasPoiseOverride = true;
                            poiseOverride = value;
                            break;
                        case BuffSemanticPoint.EffectCancel:
                            if (value > 0f)
                            {
                                isCancelled = true;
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
            in BuffEffectContext effectContext)
        {
            if (!featureResolver.TryGetCondition(condition.TypeId, out Feature.IBuffConditionEvaluator evaluator))
            {
                return false;
            }

            var context = new BuffModifierExecutionContext(instance, effectContext, ownerTagSetId, sourceTagSetId, targetTagSetId, tagSetStore);
            return evaluator.Evaluate(in context, in condition);
        }

        private float ResolveValue(
            BuffValueProviderDefinition definition,
            in BuffInstanceState instance,
            int ownerTagSetId,
            int sourceTagSetId,
            int targetTagSetId,
            in BuffEffectContext effectContext)
        {
            if (!featureResolver.TryGetValueProvider(definition.TypeId, out Feature.IBuffValueProvider provider))
            {
                return 0f;
            }

            var context = new BuffModifierExecutionContext(instance, effectContext, ownerTagSetId, sourceTagSetId, targetTagSetId, tagSetStore);
            return provider.Evaluate(in context, in definition);
        }
    }
}
