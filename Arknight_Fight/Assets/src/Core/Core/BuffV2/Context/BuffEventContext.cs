using Arch.Core;

namespace Core.Core.BuffV2.Context
{
    public readonly struct BuffEventContext
    {
        public readonly BuffEventKind EventKind;
        public readonly Arch.Core.Entity Owner;
        public readonly Arch.Core.Entity Source;
        public readonly Arch.Core.Entity Target;
        public readonly BuffTemplateId RelatedBuffTemplateId;
        public readonly BuffInstanceId RelatedBuffInstanceId;
        public readonly float EventValue;
        public readonly int EventIntValue;
        public readonly uint ChainDepth;

        public BuffEventContext(
            BuffEventKind eventKind,
            Arch.Core.Entity owner,
            Arch.Core.Entity source,
            Arch.Core.Entity target,
            BuffTemplateId relatedBuffTemplateId,
            BuffInstanceId relatedBuffInstanceId,
            float eventValue,
            int eventIntValue,
            uint chainDepth)
        {
            EventKind = eventKind;
            Owner = owner;
            Source = source;
            Target = target;
            RelatedBuffTemplateId = relatedBuffTemplateId;
            RelatedBuffInstanceId = relatedBuffInstanceId;
            EventValue = eventValue;
            EventIntValue = eventIntValue;
            ChainDepth = chainDepth;
        }
    }
}
