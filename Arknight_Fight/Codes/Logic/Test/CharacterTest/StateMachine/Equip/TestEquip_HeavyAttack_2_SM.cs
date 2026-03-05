using Core.Core.Tool;
using Core.Core.Equip.Context;

namespace Assets.HotFix.Test.CharacterTest.StateMachine.Equip
{
    [StateMachine]
    public class TestEquip_HeavyAttack_2_SM : TestEquip_AttackComboBase_SM
    {
        protected override string AnimationStateName => "HeavyAttack_2";
        protected override EquipAttackWindowKey AttackHitWindowKey => EquipAttackWindowKey.HeavyAttack2;

        protected override void ChangeToPrepareState()
        {
            Shell.ChangeEquipState<TestEquip_HeavyAttack_1_Prepare_SM>();
        }

        protected override void ChangeToLightState()
        {
            Shell.ChangeEquipState<TestEquip_LightAttack_1_SM>();
        }

        protected override void ChangeToHeavyState()
        {
            Shell.ChangeEquipState<TestEquip_HeavyAttack_1_Prepare_SM>();
        }
    }
}
