using Arch.Tools;
using Core.Core.Entity.Component;
using Core.Core.StateMachine.BaseMotion;
using Core.Core.Tool;
using Core.InputSystem.CharacterControlEvent;

namespace Assets.HotFix.Test.CharacterTest.StateMachine.Character
{
    [StateMachine]
    public class TestCharacter_Jump_SM : CharacterJumpStateMachineBase
    {
        public override MotionState MotionState => MotionState.Jump;

        protected override void ChangeToIdle()
        {
            Shell.ChangeState<TestCharacter_Idle_SM>();
        }

        protected override void ChangeToMove()
        {
            Shell.ChangeState<TestCharacter_Move_SM>();
        }

        protected override void OnJumpEnter()
        {
            ArchLog.LogDebug("TestCharacter_Jump_SM:OnEnter_Local");
        }

        protected override void OnJumpTick(in LocalPlayerMoveEvent moveEvent)
        {
        }

        protected override void OnJumpExit()
        {
            ArchLog.LogDebug("TestCharacter_Jump_SM:OnExit_Local");
        }
    }
}
