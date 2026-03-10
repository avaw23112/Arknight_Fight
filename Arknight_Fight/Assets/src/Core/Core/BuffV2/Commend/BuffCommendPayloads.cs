using Arch.Core;
using Core.Core.BuffV2.Context;

namespace Core.Core.BuffV2.Commend
{
    public struct BuffApplyPayload
    {
        public Arch.Core.Entity source;
        public BuffTemplateId templateId;
        public short stackDelta;
        public float durationOverride;
    }

    public struct BuffRemovePayload
    {
        public BuffInstanceId instanceId;
        public BuffRemoveReason reason;
    }

    public struct BuffEventPayload
    {
        public BuffEventKind eventKind;
        public Arch.Core.Entity source;
        public Arch.Core.Entity target;
        public BuffTemplateId relatedBuffTemplateId;
        public BuffInstanceId relatedBuffInstanceId;
        public float eventValue;
        public int eventIntValue;
        public uint chainDepth;

        public readonly BuffEventContext ToContext(Arch.Core.Entity owner)
        {
            return new BuffEventContext(
                eventKind,
                owner,
                source,
                target,
                relatedBuffTemplateId,
                relatedBuffInstanceId,
                eventValue,
                eventIntValue,
                chainDepth);
        }
    }
}
