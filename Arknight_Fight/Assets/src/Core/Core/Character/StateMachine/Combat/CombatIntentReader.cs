using Core.Core.EventReceiver;

namespace Core.Core.StateMachine.Combat
{
    internal static class CombatIntentReader
    {
        // Priority matters: counter should override normal attack/block input.
        public static CombatInputIntent Read(WeaponEventDelayHandler weaponAction)
        {
            if (weaponAction.OnPlayerCounterattack.TryTake(out _))
            {
                return CombatInputIntent.BlockAttack;
            }

            if (weaponAction.OnPlayerChargeAttack1.TryTake(out _))
            {
                return CombatInputIntent.HeavyAttack;
            }

            if (weaponAction.OnPlayerAttack1.TryTake(out _))
            {
                return CombatInputIntent.LightAttack;
            }

            if (weaponAction.OnPlayerBlockingOrAim.TryTake(out _))
            {
                return CombatInputIntent.Block;
            }

            if (weaponAction.OnPlayerPrepareAttack1.TryTake(out _))
            {
                return CombatInputIntent.Prepare;
            }

            return CombatInputIntent.None;
        }
    }
}
