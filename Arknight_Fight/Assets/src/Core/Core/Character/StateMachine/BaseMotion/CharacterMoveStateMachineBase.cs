using Core.InputSystem.CharacterControlEvent;
using UnityEngine;

namespace Core.Core.StateMachine.BaseMotion
{
    public abstract class CharacterMoveStateMachineBase : CharacterLocomotionStateMachineBase
    {
        private Vector3 localSmoothVelocity;
        private Vector3 localCurrentVelocity;

        protected override string AnimationStateName => "Move";
        protected override bool LoopAnimation => true;

        protected abstract void ChangeToIdle();
        protected abstract void ChangeToJump();
        protected abstract void ChangeToCrouch();
        protected abstract void ChangeToDodge(in DodgeEnterInfo enterInfo);

        protected virtual void OnMoveEnter()
        {
        }

        protected virtual void OnMoveTick(in LocalPlayerMoveEvent moveEvent)
        {
        }

        protected virtual void OnMoveExit()
        {
        }

        protected virtual void ApplyMove(in LocalPlayerMoveEvent moveEvent)
        {
            if (CurrentCharacter == null)
            {
                return;
            }

            CurrentCharacter.Move(
                ToLocalInput(moveEvent),
                moveEvent.MoveAmount,
                ref localSmoothVelocity,
                ref localCurrentVelocity);
        }

        public override void OnUpdate_Local()
        {
            bool hasMoveEvent = Shell.CharacterAction.OnPlayerMove.TryGet(out LocalPlayerMoveEvent moveEvent);
            if (hasMoveEvent && !HasMoveInput(moveEvent))
            {
                ChangeToIdle();
                return;
            }

            if (Shell.CharacterAction.OnPlayerLook.TryGet(out _))
            {
                PostTurnInPlace();
            }

            if (Shell.CharacterAction.OnPlayerJump.TryGet(out _) && IsGrounded())
            {
                ChangeToJump();
                return;
            }

            if (Shell.CharacterAction.OnPlayerDodge.TryTake(out var dodgeEvent))
            {
                ChangeToDodge(new DodgeEnterInfo { DodgeLocalDirection = dodgeEvent.DodgeLocalDirection });
                return;
            }

            if (Shell.CharacterAction.OnPlayerCrouch.TryTake(out _))
            {
                ChangeToCrouch();
                return;
            }

            ApplyMove(moveEvent);
            OnMoveTick(moveEvent);
        }

        public override void OnUpdate_Net()
        {
        }

        public override void OnEnter_Local()
        {
            PlayAnimation();
            OnMoveEnter();
        }

        public override void OnEnter_Net()
        {
        }

        public override void OnExit_Local()
        {
            ResetVelocity();
            ResetLocomotionAnimation();
            ResetLocomotionRuntime(ref localSmoothVelocity, ref localCurrentVelocity);
            OnMoveExit();
        }

        public override void OnExit_Net()
        {
        }
    }
}
