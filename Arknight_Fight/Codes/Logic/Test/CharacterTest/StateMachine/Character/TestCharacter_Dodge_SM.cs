using Arch.Tools;
using Core.Core.Context;
using Core.Core.Entity.Component;
using Core.Core.StateMachine.BaseMotion;
using Core.Core.Tool;

namespace Assets.HotFix.Test.CharacterTest.StateMachine.Character
{
    [StateMachine]
    public class TestCharacter_Dodge_SM : CharacterDodgeStateMachineBase
    {
        public override MotionState MotionState => MotionState.Dodge;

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

        protected override void OnDodgeEnter(in BaseDodgeState dodgeState)
        {
        }

        protected override void OnDodgeTick(
            CharacterDodgeExtensions.DodgePhase dodgePhase,
            float elapsedTime,
            in BaseDodgeState dodgeState)
        {
        }

        protected override void OnDodgeExit()
        {
            ArchLog.LogDebug("TestCharacter_Dodge_SM:OnExit");
        }
    }
}
