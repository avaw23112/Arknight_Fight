using Arch.Core.Extensions;
using Arch.Tools;
using Assets.HotFix.Test.CharacterTest.Character;
using Core.Core.Context;
using Core.Core.StateMachine;
using Core.Core.Tool;
using Core.Graph.PhysicsWrapper;
using UnityEngine;

namespace Assets.HotFix.Test.CharacterTest.StateMachine.Character
{
    public struct DodgeEnterInfo
    {
        public Vector2 DodgeLocalDirection;
    }

    [StateMachine]
    public class TestCharacter_Dodge_SM : CharacterStateMachine
    {
        private enum DodgePhase
        {
            Startup,
            Active,
            Recovery,
            Completed
        }

        private DodgeEnterInfo enterInfo;
        private DodgePhase phase;
        private Vector3 dodgeWorldDirection;
        private float elapsed;
        private bool initialized;
        private bool exitRequested;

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
            if (Shell == null || Shell.Character == null)
            {
                return;
            }

            ref readonly var dodgeState = ref Shell.Character.BaseDodgeState.GetFinal();
            if (!CanEnterDodge(in dodgeState))
            {
                RequestExitToLocomotion();
                return;
            }

            elapsed = 0f;
            phase = DodgePhase.Startup;
            initialized = true;
            exitRequested = false;

            Vector2 moveInput = Vector2.zero;
            if (Shell.CharacterAction.OnPlayerMove.TryGet(out var moveEvent))
            {
                moveInput = moveEvent.MoveVector;
            }

            dodgeWorldDirection = ResolveWorldDodgeDirection(enterInfo.DodgeLocalDirection, moveInput, in dodgeState);
            ApplyDodgeRuntimeState(in dodgeState);

            string animationState = string.IsNullOrEmpty(dodgeState.AnimationStateName)
                ? "Dodge"
                : dodgeState.AnimationStateName;
            Shell.Character.AnimationController.CrossfadeState(0, animationState, 0.04f, loop: false);
        }

        private void OnUpdateCore()
        {
            if (!initialized)
            {
                RequestExitToLocomotion();
                return;
            }

            if (Shell == null || Shell.Character == null)
            {
                return;
            }

            ref readonly var dodgeState = ref Shell.Character.BaseDodgeState.GetFinal();
            elapsed += Time.deltaTime;

            UpdatePhase(in dodgeState);
            UpdateDodgeHitImportGate(in dodgeState);
            UpdateCollisionToggle(in dodgeState);
            UpdateDodgeVelocity(in dodgeState);

            if (phase == DodgePhase.Completed)
            {
                RequestExitToLocomotion();
            }
        }

        private bool CanEnterDodge(in BaseDodgeState dodgeState)
        {
            ref var dodgeComponent = ref Shell.Character.Entity.Get<Core.Entity.IsDodgeComponent>();
            if (Time.time < dodgeComponent.CooldownEndTime)
            {
                return false;
            }

            if (!dodgeState.AllowAirDodge && !CharacterPhysicsSystem.IsGrounded(Shell.Character))
            {
                return false;
            }

            return true;
        }

        private Vector3 ResolveWorldDodgeDirection(Vector2 dodgeInput, Vector2 moveInput, in BaseDodgeState dodgeState)
        {
            float threshold = Mathf.Max(0.01f, dodgeState.MinInputMagnitude);
            Vector2 finalInput = dodgeInput.sqrMagnitude >= threshold * threshold ? dodgeInput : moveInput;
            if (finalInput.sqrMagnitude < threshold * threshold)
            {
                finalInput = new Vector2(0f, -1f);
            }

            Vector3 localDirection = new Vector3(finalInput.x, 0f, finalInput.y).normalized;
            return Shell.Character.LocalToWorld(localDirection).normalized;
        }

        private void ApplyDodgeRuntimeState(in BaseDodgeState dodgeState)
        {
            ref var dodgeComponent = ref Shell.Character.Entity.Get<Core.Entity.IsDodgeComponent>();

            float startup = Mathf.Max(0f, dodgeState.StartupSec);
            float active = Mathf.Max(0f, dodgeState.ActiveSec);
            float recovery = Mathf.Max(0f, dodgeState.RecoverySec);
            float now = Time.time;

            dodgeComponent.IsDodging = true;
            dodgeComponent.CanBeImportedToAttack = true;
            dodgeComponent.DodgeStartTime = now;
            dodgeComponent.DodgeEndTime = now + startup + active + recovery;
            dodgeComponent.InvulnerableStartTime = now + Mathf.Max(0f, dodgeState.InvulnerabilityStartSec);
            dodgeComponent.InvulnerableEndTime = now + Mathf.Max(0f, dodgeState.InvulnerabilityEndSec);
            dodgeComponent.CooldownEndTime = now + Mathf.Max(0f, dodgeState.CooldownSec);
        }

