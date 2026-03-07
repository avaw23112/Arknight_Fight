using Core.Core.Context;
using UnityEngine;

namespace Core.Core.StateMachine.BaseMotion
{
    public abstract class CharacterDodgeStateMachineBase : CharacterLocomotionStateMachineBase
    {
        private DodgeEnterInfo enterInfo;
        private CharacterDodgeExtensions.DodgePhase phase;
        private Vector3 dodgeWorldDirection;
        private float elapsed;
        private bool initialized;
        private bool exitRequested;

        protected override string AnimationStateName => "Dodge";

        protected abstract void ChangeToIdle();
        protected abstract void ChangeToMove();
        protected abstract void ChangeToJump();

        protected virtual void OnDodgeEnter(in BaseDodgeState dodgeState)
        {
        }

        protected virtual void OnDodgeTick(
            CharacterDodgeExtensions.DodgePhase dodgePhase,
            float elapsedTime,
            in BaseDodgeState dodgeState)
        {
        }

        protected virtual void OnDodgeExit()
        {
        }

        public void SetEnterInfo(in DodgeEnterInfo info)
        {
            enterInfo = info;
        }

        public override void OnEnter_Local()
        {
            OnEnterCore();
        }

        public override void OnEnter_Net()
        {
            OnEnterCore();
        }

        public override void OnUpdate_Local()
        {
            OnUpdateCore();
        }

        public override void OnUpdate_Net()
        {
            OnUpdateCore();
        }

        public override void OnExit_Local()
        {
            OnExitCore();
        }

        public override void OnExit_Net()
        {
            OnExitCore();
        }

        private void OnEnterCore()
        {
            if (CurrentCharacter == null)
            {
                return;
            }

            ref readonly var dodgeState = ref CurrentCharacter.BaseDodgeState.GetFinal();
            if (!CurrentCharacter.CanEnter(dodgeState, IsGrounded()))
            {
                RequestExitToLocomotion();
                return;
            }

            elapsed = 0f;
            phase = CharacterDodgeExtensions.DodgePhase.Startup;
            initialized = true;
            exitRequested = false;

            Vector2 moveInput = Vector2.zero;
            if (Shell.CharacterAction.OnPlayerMove.TryGet(out var moveEvent))
            {
                moveInput = moveEvent.MoveVector;
            }

            dodgeWorldDirection = CurrentCharacter.ResolveWorldDodgeDirection(
                enterInfo.DodgeLocalDirection,
                moveInput,
                dodgeState);
            CurrentCharacter.ApplyRuntimeState(dodgeState, Time.time);

            string animationState = string.IsNullOrEmpty(dodgeState.AnimationStateName)
                ? AnimationStateName
                : dodgeState.AnimationStateName;
            CurrentCharacter.AnimationController.CrossfadeState(0, animationState, 0.04f, loop: false);

            OnDodgeEnter(dodgeState);
        }

        private void OnUpdateCore()
        {
            if (!initialized)
            {
                RequestExitToLocomotion();
                return;
            }

            if (CurrentCharacter == null)
            {
                return;
            }

            ref readonly var dodgeState = ref CurrentCharacter.BaseDodgeState.GetFinal();
            elapsed += Time.deltaTime;

            phase = CharacterDodgeExtensions.ResolvePhase(elapsed, dodgeState);
            CurrentCharacter.UpdateDodgeHitImportGate(dodgeState, Time.time);
            CurrentCharacter.UpdateCollisionToggle(dodgeState, phase);
            CurrentCharacter.UpdateDodgeVelocity(
                dodgeState,
                phase,
                dodgeWorldDirection,
                Time.deltaTime);

            OnDodgeTick(phase, elapsed, dodgeState);

            if (phase == CharacterDodgeExtensions.DodgePhase.Completed)
            {
                RequestExitToLocomotion();
            }
        }

        private void RequestExitToLocomotion()
        {
            if (exitRequested || CurrentCharacter == null)
            {
                return;
            }

            exitRequested = true;

            if (!IsGrounded())
            {
                ChangeToJump();
                return;
            }

            if (Shell.CharacterAction.OnPlayerMove.TryGet(out var moveEvent) &&
                HasMoveInput(moveEvent))
            {
                ChangeToMove();
                return;
            }

            ChangeToIdle();
        }

        private void OnExitCore()
        {
            enterInfo = default;
            phase = CharacterDodgeExtensions.DodgePhase.Completed;
            elapsed = 0f;
            initialized = false;
            exitRequested = false;

            if (CurrentCharacter == null)
            {
                return;
            }

            CurrentCharacter.RestorePostDodgeState();
            OnDodgeExit();
        }
    }
}
