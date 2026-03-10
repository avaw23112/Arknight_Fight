using Arch;
using Arch.Core;
using Arch.Core.Extensions;
using Core.Core.Entity.Enemy.Component;

namespace Core.Core.BuffV2.Runtime
{
    public interface IBuffBaseStatResolver
    {
        float Resolve(Arch.Core.Entity owner, CombatStatId statId);
    }

    public sealed class BuffBaseStatResolver : IBuffBaseStatResolver
    {
        public float Resolve(Arch.Core.Entity owner, CombatStatId statId)
        {
            if (!owner.isVaild())
            {
                return 0f;
            }

            switch (statId)
            {
                case CombatStatId.MaxHp:
                    if (owner.Has<CombatBaseStatComponent>())
                    {
                        return owner.Get<CombatBaseStatComponent>().MaxHP;
                    }
                    break;
                case CombatStatId.MoveSpeed:
                    if (owner.Has<NavTuningComponent>())
                    {
                        return owner.Get<NavTuningComponent>().MaxSpeed;
                    }
                    break;
            }

            return 0f;
        }
    }
}
