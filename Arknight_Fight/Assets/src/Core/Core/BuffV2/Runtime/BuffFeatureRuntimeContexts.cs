using Arch.Core;
using Core.Core.BuffV2.Context;

namespace Core.Core.BuffV2.Runtime
{
    public enum BuffModifierContextKind : byte
    {
        Event = 1,
        Effect = 2,
        StatusApply = 3
    }

    public readonly struct BuffModifierExecutionContext
    {
        public readonly BuffModifierContextKind ContextKind;
        public readonly BuffInstanceState Instance;
        public readonly BuffEventContext EventContext;
        public readonly BuffEffectContext EffectContext;
        public readonly BuffStatusApplyContext StatusApplyContext;
        public readonly int OwnerTagSetId;
        public readonly int SourceTagSetId;
        public readonly int TargetTagSetId;
        public readonly IBuffTagSetStore TagSetStore;

        public BuffModifierExecutionContext(
            in BuffInstanceState instance,
            in BuffEventContext eventContext,
            int ownerTagSetId,
            int sourceTagSetId,
            int targetTagSetId,
            IBuffTagSetStore tagSetStore)
        {
            ContextKind = BuffModifierContextKind.Event;
            Instance = instance;
            EventContext = eventContext;
            EffectContext = default;
            StatusApplyContext = default;
            OwnerTagSetId = ownerTagSetId;
            SourceTagSetId = sourceTagSetId;
            TargetTagSetId = targetTagSetId;
            TagSetStore = tagSetStore;
        }

        public BuffModifierExecutionContext(
            in BuffInstanceState instance,
            in BuffEffectContext effectContext,
            int ownerTagSetId,
            int sourceTagSetId,
            int targetTagSetId,
            IBuffTagSetStore tagSetStore)
        {
            ContextKind = BuffModifierContextKind.Effect;
            Instance = instance;
            EventContext = default;
            EffectContext = effectContext;
            StatusApplyContext = default;
            OwnerTagSetId = ownerTagSetId;
            SourceTagSetId = sourceTagSetId;
            TargetTagSetId = targetTagSetId;
            TagSetStore = tagSetStore;
        }

        public BuffModifierExecutionContext(
            in BuffInstanceState instance,
            in BuffStatusApplyContext statusApplyContext,
            int ownerTagSetId,
            int sourceTagSetId,
            int targetTagSetId,
            IBuffTagSetStore tagSetStore)
        {
            ContextKind = BuffModifierContextKind.StatusApply;
            Instance = instance;
            EventContext = default;
            EffectContext = default;
            StatusApplyContext = statusApplyContext;
            OwnerTagSetId = ownerTagSetId;
            SourceTagSetId = sourceTagSetId;
            TargetTagSetId = targetTagSetId;
            TagSetStore = tagSetStore;
        }

        public Arch.Core.Entity ResolveSubject(BuffActionTarget subject)
        {
            switch (subject)
            {
                case BuffActionTarget.Source:
                    switch (ContextKind)
                    {
                        case BuffModifierContextKind.Event:
                            return EventContext.Source;
                        case BuffModifierContextKind.Effect:
                            return EffectContext.Source;
                        case BuffModifierContextKind.StatusApply:
                            return StatusApplyContext.Source;
                    }

                    break;
                case BuffActionTarget.Target:
                    switch (ContextKind)
                    {
                        case BuffModifierContextKind.Event:
                            return EventContext.Target;
                        case BuffModifierContextKind.Effect:
                            return EffectContext.Target;
                        case BuffModifierContextKind.StatusApply:
                            return StatusApplyContext.Target;
                    }

                    break;
            }

            return Instance.Owner;
        }

        public int ResolveSubjectTagSetId(BuffActionTarget subject)
        {
            switch (subject)
            {
                case BuffActionTarget.Source:
                    return SourceTagSetId;
                case BuffActionTarget.Target:
                    return TargetTagSetId;
                default:
                    return OwnerTagSetId;
            }
        }

        public bool TryGetContextValue(BuffContextValueKind kind, out float value)
        {
            switch (kind)
            {
                case BuffContextValueKind.EventValue:
                    if (ContextKind == BuffModifierContextKind.Event)
                    {
                        value = EventContext.EventValue;
                        return true;
                    }

                    break;
                case BuffContextValueKind.EffectBaseDamage:
                    if (ContextKind == BuffModifierContextKind.Effect)
                    {
                        value = EffectContext.BaseDamage;
                        return true;
                    }

                    break;
                case BuffContextValueKind.EffectBasePoiseDamage:
                    if (ContextKind == BuffModifierContextKind.Effect)
                    {
                        value = EffectContext.BasePoiseDamage;
                        return true;
                    }

                    break;
                case BuffContextValueKind.StatusBaseChance:
                    if (ContextKind == BuffModifierContextKind.StatusApply)
                    {
                        value = StatusApplyContext.BaseChance;
                        return true;
                    }

                    break;
                case BuffContextValueKind.StatusBaseDuration:
                    if (ContextKind == BuffModifierContextKind.StatusApply)
                    {
                        value = StatusApplyContext.BaseDuration;
                        return true;
                    }

                    break;
                case BuffContextValueKind.StatusBaseStacks:
                    if (ContextKind == BuffModifierContextKind.StatusApply)
                    {
                        value = StatusApplyContext.BaseStacks;
                        return true;
                    }

                    break;
            }

            value = 0f;
            return false;
        }

        public bool IsCritical
        {
            get
            {
                if (ContextKind == BuffModifierContextKind.Effect)
                {
                    return EffectContext.IsCritical;
                }

                return ContextKind == BuffModifierContextKind.Event && EventContext.EventKind == BuffEventKind.OnCrit;
            }
        }
    }

    public readonly struct BuffActionExecutionContext
    {
        public readonly BuffInstanceState Instance;
        public readonly BuffEventContext EventContext;
        public readonly int OwnerTagSetId;
        public readonly IBuffTagSetStore TagSetStore;

        public BuffActionExecutionContext(
            in BuffInstanceState instance,
            in BuffEventContext eventContext,
            int ownerTagSetId,
            IBuffTagSetStore tagSetStore)
        {
            Instance = instance;
            EventContext = eventContext;
            OwnerTagSetId = ownerTagSetId;
            TagSetStore = tagSetStore;
        }
    }
}
