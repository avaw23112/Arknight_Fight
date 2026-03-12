using Arch.Tools;
using Core.Core.Entity.Component;
using Core.Core.StateMachine.BaseMotion;
using Core.Core.Tool;
using Core.InputSystem.CharacterControlEvent;

namespace Assets.HotFix.Test.CharacterTest.StateMachine.Character
{
    [StateMachine]
    public class TestCharacter_Idle_SM : CharacterIdleStateMachineBase
    {
        public override MotionState MotionState => MotionState.Idle;

        protected override void ChangeToMove()
        {
            Shell.ChangeState<TestCharacter_Move_SM>();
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

        protected override void OnIdleEnter()
        {
            ArchLog.LogDebug("TestCharacter_Idle_SM:OnEnter_Local");
        }

        protected override void OnIdleTick(in LocalPlayerMoveEvent moveEvent)
        {
        }

        protected override void OnIdleExit()
        {
            ArchLog.LogDebug("TestCharacter_Idle_SM:OnExit_Local");
        }
    }
}
