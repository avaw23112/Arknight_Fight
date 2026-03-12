using Core.Core.Equip.Context;
using Core.Core.StateMachine.Combat;
using Core.Core.Tool;
using Core.Core.Entity.Component;

namespace Assets.HotFix.Test.CharacterTest.StateMachine.Equip
{
    [StateMachine]
    public class TestEquip_BlockPush_SM : CombatAttackStateMachineBase
    {
        public override CombatState CombatState => CombatState.BlockPush;

        protected override string AnimationStateName => "BlockPush";
        protected override EquipAttackWindowKey AttackWindowKey => EquipAttackWindowKey.BlockPush;
        protected override void OnAttackEnter()
        {
        }
        protected override void OnStartupInputWindowTick(float normalizedTime, float deltaTime)
        {
        }

        protected override void OnRecoveryInputWindowTick(float normalizedTime, float deltaTime)
        {
            if (Shell.WeaponAction.OnPlayerCounterattack.TryTake(out _))
            {
                Shell.ChangeEquipState<TestEquip_BlockPush_SM>();
                return;
            }
            if (Shell.WeaponAction.OnPlayerAttack1.TryTake(out _))
            {
                Shell.ChangeEquipState<TestEquip_BlockAttack_1_SM>();
                return;
            }
            if (Shell.WeaponAction.OnPlayerPrepareAttack1.TryTake(out _))
            {
                Shell.ChangeEquipState<TestEquip_Prepare_1_SM>();
                return;
            }
        }

        protected override void OnAttackActiveTick(float normalizedTime, float deltaTime)
        {
        }

        protected override void OnAttackFinished()
        {
            Shell.ChangeEquipState<TestEquip_Idle_SM>();
        }

        protected override void OnAttackExit()
        {
        }
    }
}
