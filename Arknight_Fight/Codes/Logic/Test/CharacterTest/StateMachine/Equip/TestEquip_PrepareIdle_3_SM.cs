using Core.Core.Tool;
using Core.Core.StateMachine.Combat;
using Core.Core.Entity.Component;

namespace Assets.HotFix.Test.CharacterTest.StateMachine.Equip
{
    [StateMachine]
    public class TestEquip_PrepareIdle_3_SM : CombatPrepareIdleStateMachineBase
    {
        public override CombatState CombatState => CombatState.Prepare_3;

        protected override string AnimationStateName => "Prepare_Idle_3";
        protected override bool LoopAnimation => true;
        protected override void OnPrepareEnter() { }
        protected override void OnPrepareTick(float normalizedTime, float deltaTime)
        {
            if (Shell.WeaponAction.OnPlayerBlockingOrAim.TryTake(out _))
            {
                Shell.ChangeEquipState<TestEquip_Block_1_SM>();
                return;
            }

            if (Shell.WeaponAction.OnPlayerCounterattack.TryTake(out _))
            {
                Shell.ChangeEquipState<TestEquip_BlockPush_SM>();
                return;
            }
            
            if (Shell.WeaponAction.OnPlayerAttack1.TryTake(out _))
            {
                Shell.ChangeEquipState<TestEquip_LightAttack_3_SM>();
                return;
            }
            
            if (Shell.WeaponAction.OnPlayerChargeAttack1.TryTake(out _))
            {
                Shell.ChangeEquipState<TestEquip_HeavyAttack_3_SM>();
                return;
            }
            if (!Shell.WeaponAction.OnPlayerPrepareAttack1.TryTake(out _))
            {
                Shell.ChangeEquipState<TestEquip_HeavyAttack_3_SM>();
            }
        }

        protected override void OnPrepareFinished()
        {
            Shell.ChangeEquipState<TestEquip_Idle_SM>();
        }
    }
}
