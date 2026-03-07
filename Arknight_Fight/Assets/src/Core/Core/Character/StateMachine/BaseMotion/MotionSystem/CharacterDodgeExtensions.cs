using Arch.Core.Extensions;
using Core.Core.Context;
using Core.Entity;
using Core.Graph.PhysicsWrapper;
using UnityEngine;

namespace Core.Core.StateMachine.BaseMotion
{
    public static class CharacterDodgeExtensions
    {
        public enum DodgePhase
        {
            Startup,
            Active,
            Recovery,
            Completed
        }

        private const float MinInputThreshold = 0.01f;
        private const float MinActiveDuration = 0.01f;

        public static bool CanEnter(this Character character, in BaseDodgeState dodgeState, bool isGrounded)
        {
            ref var dodgeComponent = ref character.Entity.Get<IsDodgeComponent>();
            if (Time.time < dodgeComponent.CooldownEndTime)
            {
                return false;
            }

            if (!dodgeState.AllowAirDodge && !isGrounded)
            {
                return false;
            }

            return true;
        }

        public static Vector3 ResolveWorldDodgeDirection(
            this Character character,
            Vector2 dodgeInput,
            Vector2 moveInput,
            in BaseDodgeState dodgeState)
        {
            float threshold = Mathf.Max(MinInputThreshold, dodgeState.MinInputMagnitude);
            Vector2 finalInput = dodgeInput.sqrMagnitude >= threshold * threshold ? dodgeInput : moveInput;
            if (finalInput.sqrMagnitude < threshold * threshold)
            {
                finalInput = new Vector2(0f, -1f);
            }

            Vector3 localDirection = new Vector3(finalInput.x, 0f, finalInput.y).normalized;
            return character.LocalToWorld(localDirection).normalized;
        }

        public static void ApplyRuntimeState(this Character character, in BaseDodgeState dodgeState, float now)
        {
            ref var dodgeComponent = ref character.Entity.Get<IsDodgeComponent>();

            float startup = Mathf.Max(0f, dodgeState.StartupSec);
            float active = Mathf.Max(0f, dodgeState.ActiveSec);
            float recovery = Mathf.Max(0f, dodgeState.RecoverySec);

            dodgeComponent.IsDodging = true;
            dodgeComponent.CanBeImportedToAttack = true;
            dodgeComponent.DodgeStartTime = now;
            dodgeComponent.DodgeEndTime = now + startup + active + recovery;
            dodgeComponent.InvulnerableStartTime = now + Mathf.Max(0f, dodgeState.InvulnerabilityStartSec);
            dodgeComponent.InvulnerableEndTime = now + Mathf.Max(0f, dodgeState.InvulnerabilityEndSec);
            dodgeComponent.CooldownEndTime = now + Mathf.Max(0f, dodgeState.CooldownSec);
        }

        public static DodgePhase ResolvePhase(float elapsed, in BaseDodgeState dodgeState)
        {
            float startupEnd = Mathf.Max(0f, dodgeState.StartupSec);
            float activeEnd = startupEnd + Mathf.Max(0f, dodgeState.ActiveSec);
            float recoveryEnd = activeEnd + Mathf.Max(0f, dodgeState.RecoverySec);

            if (elapsed < startupEnd)
            {
                return DodgePhase.Startup;
            }

            if (elapsed < activeEnd)
            {
                return DodgePhase.Active;
            }

            if (elapsed < recoveryEnd)
            {
                return DodgePhase.Recovery;
            }

            return DodgePhase.Completed;
        }

        public static void UpdateDodgeHitImportGate(this Character character, in BaseDodgeState dodgeState, float now)
        {
            ref var dodgeComponent = ref character.Entity.Get<IsDodgeComponent>();
            bool canBeImported = true;

            if (dodgeState.EnableInvulnerability)
            {
                canBeImported = !(now >= dodgeComponent.InvulnerableStartTime &&
                                  now < dodgeComponent.InvulnerableEndTime);
            }

            dodgeComponent.CanBeImportedToAttack = canBeImported;
        }

        public static void UpdateCollisionToggle(
            this Character character,
            in BaseDodgeState dodgeState,
            DodgePhase phase)
        {
            if (!character.Entity.Has<CollisionToggleComponent>())
            {
                return;
            }

            bool disableAgentCollision = dodgeState.DisableAgentCollisionInActive && phase == DodgePhase.Active;
            ref var collision = ref character.Entity.Get<CollisionToggleComponent>();
            collision.Enabled = !disableAgentCollision;
        }

        public static void UpdateDodgeVelocity(
            this Character character,
            in BaseDodgeState dodgeState,
            DodgePhase phase,
            Vector3 dodgeWorldDirection,
            float deltaTime)
        {
            ref var velocityComponent = ref character.Entity.Get<KinematicVelocityComponent>();

            switch (phase)
            {
                case DodgePhase.Startup:
                    velocityComponent.Velocity = BrakeHorizontal(
                        velocityComponent.Velocity,
                        dodgeState.RecoveryBraking * 0.5f,
                        deltaTime);
                    break;

                case DodgePhase.Active:
                {
                    float activeSec = Mathf.Max(MinActiveDuration, dodgeState.ActiveSec);
                    float speedByDistance = Mathf.Max(0f, dodgeState.Distance) / activeSec;
                    float maxSpeed = Mathf.Max(0f, dodgeState.MaxSpeed);
                    float speed = maxSpeed > 0f ? Mathf.Min(maxSpeed, speedByDistance) : speedByDistance;
                    float vertical = dodgeState.KeepVerticalVelocity ? velocityComponent.Velocity.y : 0f;

                    Vector3 horizontal = dodgeWorldDirection * speed;
                    velocityComponent.Velocity = new Vector3(horizontal.x, vertical, horizontal.z);
                    break;
                }

                case DodgePhase.Recovery:
                    velocityComponent.Velocity = BrakeHorizontal(
                        velocityComponent.Velocity,
                        dodgeState.RecoveryBraking,
                        deltaTime);
                    break;
            }
        }

        public static void RestorePostDodgeState(this Character character)
        {
            if (character.Entity.Has<CollisionToggleComponent>())
            {
                ref var collision = ref character.Entity.Get<CollisionToggleComponent>();
                collision.Enabled = true;
            }

            ref var dodgeComponent = ref character.Entity.Get<IsDodgeComponent>();
            dodgeComponent.IsDodging = false;
            dodgeComponent.CanBeImportedToAttack = true;
        }

        private static Vector3 BrakeHorizontal(Vector3 velocity, float braking, float deltaTime)
        {
            Vector3 horizontal = new Vector3(velocity.x, 0f, velocity.z);
            horizontal = Vector3.MoveTowards(horizontal, Vector3.zero, Mathf.Max(0f, braking) * deltaTime);
            return new Vector3(horizontal.x, velocity.y, horizontal.z);
        }
    }
}
