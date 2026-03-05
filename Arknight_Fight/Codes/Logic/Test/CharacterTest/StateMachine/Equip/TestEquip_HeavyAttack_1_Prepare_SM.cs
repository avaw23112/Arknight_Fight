using Core.Core.Tool;
using Core.Core.Equip.Context;

namespace Assets.HotFix.Test.CharacterTest.StateMachine.Equip
{
    [StateMachine]
    public class TestEquip_HeavyAttack_1_Prepare_SM : TestEquip_HeavyAttackPrepareBase_SM
    {
        protected override string AnimationStateName => "HeavyAttack_1_Prepare";
        protected override EquipPrepareWindowKey PrepareWindowKey => EquipPrepareWindowKey.Prepare1;

        protected override void ChangeToLightState()
        {
            Shell.ChangeEquipState<TestEquip_LightAttack_1_SM>();
        }

        protected override void ChangeToHeavyState()
        {
            Shell.ChangeEquipState<TestEquip_HeavyAttack_1_SM>();
        }

        protected override void ChangeToPrepareIdleState()
        {
            Shell.ChangeEquipState<TestEquip_HeavyAttack_1_PrepareIdle_SM>();
        }
    }
}
