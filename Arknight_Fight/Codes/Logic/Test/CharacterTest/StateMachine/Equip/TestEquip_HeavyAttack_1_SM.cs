using Core.Core.Tool;

namespace Assets.HotFix.Test.CharacterTest.StateMachine.Equip
{
    [StateMachine]
    public class TestEquip_HeavyAttack_1_SM : TestEquip_AttackComboBase_SM
    {
        protected override string AnimationStateName => "HeavyAttack_1";

        protected override void ChangeToNextLight()
        {
            Shell.ChangeEquipState<TestEquip_LightAttack_2_SM>();
        }

        protected override void ChangeToNextHeavyPrepare()
        {
            Shell.ChangeEquipState<TestEquip_HeavyAttack_2_Prepare_SM>();
        }
    }
}
