using System;

namespace Core.Core.BuffV2.Runtime
{
    public enum BuffDurationMode : byte
    {
        Infinite = 0,
        Timed = 1
    }

    public enum BuffStackPolicy : byte
    {
        UniqueRefreshDuration = 0,
        AddStacksRefreshDuration = 1,
        Independent = 2
    }

    public readonly struct AttributeModifierDefinition
    {
        public readonly CombatStatId StatId;
        public readonly BuffSemanticPoint SemanticPoint;
        public readonly float Value;

        public AttributeModifierDefinition(CombatStatId statId, BuffSemanticPoint semanticPoint, float value)
        {
            StatId = statId;
            SemanticPoint = semanticPoint;
            Value = value;
        }
    }

    public readonly struct EffectModifierDefinition
    {
        public readonly BuffSemanticPoint SemanticPoint;
        public readonly BuffConditionDefinition Condition;
        public readonly BuffValueProviderDefinition ValueProvider;

        public EffectModifierDefinition(BuffSemanticPoint semanticPoint, float value)
        {
            SemanticPoint = semanticPoint;
            Condition = BuffConditionDefinition.Always;
            ValueProvider = BuffValueProviderDefinition.PerStack(value);
        }

        public EffectModifierDefinition(BuffSemanticPoint semanticPoint, BuffConditionDefinition condition, float value)
        {
            SemanticPoint = semanticPoint;
            Condition = condition;
            ValueProvider = BuffValueProviderDefinition.PerStack(value);
        }

        public EffectModifierDefinition(
            BuffSemanticPoint semanticPoint,
            BuffConditionDefinition condition,
            BuffValueProviderDefinition valueProvider)
        {
            SemanticPoint = semanticPoint;
            Condition = condition;
            ValueProvider = valueProvider;
        }
    }

    public readonly struct StatusModifierDefinition
    {
        public readonly BuffSemanticPoint SemanticPoint;
        public readonly BuffConditionDefinition Condition;
        public readonly BuffValueProviderDefinition ValueProvider;

        public StatusModifierDefinition(BuffSemanticPoint semanticPoint, float value)
        {
            SemanticPoint = semanticPoint;
            Condition = BuffConditionDefinition.Always;
            ValueProvider = BuffValueProviderDefinition.PerStack(value);
        }

        public StatusModifierDefinition(BuffSemanticPoint semanticPoint, BuffConditionDefinition condition, float value)
        {
            SemanticPoint = semanticPoint;
            Condition = condition;
            ValueProvider = BuffValueProviderDefinition.PerStack(value);
        }

        public StatusModifierDefinition(
            BuffSemanticPoint semanticPoint,
            BuffConditionDefinition condition,
            BuffValueProviderDefinition valueProvider)
        {
            SemanticPoint = semanticPoint;
            Condition = condition;
            ValueProvider = valueProvider;
        }
    }

    public readonly struct BuffValueProviderDefinition
    {
        public readonly int TypeId;
        public readonly BuffActionTarget Subject;
        public readonly int IntValue;
        public readonly float FloatValue;

        public static BuffValueProviderDefinition Constant(float value)
        {
            return new BuffValueProviderDefinition(0, BuffActionTarget.Owner, 0, value);
        }

        public static BuffValueProviderDefinition PerStack(float value)
        {
            return new BuffValueProviderDefinition(1, BuffActionTarget.Owner, 0, value);
        }

        public static BuffValueProviderDefinition ContextScale(BuffContextValueKind kind, float scale)
        {
            return new BuffValueProviderDefinition(2, BuffActionTarget.Owner, (int)kind, scale);
        }

        public BuffValueProviderDefinition(int typeId, BuffActionTarget subject, int intValue, float floatValue)
        {
            TypeId = typeId;
            Subject = subject;
            IntValue = intValue;
            FloatValue = floatValue;
        }
    }

    public readonly struct BuffConditionDefinition
    {
        public readonly int TypeId;
        public readonly BuffActionTarget Subject;
        public readonly int IntValue;
        public readonly float FloatValue;

        public static BuffConditionDefinition Always => new BuffConditionDefinition(0, BuffActionTarget.Owner, 0, 0f);

        public BuffConditionDefinition(int typeId, BuffActionTarget subject, int intValue, float floatValue)
        {
            TypeId = typeId;
            Subject = subject;
            IntValue = intValue;
            FloatValue = floatValue;
        }
    }

    public readonly struct BuffActionDefinition
    {
        public readonly int TypeId;
        public readonly BuffActionTarget Target;
        public readonly BuffTemplateId TemplateId;
        public readonly short StackDelta;
        public readonly float DurationOverride;
        public readonly int IntValue;
        public readonly float FloatValue;

        public BuffActionDefinition(
            int typeId,
            BuffActionTarget target,
            BuffTemplateId templateId,
            short stackDelta,
            float durationOverride,
            int intValue,
            float floatValue)
        {
            TypeId = typeId;
            Target = target;
            TemplateId = templateId;
            StackDelta = stackDelta;
            DurationOverride = durationOverride;
            IntValue = intValue;
            FloatValue = floatValue;
        }
    }

    public readonly struct TriggerDefinition
    {
        public readonly BuffEventKind EventKind;
        public readonly BuffConditionDefinition Condition;
        public readonly BuffActionDefinition Action;

        public TriggerDefinition(BuffEventKind eventKind, BuffConditionDefinition condition, BuffActionDefinition action)
        {
            EventKind = eventKind;
            Condition = condition;
            Action = action;
        }
    }

    public readonly struct PeriodicDefinition
    {
        public readonly float Interval;
        public readonly BuffConditionDefinition Condition;
        public readonly BuffActionDefinition Action;

        public PeriodicDefinition(float interval, BuffConditionDefinition condition, BuffActionDefinition action)
        {
            Interval = interval;
            Condition = condition;
            Action = action;
        }
    }

    public sealed class BuffTemplate
    {
        public BuffTemplateId Id;
        public string Name = string.Empty;
        public BuffKind Kind = BuffKind.Attribute;
        public BuffDurationMode DurationMode = BuffDurationMode.Timed;
        public float DefaultDuration = 1f;
        public short MaxStacks = 1;
        public BuffStackPolicy StackPolicy = BuffStackPolicy.UniqueRefreshDuration;
        public int[] GrantedTags = Array.Empty<int>();
        public AttributeModifierDefinition[] AttributeModifiers = Array.Empty<AttributeModifierDefinition>();
        public EffectModifierDefinition[] EffectModifiers = Array.Empty<EffectModifierDefinition>();
        public StatusModifierDefinition[] StatusModifiers = Array.Empty<StatusModifierDefinition>();
        public TriggerDefinition[] Triggers = Array.Empty<TriggerDefinition>();
        public PeriodicDefinition[] Periodics = Array.Empty<PeriodicDefinition>();
    }
}
