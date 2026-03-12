using Core.Core.Tool;
using Core.Core.StateMachine.Combat;
using Core.Core.Entity.Component;
using Core.Core.Equip.Context;

namespace Assets.HotFix.Test.CharacterTest.StateMachine.Equip
{
    [StateMachine]
    public class TestEquip_Prepare_2_SM : CombatPrepareStateMachineBase
    {
        public override CombatState CombatState => CombatState.Prepare_2;

        protected override string AnimationStateName => "Prepare_2";
        protected override EquipPrepareWindowKey PrepareWindowKey => EquipPrepareWindowKey.Prepare2;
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
                Shell.ChangeEquipState<TestEquip_LightAttack_2_SM>();
                return;
            }
            
            if (Shell.WeaponAction.OnPlayerChargeAttack1.TryTake(out _))
            {
                Shell.ChangeEquipState<TestEquip_HeavyAttack_2_SM>();
                return;
            }
            
            if (!Shell.WeaponAction.OnPlayerPrepareAttack1.TryTake(out _))
            {
                Shell.ChangeEquipState<TestEquip_LightAttack_2_SM>();
            }
        }

        protected override void OnPrepareFinished()
        {
            Shell.ChangeEquipState<TestEquip_PrepareIdle_2_SM>();
        }

    
    }
}
