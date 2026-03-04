using Core.Core.Tool;

namespace Assets.HotFix.Test.CharacterTest.StateMachine.Equip
{
    [StateMachine]
    public class TestEquip_HeavyAttack_2_Prepare_SM : TestEquip_HeavyAttackPrepareBase_SM
    {
        protected override string AnimationStateName => "HeavyAttack_2_Prepare";

        protected override void ChangeToHeavyAttack()
        {
            Shell.ChangeEquipState<TestEquip_HeavyAttack_2_SM>();
        }
    }
}
