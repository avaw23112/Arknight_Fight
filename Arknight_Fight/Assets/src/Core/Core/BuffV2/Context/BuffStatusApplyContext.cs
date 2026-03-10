using Arch.Core;

namespace Core.Core.BuffV2.Context
{
    public readonly struct BuffStatusApplyContext
    {
        public readonly Arch.Core.Entity Source;
        public readonly Arch.Core.Entity Target;
        public readonly BuffTemplateId TemplateId;
        public readonly float BaseChance;
        public readonly float BaseDuration;
        public readonly short BaseStacks;
        public readonly int StatusTypeId;
        public readonly int SkillId;
        public readonly int ImmunityTagId;
        public readonly float RollValue01;
        public readonly BuffStatusApplyFlags Flags;

        public BuffStatusApplyContext(
            Arch.Core.Entity source,
            Arch.Core.Entity target,
            BuffTemplateId templateId,
            float baseChance,
            float baseDuration,
            short baseStacks,
            int statusTypeId,
            int skillId,
            int immunityTagId,
            float rollValue01,
            BuffStatusApplyFlags flags)
        {
            Source = source;
            Target = target;
            TemplateId = templateId;
            BaseChance = baseChance;
            BaseDuration = baseDuration;
            BaseStacks = baseStacks;
            StatusTypeId = statusTypeId;
            SkillId = skillId;
            ImmunityTagId = immunityTagId;
            RollValue01 = rollValue01;
            Flags = flags;
        }
    }

    public readonly struct BuffStatusApplyResult
    {
        public readonly float FinalChance;
        public readonly float FinalDuration;
        public readonly short FinalStacks;
        public readonly bool IsCancelled;
        public readonly bool BypassImmunity;
        public readonly bool PassedChance;
        public readonly bool Applied;

        public BuffStatusApplyResult(
            float finalChance,
            float finalDuration,
            short finalStacks,
            bool isCancelled,
            bool bypassImmunity,
            bool passedChance,
            bool applied)
        {
            FinalChance = finalChance;
            FinalDuration = finalDuration;
            FinalStacks = finalStacks;
            IsCancelled = isCancelled;
            BypassImmunity = bypassImmunity;
            PassedChance = passedChance;
            Applied = applied;
        }
    }
}
