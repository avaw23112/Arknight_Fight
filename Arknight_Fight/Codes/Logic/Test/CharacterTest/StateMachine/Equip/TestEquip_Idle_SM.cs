using Core.Core.StateMachine.Equip;
using Core.Core.Tool;

namespace Assets.HotFix.Test.CharacterTest.StateMachine.Equip
{
    [StateMachine]
    public class TestEquip_Idle_SM : EquipStateMachine
    {
        public override void OnUpdate_Local()
        {
            if (Shell.WeaponAction.OnPlayerCounterattack.TryTake(out _))
            {
                Shell.ChangeEquipState<TestEquip_GuardLightAttack_1_SM>();
                return;
            }

            if (Shell.WeaponAction.OnPlayerBlockingOrAim.TryTake(out _))
            {
                Shell.ChangeEquipState<TestEquip_GuardPrepare_1_SM>();
                return;
            }

            if (Shell.WeaponAction.OnPlayerPrepareAttack1.TryTake(out _))
            {
                Shell.ChangeEquipState<TestEquip_HeavyAttack_1_Prepare_SM>();
                return;
            }

            if (Shell.WeaponAction.OnPlayerChargeAttack1.TryTake(out _))
            {
                Shell.ChangeEquipState<TestEquip_HeavyAttack_1_SM>();
                return;
            }

            if (Shell.WeaponAction.OnPlayerAttack1.TryTake(out _))
            {
                Shell.ChangeEquipState<TestEquip_LightAttack_1_SM>();
            }
        }

        public override void OnUpdate_Net() { }

        public override void OnEnter_Local()
        {
            PlayIdleAnimation();
        }

        public override void OnEnter_Net()
        {
            PlayIdleAnimation();
        }

        public override void OnExit_Local() { }

        public override void OnExit_Net() { }

        private void PlayIdleAnimation()
        {
            Shell.Character.AnimationController.PlayState(1, "Idle", loop: true);
        }
    }
}
