using Core.Core.Tool;
using Core.Core.Equip.Context;

namespace Assets.HotFix.Test.CharacterTest.StateMachine.Equip
{
    [StateMachine]
    public class TestEquip_LightAttack_2_SM : TestEquip_AttackComboBase_SM
    {
        protected override string AnimationStateName => "LightAttack_2";
        protected override EquipAttackWindowKey AttackHitWindowKey => EquipAttackWindowKey.LightAttack2;

        protected override void ChangeToLightState()
        {
            Shell.ChangeEquipState<TestEquip_LightAttack_3_SM>();
        }

        protected override void ChangeToHeavyState()
        {
            Shell.ChangeEquipState<TestEquip_HeavyAttack_2_Prepare_SM>();
        }
    }
}
