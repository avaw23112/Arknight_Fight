using Arch.Core.Extensions;

namespace Core.Entity
{
    /// <summary>
    /// 闪避判定组件：
    /// - IsDodging: 当前是否处于闪避状态
    /// - CanBeImportedToAttack: 是否允许被攻击系统导入为有效目标
    /// </summary>
    public struct IsDodgeComponent
    {
        public bool IsDodging;
        public bool CanBeImportedToAttack;

        public float DodgeStartTime;
        public float DodgeEndTime;
        public float InvulnerableStartTime;
        public float InvulnerableEndTime;
        public float CooldownEndTime;

        public static IsDodgeComponent Default => new IsDodgeComponent
        {
            IsDodging = false,
            CanBeImportedToAttack = true,
            DodgeStartTime = 0f,
            DodgeEndTime = 0f,
            InvulnerableStartTime = 0f,
            InvulnerableEndTime = 0f,
            CooldownEndTime = 0f
        };
    }

    public static class IsDodgeQueryExtensions
    {
        public static bool IsAttackImportAllowed(this Arch.Core.Entity entity)
        {
            if (!entity.Has<IsDodgeComponent>())
            {
                return true;
            }

            return entity.Get<IsDodgeComponent>().CanBeImportedToAttack;
        }
    }
}
