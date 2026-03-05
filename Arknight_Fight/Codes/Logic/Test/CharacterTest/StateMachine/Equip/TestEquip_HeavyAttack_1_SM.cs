using Core.Core.Tool;
using Core.Core.Equip.Context;

namespace Assets.HotFix.Test.CharacterTest.StateMachine.Equip
{
    [StateMachine]
    public class TestEquip_HeavyAttack_1_SM : TestEquip_AttackComboBase_SM
    {
        protected override string AnimationStateName => "HeavyAttack_1";
        protected override EquipAttackWindowKey AttackHitWindowKey => EquipAttackWindowKey.HeavyAttack1;

        protected override void ChangeToPrepareState()
        {
            Shell.ChangeEquipState<TestEquip_HeavyAttack_2_Prepare_SM>();
        }

        protected override void ChangeToLightState()
        {
            Shell.ChangeEquipState<TestEquip_LightAttack_2_SM>();
        }

        protected override void ChangeToHeavyState()
        {
            Shell.ChangeEquipState<TestEquip_HeavyAttack_2_Prepare_SM>();
        }
    }
}
