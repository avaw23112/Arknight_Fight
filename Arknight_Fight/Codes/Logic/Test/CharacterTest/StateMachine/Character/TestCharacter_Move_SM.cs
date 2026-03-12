using Arch.Tools;
using Core.Core.Entity.Component;
using Core.Core.StateMachine.BaseMotion;
using Core.Core.Tool;
using Core.InputSystem.CharacterControlEvent;

namespace Assets.HotFix.Test.CharacterTest.StateMachine.Character
{
    [StateMachine]
    public class TestCharacter_Move_SM : CharacterMoveStateMachineBase
    {
        public override MotionState MotionState => MotionState.Move;

        protected override void ChangeToIdle()
        {
            Shell.ChangeState<TestCharacter_Idle_SM>();
        }

        protected override void ChangeToJump()
        {
            Shell.ChangeState<TestCharacter_Jump_SM>();
        }

        protected override void ChangeToCrouch()
        {
            Shell.ChangeState<TestCharacter_Couch_SM>();
        }

        protected override void ChangeToDodge(in DodgeEnterInfo enterInfo)
        {
            Shell.ChangeState<TestCharacter_Dodge_SM, DodgeEnterInfo>(
                enterInfo,
                (state, info) => state.SetEnterInfo(info));
        }

        protected override void OnMoveEnter()
        {
            ArchLog.LogDebug("TestCharacter_Move_SM:OnEnter_Local");
        }

        protected override void OnMoveTick(in LocalPlayerMoveEvent moveEvent)
        {
        }

        protected override void OnMoveExit()
        {
            ArchLog.LogDebug("TestCharacter_Move_SM:OnExit_Local");
        }
    }
}
