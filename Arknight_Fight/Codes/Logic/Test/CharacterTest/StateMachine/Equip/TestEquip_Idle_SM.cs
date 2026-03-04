using Core.Core.StateMachine.Equip;
using Core.Core.Tool;

namespace Assets.HotFix.Test.CharacterTest.StateMachine.Equip
{
    [StateMachine]
    public class TestEquip_Idle_SM : EquipStateMachine
    {
        public override void OnUpdate_Local()
        {
            if (Shell.WeaponAction.OnPlayerPrepareAttack1.TryTake(out _))
            {
                Shell.ChangeEquipState<TestEquip_HeavyAttack_1_Prepare_SM>();
                return;
            }

            if (Shell.WeaponAction.OnPlayerAttack1.TryTake(out _))
            {
                Shell.ChangeEquipState<TestEquip_LightAttack_1_SM>();
            }
        }

        public override void OnUpdate_Net()
        {
        }

        public override void OnEnter_Local()
        {
            Shell.Character.AnimationController.PlayState(1, "Idle", loop: true);
        }

        public override void OnEnter_Net()
        {
            Shell.Character.AnimationController.PlayState(1, "Idle", loop: true);
        }

        public override void OnExit_Local()
        {
        }

        public override void OnExit_Net()
        {
        }
    }
}
