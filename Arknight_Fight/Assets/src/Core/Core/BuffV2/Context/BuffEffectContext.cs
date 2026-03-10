using Arch.Core;

namespace Core.Core.BuffV2.Context
{
    public readonly struct BuffEffectContext
    {
        public readonly Arch.Core.Entity Source;
        public readonly Arch.Core.Entity Target;
        public readonly float BaseDamage;
        public readonly float BasePoiseDamage;
        public readonly bool IsCritical;
        public readonly int EffectTypeId;
        public readonly int SkillId;
        public readonly uint Flags;

        public BuffEffectContext(
            Arch.Core.Entity source,
            Arch.Core.Entity target,
            float baseDamage,
            float basePoiseDamage,
            bool isCritical,
            int effectTypeId,
            int skillId,
            uint flags)
        {
            Source = source;
            Target = target;
            BaseDamage = baseDamage;
            BasePoiseDamage = basePoiseDamage;
            IsCritical = isCritical;
            EffectTypeId = effectTypeId;
            SkillId = skillId;
            Flags = flags;
        }
    }

    public readonly struct BuffEffectResult
    {
        public readonly float FinalDamage;
        public readonly float FinalPoiseDamage;
        public readonly bool IsCancelled;

        public BuffEffectResult(float finalDamage, float finalPoiseDamage, bool isCancelled)
        {
            FinalDamage = finalDamage;
            FinalPoiseDamage = finalPoiseDamage;
            IsCancelled = isCancelled;
        }
    }
}
