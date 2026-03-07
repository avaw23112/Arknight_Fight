using Core.Core.StateMachine;
using Core.Entity;
using Core.InputSystem.CharacterControlEvent;
using UnityEngine;

namespace Core.Core.StateMachine.BaseMotion
{
    public abstract class CharacterLocomotionStateMachineBase : CharacterStateMachine
    {
        protected virtual int AnimationLayerIndex => 0;
        protected virtual float AnimationTransitionDuration => 0.05f;
        protected virtual bool LoopAnimation => false;
        protected virtual float AnimationSpeed => 1f;
        protected abstract string AnimationStateName { get; }

        protected Character CurrentCharacter => Shell?.Character;

        protected bool IsGrounded()
        {
            return CurrentCharacter != null && CurrentCharacter.IsGrounded();
        }

        protected static bool HasMoveInput(in LocalPlayerMoveEvent moveEvent)
        {
            return CharacterLocomotionExtensions.HasMoveInput(moveEvent);
        }

        protected static Vector3 ToLocalInput(in LocalPlayerMoveEvent moveEvent)
        {
            return CharacterLocomotionExtensions.ToLocalInput(moveEvent);
        }

        protected void PostTurnInPlace(bool isIdle = false)
        {
            if (CurrentCharacter == null)
            {
                return;
            }

            CurrentCharacter.PostTurnInPlace(isIdle);
        }

        protected void ResetVelocity()
        {
            if (CurrentCharacter == null)
            {
                return;
            }

            CurrentCharacter.ResetVelocity();
        }

        protected void ResetLocomotionAnimation()
        {
            if (CurrentCharacter == null)
            {
                return;
            }

            CurrentCharacter.ResetLocomotionAnimation();
        }

        protected static void ResetLocomotionRuntime(ref Vector3 localSmoothVelocity, ref Vector3 localCurrentVelocity)
        {
            CharacterLocomotionExtensions.ResetLocomotionRuntime(ref localSmoothVelocity, ref localCurrentVelocity);
        }

        protected void PlayAnimation()
        {
            if (CurrentCharacter == null || CurrentCharacter.AnimationController == null)
            {
                return;
            }

            CurrentCharacter.AnimationController.CrossfadeState(
                AnimationLayerIndex,
                AnimationStateName,
                AnimationTransitionDuration,
                speed: Mathf.Max(0.01f, AnimationSpeed),
                loop: LoopAnimation);
        }
    }
}
