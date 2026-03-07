namespace Core.Core.StateMachine.Combat
{
    public abstract class CombatIdleStateMachineBase :CombatAnimationStateMachineBase
    {
        protected abstract void ChangeToLightAttack();
        protected abstract void ChangeToHeavyAttack();
        protected abstract void ChangeToPrepare();
        protected abstract void ChangeToCounter();
        protected abstract void ChangeToBlock();
    
        public override void OnUpdate_Local()
        {
            if (Shell.WeaponAction.OnPlayerCounterattack.TryTake(out _))
            {
                ChangeToCounter();
                return;
            }

            if (Shell.WeaponAction.OnPlayerBlockingOrAim.TryTake(out _))
            {
                ChangeToBlock();
                return;
            }

            if (Shell.WeaponAction.OnPlayerAttack1.TryTake(out _))
            {
                ChangeToLightAttack();
                return;
            }
            
            if (Shell.WeaponAction.OnPlayerChargeAttack1.TryTake(out _))
            {
                ChangeToHeavyAttack();
                return;
            }
            
            if (Shell.WeaponAction.OnPlayerPrepareAttack1.TryTake(out _))
            {
                ChangeToPrepare();
                return;
            }
        }

        public override void OnUpdate_Net()
        {
        }

        public override void OnExit_Net()
        {
        }

        public override void OnExit_Local()
        {
        }

        protected override string AnimationStateName => "Idle";
        protected override bool LoopAnimation => true;
    }
}