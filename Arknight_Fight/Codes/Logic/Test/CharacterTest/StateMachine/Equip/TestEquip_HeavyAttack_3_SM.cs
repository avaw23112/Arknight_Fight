using Core.Core.Tool;
using Core.Core.StateMachine.Combat;
using Core.Core.Entity.Component;
using Core.Core.Equip.Context;

namespace Assets.HotFix.Test.CharacterTest.StateMachine.Equip
{
    [StateMachine]
    public class TestEquip_HeavyAttack_3_SM : CombatAttackStateMachineBase
    {
        public override CombatState CombatState => CombatState.HeavyAttack_3;

        protected override string AnimationStateName => "HeavyAttack_3";
        protected override EquipAttackWindowKey AttackWindowKey => EquipAttackWindowKey.HeavyAttack2;
        protected override void OnAttackEnter() { }
        protected override void OnStartupInputWindowTick(float normalizedTime, float deltaTime)
        {
            if (Shell.WeaponAction.OnPlayerBlockingOrAim.TryTake(out _))
            {
                Shell.ChangeEquipState<TestEquip_Block_1_SM>();
                return;
            }
            if (Shell.WeaponAction.OnPlayerChargeAttack1.TryTake(out _))
            {
                Shell.ChangeEquipState<TestEquip_Prepare_1_SM>();
            }
        }
        protected override void OnRecoveryInputWindowTick(float normalizedTime, float deltaTime)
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
            if (Shell.WeaponAction.OnPlayerPrepareAttack1.TryTake(out _))
            {
                Shell.ChangeEquipState<TestEquip_Prepare_1_SM>();
                return;
            }
            
            if (Shell.WeaponAction.OnPlayerAttack1.TryTake(out _))
            {
                Shell.ChangeEquipState<TestEquip_LightAttack_1_SM>();
                return;
            }
            
            
            if (Shell.WeaponAction.OnPlayerChargeAttack1.TryTake(out _))
            {
                Shell.ChangeEquipState<TestEquip_HeavyAttack_1_SM>();
                return;
            }
        }
        protected override void OnAttackActiveTick(float normalizedTime, float deltaTime) { }

        protected override void OnAttackFinished()
        {
                        
       
            Shell.ChangeEquipState<TestEquip_Idle_SM>();
        }

        protected override void OnAttackExit() { }
    }
}
