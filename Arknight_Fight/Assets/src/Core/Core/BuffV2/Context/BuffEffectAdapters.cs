using Arch.Core;
using Core.Core.Actor.Event;
using UnityEngine;

namespace Core.Core.BuffV2.Context
{
    public static class BuffEffectAdapters
    {
        public static BuffEffectContext FromHitInfo(
            Arch.Core.Entity source,
            Arch.Core.Entity target,
            in HitInfo hitInfo,
            int effectTypeId = 0,
            int skillId = 0,
            uint flags = 0)
        {
            return new BuffEffectContext(
                source,
                target,
                hitInfo.Damage,
                hitInfo.PoiseDamage,
                hitInfo.IsCritical,
                effectTypeId,
                skillId,
                flags);
        }

        public static HitInfo ToHitInfo(in BuffEffectResult result, bool isCritical)
        {
            return new HitInfo
            {
                Damage = Mathf.RoundToInt(result.FinalDamage),
                PoiseDamage = result.FinalPoiseDamage,
                IsCritical = isCritical
            };
        }
    }
}
