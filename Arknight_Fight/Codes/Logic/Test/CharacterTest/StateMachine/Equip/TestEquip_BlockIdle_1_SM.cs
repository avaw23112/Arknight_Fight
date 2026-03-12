using Arch.Tools;
using Core.Core.StateMachine.Combat;
using Core.Core.Tool;
using Core.Core.Entity.Component;

namespace Assets.HotFix.Test.CharacterTest.StateMachine.Equip
{
    [StateMachine]
    public class TestEquip_BlockIdle_1_SM:CombatBlockStateMachineBase
    {
        public override CombatState CombatState => CombatState.Block;

        protected override string AnimationStateName => "BlockIdle";
        protected override bool LoopAnimation => true;
        protected override void OnBlockReleased()
        {
            Shell.ChangeEquipState<TestEquip_Idle_SM>();
        }

        protected override void OnBlockStarted()
        {
        }

        protected override void OnBlockFinished()
        {
            Shell.ChangeEquipState<TestEquip_BlockIdle_1_SM>();
        }
        protected override void OnBlockTick(float normalizedTime, float deltaTime)
        {
            if (Shell.WeaponAction.OnPlayerCounterattack.TryTake(out _))
            {
                Shell.ChangeEquipState<TestEquip_BlockPush_SM>();
                return;
            }
        }
    }
}
