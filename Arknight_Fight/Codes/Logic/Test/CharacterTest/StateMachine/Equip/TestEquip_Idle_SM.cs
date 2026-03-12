using Core.Core.StateMachine.Combat;
using Core.Core.StateMachine.Equip;
using Core.Core.Tool;
using Core.Core.Entity.Component;

namespace Assets.HotFix.Test.CharacterTest.StateMachine.Equip
{
    [StateMachine]
    public class TestEquip_Idle_SM:CombatIdleStateMachineBase
    {
        public override CombatState CombatState => CombatState.Idle;

        protected override void ChangeToLightAttack()
        {
           Shell.ChangeEquipState<TestEquip_LightAttack_1_SM>();
        }

        protected override void ChangeToHeavyAttack()
        {
            Shell.ChangeEquipState<TestEquip_HeavyAttack_1_SM>();
        }
        protected override void ChangeToPrepare()
        {
           Shell.ChangeEquipState<TestEquip_Prepare_1_SM>();
        }

        protected override void ChangeToCounter()
        {
            Shell.ChangeEquipState<TestEquip_BlockAttack_1_SM>();
        }

        protected override void ChangeToBlock()
        {
            Shell.ChangeEquipState<TestEquip_Block_1_SM>();
        }
    }
}