        private void UpdatePhase(in BaseDodgeState dodgeState)
        {
            float startupEnd = Mathf.Max(0f, dodgeState.StartupSec);
            float activeEnd = startupEnd + Mathf.Max(0f, dodgeState.ActiveSec);
            float recoveryEnd = activeEnd + Mathf.Max(0f, dodgeState.RecoverySec);

            if (elapsed < startupEnd)
            {
                phase = DodgePhase.Startup;
                return;
            }

            if (elapsed < activeEnd)
            {
                phase = DodgePhase.Active;
                return;
            }

            if (elapsed < recoveryEnd)
            {
                phase = DodgePhase.Recovery;
                return;
            }

            phase = DodgePhase.Completed;
        }

        private void UpdateDodgeHitImportGate(in BaseDodgeState dodgeState)
        {
            ref var dodgeComponent = ref Shell.Character.Entity.Get<Core.Entity.IsDodgeComponent>();
            bool canBeImported = true;

            if (dodgeState.EnableInvulnerability)
            {
                canBeImported = !(Time.time >= dodgeComponent.InvulnerableStartTime &&
                                  Time.time < dodgeComponent.InvulnerableEndTime);
            }

            dodgeComponent.CanBeImportedToAttack = canBeImported;
        }

        private void UpdateCollisionToggle(in BaseDodgeState dodgeState)
        {
            if (!Shell.Character.Entity.Has<CollisionToggleComponent>())
            {
                return;
            }

            bool disableAgentCollision = dodgeState.DisableAgentCollisionInActive && phase == DodgePhase.Active;
            ref var collision = ref Shell.Character.Entity.Get<CollisionToggleComponent>();
            collision.Enabled = !disableAgentCollision;
        }

        private void UpdateDodgeVelocity(in BaseDodgeState dodgeState)
        {
            ref var velocityComponent = ref Shell.Character.Entity.Get<KinematicVelocityComponent>();

            switch (phase)
            {
                case DodgePhase.Startup:
                    velocityComponent.Velocity = BrakeHorizontal(velocityComponent.Velocity, dodgeState.RecoveryBraking * 0.5f);
                    break;

                case DodgePhase.Active:
                {
                    float activeSec = Mathf.Max(0.01f, dodgeState.ActiveSec);
                    float speedByDistance = Mathf.Max(0f, dodgeState.Distance) / activeSec;
                    float maxSpeed = Mathf.Max(0f, dodgeState.MaxSpeed);
                    float speed = maxSpeed > 0f ? Mathf.Min(maxSpeed, speedByDistance) : speedByDistance;
                    float vertical = dodgeState.KeepVerticalVelocity ? velocityComponent.Velocity.y : 0f;

                    Vector3 horizontal = dodgeWorldDirection * speed;
                    velocityComponent.Velocity = new Vector3(horizontal.x, vertical, horizontal.z);
                    break;
                }

                case DodgePhase.Recovery:
                    velocityComponent.Velocity = BrakeHorizontal(velocityComponent.Velocity, dodgeState.RecoveryBraking);
                    break;
            }
        }

        private static Vector3 BrakeHorizontal(Vector3 velocity, float braking)
        {
            Vector3 horizontal = new Vector3(velocity.x, 0f, velocity.z);
            horizontal = Vector3.MoveTowards(horizontal, Vector3.zero, Mathf.Max(0f, braking) * Time.deltaTime);
            return new Vector3(horizontal.x, velocity.y, horizontal.z);
        }

        private void RequestExitToLocomotion()
        {
            if (exitRequested || Shell == null || Shell.Character == null)
            {
                return;
            }

            exitRequested = true;

            if (!CharacterPhysicsSystem.IsGrounded(Shell.Character))
            {
                Shell.ChangeState<TestCharacter_Jump_SM>();
                return;
            }

            if (Shell.CharacterAction.OnPlayerMove.TryGet(out var moveEvent) &&
                moveEvent.MoveAmount > 0f &&
                moveEvent.MoveVector.sqrMagnitude > 0.0001f)
            {
                Shell.ChangeState<TestCharacter_Move_SM>();
                return;
            }

            Shell.ChangeState<TestCharacter_Idle_SM>();
        }

        private void OnExitCore()
        {
            enterInfo = default;
            phase = DodgePhase.Completed;
            elapsed = 0f;
            initialized = false;
            exitRequested = false;

            if (Shell == null || Shell.Character == null)
            {
                return;
            }

            if (Shell.Character.Entity.Has<CollisionToggleComponent>())
            {
                ref var collision = ref Shell.Character.Entity.Get<CollisionToggleComponent>();
                collision.Enabled = true;
            }

            ref var dodgeComponent = ref Shell.Character.Entity.Get<Core.Entity.IsDodgeComponent>();
            dodgeComponent.IsDodging = false;
            dodgeComponent.CanBeImportedToAttack = true;

            ArchLog.LogDebug("TestCharacter_Dodge_SM:OnExit");
        }
    }
}
