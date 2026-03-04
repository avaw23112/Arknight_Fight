using Core.Core.Tool;

namespace Assets.HotFix.Test.CharacterTest.StateMachine.Equip
{
    [StateMachine]
    public class TestEquip_LightAttack_3_SM : TestEquip_AttackComboBase_SM
    {
        protected override string AnimationStateName => "LightAttack_3";

        protected override void ChangeToNextLight()
        {
            Shell.ChangeEquipState<TestEquip_LightAttack_1_SM>();
        }

        protected override void ChangeToNextHeavyPrepare()
        {
            Shell.ChangeEquipState<TestEquip_HeavyAttack_1_Prepare_SM>();
        }
    }
}
