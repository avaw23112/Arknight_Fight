using System.Collections.Generic;
using Arch.Core;

namespace Core.Core.BuffV2.Runtime
{
    public sealed class BuffAttributeAggregator
    {
        private readonly IBuffTemplateRepository templateRepository;
        private readonly IBuffRuntimeStore runtimeStore;
        private readonly IBuffBaseStatResolver baseStatResolver;

        public BuffAttributeAggregator(
            IBuffTemplateRepository templateRepository,
            IBuffRuntimeStore runtimeStore,
            IBuffBaseStatResolver baseStatResolver)
        {
            this.templateRepository = templateRepository;
            this.runtimeStore = runtimeStore;
            this.baseStatResolver = baseStatResolver;
        }

        public float Evaluate(Arch.Core.Entity owner, int containerId, CombatStatId statId)
        {
            float baseValue = baseStatResolver.Resolve(owner, statId);
            float flatAdd = 0f;
            float percentAdd = 0f;
            float finalMultiply = 1f;
            bool hasOverride = false;
            float overrideValue = 0f;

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

                AttributeModifierDefinition[] modifiers = template.AttributeModifiers;
                for (int j = 0; j < modifiers.Length; j++)
                {
                    AttributeModifierDefinition modifier = modifiers[j];
                    if (modifier.StatId != statId)
                    {
                        continue;
                    }

                    float value = modifier.Value * instance.StackCount;
                    switch (modifier.SemanticPoint)
                    {
                        case BuffSemanticPoint.AttributeFlatAdd:
                            flatAdd += value;
                            break;
                        case BuffSemanticPoint.AttributePercentAdd:
                            percentAdd += value;
                            break;
                        case BuffSemanticPoint.AttributeFinalMultiply:
                            finalMultiply *= 1f + value;
                            break;
                        case BuffSemanticPoint.AttributeOverride:
                            hasOverride = true;
                            overrideValue = value;
                            break;
                    }
                }
            }

            float result = (baseValue + flatAdd) * (1f + percentAdd);
            result *= finalMultiply;

            if (hasOverride)
            {
                result = overrideValue;
            }

            return result;
        }
    }
}
