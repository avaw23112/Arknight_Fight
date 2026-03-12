using Arch.Tools;
using Core.Core.Entity.Component;
using Core.Core.StateMachine.BaseMotion;
using Core.Core.Tool;
using Core.InputSystem.CharacterControlEvent;

namespace Assets.HotFix.Test.CharacterTest.StateMachine.Character
{
    [StateMachine]
    public class TestCharacter_Couch_SM : CharacterCrouchStateMachineBase
    {
        public override MotionState MotionState => MotionState.Crouch;

        protected override void ChangeToIdle()
        {
            Shell.ChangeState<TestCharacter_Idle_SM>();
        }

        protected override void ChangeToMove()
        {
            Shell.ChangeState<TestCharacter_Move_SM>();
        }

        protected override void ChangeToJump()
        {
            Shell.ChangeState<TestCharacter_Jump_SM>();
        }

        protected override void ChangeToDodge(in DodgeEnterInfo enterInfo)
        {
            Shell.ChangeState<TestCharacter_Dodge_SM, DodgeEnterInfo>(
                enterInfo,
                (state, info) => state.SetEnterInfo(info));
        }

        protected override void OnCrouchEnter()
        {
            ArchLog.LogDebug("TestCharacterCroch_SM:OnEnter_Local");
        }

        protected override void OnCrouchTick(in LocalPlayerMoveEvent moveEvent)
        {
        }

        protected override void OnCrouchExit()
        {
            ArchLog.LogDebug("TestCharacterCroch_SM:OnExit_Local");
        }
    }
}
