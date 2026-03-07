using Core.Core.StatModifier.Modifier;
using Core.InputSystem.CharacterControlEvent;
using UnityEngine;

namespace Core.Core.StateMachine.BaseMotion
{
    public abstract class CharacterCrouchStateMachineBase : CharacterLocomotionStateMachineBase
    {
        private Vector3 localSmoothVelocity;
        private Vector3 localCurrentVelocity;
        private CharacterCrouchExtensions.CrouchColliderRuntime crouchColliderRuntime;

        protected override string AnimationStateName => "CouchIdle";
        protected override bool LoopAnimation => true;
        protected virtual float CrouchColliderScale => 0.5f;

        protected abstract void ChangeToIdle();
        protected abstract void ChangeToMove();
        protected abstract void ChangeToJump();
        protected abstract void ChangeToDodge(in DodgeEnterInfo enterInfo);

        protected virtual void OnCrouchEnter()
        {
        }

        protected virtual void OnCrouchTick(in LocalPlayerMoveEvent moveEvent)
        {
        }

        protected virtual void OnCrouchExit()
        {
        }

        public override void OnEnter_Local()
        {
            if (Shell?.CharacterSMHook != null)
            {
                Shell.CharacterSMHook.OnMove.Add(Op.AddFlat, ApplyCrouchMoveSpeed);
            }

            if (CurrentCharacter != null)
            {
                CurrentCharacter.ApplyCrouchCollider(ref crouchColliderRuntime, CrouchColliderScale);
            }

            PlayAnimation();
            OnCrouchEnter();
        }

        public override void OnEnter_Net()
        {
        }

        public override void OnUpdate_Local()
        {
            Shell.CharacterAction.OnPlayerMove.TryGet(out LocalPlayerMoveEvent moveEvent);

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

            if (!Shell.CharacterAction.OnPlayerCrouch.TryTake(out _))
            {
                if (HasMoveInput(moveEvent))
                {
                    ChangeToMove();
                }
                else
                {
                    ChangeToIdle();
                }
                return;
            }

            if (Shell.CharacterAction.OnPlayerLook.TryGet(out _))
            {
                PostTurnInPlace();
            }

            if (CurrentCharacter != null)
            {
                CurrentCharacter.CrouchMove(
                    ToLocalInput(moveEvent),
                    moveEvent.MoveAmount,
                    ref localSmoothVelocity,
                    ref localCurrentVelocity);
            }

            OnCrouchTick(moveEvent);
        }

        public override void OnUpdate_Net()
        {
        }

        public override void OnExit_Local()
        {
            if (CurrentCharacter != null)
            {
                CurrentCharacter.RestoreCrouchCollider(ref crouchColliderRuntime);
            }

            if (Shell?.CharacterSMHook != null)
            {
                Shell.CharacterSMHook.OnMove.Remove(Op.AddFlat, ApplyCrouchMoveSpeed);
            }

            ResetVelocity();
            ResetLocomotionAnimation();
            ResetLocomotionRuntime(ref localSmoothVelocity, ref localCurrentVelocity);
            OnCrouchExit();
        }

        public override void OnExit_Net()
        {
        }

        private void ApplyCrouchMoveSpeed(in float _, ref float finalSpeed)
        {
            if (CurrentCharacter == null)
            {
                return;
            }

            CurrentCharacter.OverrideMoveSpeedByCrouch(ref finalSpeed);
        }
    }
}
