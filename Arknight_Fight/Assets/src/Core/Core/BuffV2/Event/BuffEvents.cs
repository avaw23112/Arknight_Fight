using Arch.Core;
using Core.Core.BuffV2.Context;

namespace Core.Core.BuffV2.Event
{
    public readonly struct LocalBuffApplyRequest
    {
        public readonly Arch.Core.Entity Owner;
        public readonly Arch.Core.Entity Source;
        public readonly BuffTemplateId TemplateId;
        public readonly short StackDelta;
        public readonly float DurationOverride;

        public LocalBuffApplyRequest(Arch.Core.Entity owner, Arch.Core.Entity source, BuffTemplateId templateId, short stackDelta = 1, float durationOverride = -1f)
        {
            Owner = owner;
            Source = source;
            TemplateId = templateId;
            StackDelta = stackDelta;
            DurationOverride = durationOverride;
        }
    }

    public readonly struct LocalBuffRemoveRequest
    {
        public readonly Arch.Core.Entity Owner;
        public readonly BuffInstanceId InstanceId;
        public readonly BuffRemoveReason Reason;

        public LocalBuffRemoveRequest(Arch.Core.Entity owner, BuffInstanceId instanceId, BuffRemoveReason reason)
        {
            Owner = owner;
            InstanceId = instanceId;
            Reason = reason;
        }
    }

    public readonly struct LocalBuffAddedEvent
    {
        public readonly Runtime.BuffInstanceState Instance;

        public LocalBuffAddedEvent(Runtime.BuffInstanceState instance)
        {
            Instance = instance;
        }
    }

    public readonly struct LocalBuffRemovedEvent
    {
        public readonly Runtime.BuffInstanceState Instance;
        public readonly BuffRemoveReason Reason;

        public LocalBuffRemovedEvent(Runtime.BuffInstanceState instance, BuffRemoveReason reason)
        {
            Instance = instance;
            Reason = reason;
        }
    }

    public readonly struct LocalBuffStackChangedEvent
    {
        public readonly Runtime.BuffInstanceState Instance;

        public LocalBuffStackChangedEvent(Runtime.BuffInstanceState instance)
        {
            Instance = instance;
        }
    }

    public readonly struct LocalBuffEventRequest
    {
        public readonly BuffEventContext Context;

        public LocalBuffEventRequest(BuffEventContext context)
        {
            Context = context;
        }
    }

    public readonly struct LocalBuffEffectResolvedEvent
    {
        public readonly BuffEffectContext Context;
        public readonly BuffEffectResult Result;

        public LocalBuffEffectResolvedEvent(BuffEffectContext context, BuffEffectResult result)
        {
            Context = context;
            Result = result;
        }
    }

    public readonly struct LocalBuffStatusApplyResolvedEvent
    {
        public readonly BuffStatusApplyContext Context;
        public readonly BuffStatusApplyResult Result;

        public LocalBuffStatusApplyResolvedEvent(BuffStatusApplyContext context, BuffStatusApplyResult result)
        {
            Context = context;
            Result = result;
        }
    }
}
