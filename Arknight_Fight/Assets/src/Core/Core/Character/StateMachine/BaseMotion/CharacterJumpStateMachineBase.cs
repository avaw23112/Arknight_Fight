using Core.InputSystem.CharacterControlEvent;
using UnityEngine;

namespace Core.Core.StateMachine.BaseMotion
{
    public abstract class CharacterJumpStateMachineBase : CharacterLocomotionStateMachineBase
    {
        private const float AirControlAcceleration = 20f;
        private const float AirControlDeceleration = 8f;
        private const float JumpLockTime = 0.05f;
        private const float MinMassEpsilon = 1e-4f;
        private const float MinDeltaTimeEpsilon = 1e-4f;

        private Vector3 airHorizontalVelocity;
        private Vector3 localSmoothVelocity;
        private Vector3 localCurrentVelocity;
        private bool hasLeftGround;
        private float airborneTime;

        protected override string AnimationStateName => "Jump";

        protected abstract void ChangeToIdle();
        protected abstract void ChangeToMove();

        protected virtual void OnJumpEnter()
        {
        }

        protected virtual void OnJumpTick(in LocalPlayerMoveEvent moveEvent)
        {
        }

        protected virtual void OnJumpExit()
        {
        }

        public override void OnEnter_Local()
        {
            PlayAnimation();
            if (CurrentCharacter != null)
            {
                CurrentCharacter.ApplyJumpImpulse(MinMassEpsilon, MinDeltaTimeEpsilon);
            }

            bool hasMoveEvent = Shell.CharacterAction.OnPlayerMove.TryGet(out LocalPlayerMoveEvent moveEvent);
            if (CurrentCharacter != null)
            {
                CurrentCharacter.InitializeAirHorizontalVelocity(
                    IsGrounded(),
                    hasMoveEvent,
                    moveEvent,
                    ref airHorizontalVelocity);
            }

            ResetLocomotionRuntime(ref localSmoothVelocity, ref localCurrentVelocity);
            hasLeftGround = false;
            airborneTime = 0f;
            OnJumpEnter();
        }

        public override void OnEnter_Net()
        {
        }

        public override void OnUpdate_Local()
        {
            Shell.CharacterAction.OnPlayerMove.TryGet(out LocalPlayerMoveEvent moveEvent);

            if (Shell.CharacterAction.OnPlayerLook.TryGet(out _))
            {
                PostTurnInPlace();
            }

            if (CurrentCharacter != null)
            {
                CurrentCharacter.AirMove(
                    moveEvent,
                    AirControlAcceleration,
                    AirControlDeceleration,
                    ref airHorizontalVelocity,
                    ref localSmoothVelocity,
                    ref localCurrentVelocity);
            }

            airborneTime += Time.deltaTime;
            bool isGrounded = IsGrounded();

            if (!hasLeftGround && !isGrounded)
            {
                hasLeftGround = true;
            }

            OnJumpTick(moveEvent);

            if (!hasLeftGround && isGrounded && airborneTime >= JumpLockTime)
            {
                ExitToGroundState(moveEvent);
                return;
            }

            if (airborneTime < JumpLockTime || !hasLeftGround || !isGrounded)
            {
                return;
            }

            ExitToGroundState(moveEvent);
        }

        public override void OnUpdate_Net()
        {
        }

        public override void OnExit_Local()
        {
            ResetLocomotionRuntime(ref localSmoothVelocity, ref localCurrentVelocity);
            airHorizontalVelocity = Vector3.zero;
            hasLeftGround = false;
            airborneTime = 0f;
            OnJumpExit();
        }

        public override void OnExit_Net()
        {
        }

        private void ExitToGroundState(in LocalPlayerMoveEvent moveEvent)
        {
            if (HasMoveInput(moveEvent))
            {
                ChangeToMove();
            }
            else
            {
                ChangeToIdle();
            }
        }
    }
}
