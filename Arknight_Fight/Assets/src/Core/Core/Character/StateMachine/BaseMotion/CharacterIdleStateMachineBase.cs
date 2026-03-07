using Core.InputSystem.CharacterControlEvent;

namespace Core.Core.StateMachine.BaseMotion
{
    public abstract class CharacterIdleStateMachineBase : CharacterLocomotionStateMachineBase
    {
        protected override string AnimationStateName => "Idle";
        protected override bool LoopAnimation => true;

        protected abstract void ChangeToMove();
        protected abstract void ChangeToJump();
        protected abstract void ChangeToCrouch();
        protected abstract void ChangeToDodge(in DodgeEnterInfo enterInfo);

        protected virtual void OnIdleEnter()
        {
        }

        protected virtual void OnIdleTick(in LocalPlayerMoveEvent moveEvent)
        {
        }

        protected virtual void OnIdleExit()
        {
        }

        public override void OnUpdate_Local()
        {
            if (Shell.CharacterAction.OnPlayerDodge.TryTake(out var dodgeEvent))
            {
                ChangeToDodge(new DodgeEnterInfo { DodgeLocalDirection = dodgeEvent.DodgeLocalDirection });
                return;
            }

            if (Shell.CharacterAction.OnPlayerJump.TryGet(out _) && IsGrounded())
            {
                ChangeToJump();
                return;
            }

            if (Shell.CharacterAction.OnPlayerCrouch.TryTake(out _))
            {
                ChangeToCrouch();
                return;
            }

            Shell.CharacterAction.OnPlayerMove.TryGet(out LocalPlayerMoveEvent moveEvent);
            if (HasMoveInput(moveEvent))
            {
                ChangeToMove();
                return;
            }

            if (Shell.CharacterAction.OnPlayerLook.TryGet(out _))
            {
                PostTurnInPlace(isIdle: true);
            }

            OnIdleTick(moveEvent);
        }

        public override void OnUpdate_Net()
        {
        }

        public override void OnEnter_Local()
        {
            PlayAnimation();
            ResetVelocity();
            OnIdleEnter();
        }

        public override void OnEnter_Net()
        {
        }

        public override void OnExit_Local()
        {
            OnIdleExit();
        }

        public override void OnExit_Net()
        {
        }
    }
}
