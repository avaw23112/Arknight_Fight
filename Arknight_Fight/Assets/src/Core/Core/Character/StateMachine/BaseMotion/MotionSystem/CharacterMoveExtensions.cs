using Arch.Core.Extensions;
using Core.Entity;
using Core.Graph.PhysicsWrapper;
using Core.InputSystem.CharacterControlEvent;
using UnityEngine;

namespace Core.Core.StateMachine.BaseMotion
{
    public static class CharacterMoveExtensions
    {
        private const float AnimationSmoothTime = 0.1f;
        private const float InputEpsilon = 0.0001f;

        public static void CrouchMove(
            this Character character,
            Vector3 localInput,
            float localInputAmount,
            ref Vector3 localSmoothVelocity,
            ref Vector3 localCurrentVelocity)
        {
            var movementState = character.StateMachineShell.Character.BaseMovementState.GetFinal();
            float finalSpeed = character.ResolveMoveSpeed(movementState.CrouchSpeed);
            character.ApplyGroundMove(localInput, finalSpeed, "CouchMove", ref localSmoothVelocity, ref localCurrentVelocity);
        }

        public static void Move(
            this Character character,
            Vector3 localInput,
            float localInputAmount,
            ref Vector3 localSmoothVelocity,
            ref Vector3 localCurrentVelocity)
        {
            var movementState = character.StateMachineShell.Character.BaseMovementState.GetFinal();
            float finalSpeed = character.ResolveMoveSpeed(movementState.MoveSpeed);
            character.ApplyGroundMove(localInput, finalSpeed, "Move", ref localSmoothVelocity, ref localCurrentVelocity);
        }

        public static void InitializeAirHorizontalVelocity(
            this Character character,
            bool isGrounded,
            bool hasMoveEvent,
            in LocalPlayerMoveEvent moveEvent,
            ref Vector3 airHorizontalVelocity)
        {
            ref var velocityComponent = ref character.Entity.Get<KinematicVelocityComponent>();
            Vector3 velocity = velocityComponent.Velocity;
            airHorizontalVelocity = new Vector3(velocity.x, 0f, velocity.z);

            if (isGrounded &&
                airHorizontalVelocity.sqrMagnitude <= InputEpsilon &&
                hasMoveEvent &&
                CharacterLocomotionExtensions.HasMoveInput(moveEvent))
            {
                var movementState = character.StateMachineShell.Character.BaseMovementState.GetFinal();
                float finalSpeed = character.ResolveMoveSpeed(movementState.MoveSpeed);
                Vector3 worldMoveDir = character.LocalToWorld(CharacterLocomotionExtensions.ToLocalInput(moveEvent));
                airHorizontalVelocity = worldMoveDir * finalSpeed;
            }

            velocity.x = airHorizontalVelocity.x;
            velocity.z = airHorizontalVelocity.z;
            velocityComponent.Velocity = velocity;
        }

        public static void AirMove(
            this Character character,
            in LocalPlayerMoveEvent moveEvent,
            float airControlAcceleration,
            float airControlDeceleration,
            ref Vector3 airHorizontalVelocity,
            ref Vector3 localSmoothVelocity,
            ref Vector3 localCurrentVelocity)
        {
            var movementState = character.StateMachineShell.Character.BaseMovementState.GetFinal();
            float finalSpeed = character.ResolveMoveSpeed(movementState.MoveSpeed);

            Vector3 targetHorizontalVelocity = Vector3.zero;
            if (CharacterLocomotionExtensions.HasMoveInput(moveEvent))
            {
                Vector3 worldMoveDir = character.LocalToWorld(CharacterLocomotionExtensions.ToLocalInput(moveEvent));
                targetHorizontalVelocity = worldMoveDir * finalSpeed;
            }

            float acceleration = targetHorizontalVelocity.sqrMagnitude > 0f ? airControlAcceleration : airControlDeceleration;
            airHorizontalVelocity = Vector3.MoveTowards(airHorizontalVelocity, targetHorizontalVelocity, acceleration * Time.deltaTime);

            character.ApplyWorldPlanarVelocity(airHorizontalVelocity);
            character.UpdateAnimationByWorldVelocity(airHorizontalVelocity, ref localSmoothVelocity, ref localCurrentVelocity);
        }

        private static float ResolveMoveSpeed(this Character character, float baseSpeed)
        {
            float finalSpeed = baseSpeed;
            character.StateMachineShell.CharacterSMHook.OnMove.Invoke(baseSpeed, ref finalSpeed);
            return finalSpeed;
        }

        private static void ApplyGroundMove(
            this Character character,
            Vector3 localInput,
            float finalSpeed,
            string animationState,
            ref Vector3 localSmoothVelocity,
            ref Vector3 localCurrentVelocity)
        {
            Vector3 worldMoveDir = character.LocalToWorld(localInput);
            Vector3 worldVelocity = worldMoveDir * finalSpeed;
            character.ApplyWorldPlanarVelocity(worldVelocity);

            Vector3 targetLocalVelocity = localInput * finalSpeed;
            character.UpdateAnimation(targetLocalVelocity, ref localSmoothVelocity, ref localCurrentVelocity);

            float animationSpeed = finalSpeed / 3f;
            character.AnimationController.ApplyStateSpeed(0, animationState, speed: animationSpeed, true);
        }

        private static void ApplyWorldPlanarVelocity(this Character character, Vector3 worldVelocity)
        {
            ref var velocityComponent = ref character.Entity.Get<KinematicVelocityComponent>();
            velocityComponent.Velocity = new Vector3(worldVelocity.x, velocityComponent.Velocity.y, worldVelocity.z);
        }

        private static void UpdateAnimationByWorldVelocity(
            this Character character,
            Vector3 worldVelocity,
            ref Vector3 localSmoothVelocity,
            ref Vector3 localCurrentVelocity)
        {
            Vector3 targetLocalVelocity = character.WorldToLocal(worldVelocity);
            character.UpdateAnimation(targetLocalVelocity, ref localSmoothVelocity, ref localCurrentVelocity);
        }

        private static void UpdateAnimation(
            this Character character,
            Vector3 targetLocalVelocity,
            ref Vector3 localSmoothVelocity,
            ref Vector3 localCurrentVelocity)
        {
            if (localCurrentVelocity == Vector3.zero)
            {
                localCurrentVelocity = targetLocalVelocity;
            }
            else
            {
                localCurrentVelocity = Vector3.SmoothDamp(
                    localCurrentVelocity,
                    targetLocalVelocity,
                    ref localSmoothVelocity,
                    AnimationSmoothTime);
            }

            character.AnimationController.SetFloat("HorizontalSpeed", localCurrentVelocity.x);
            character.AnimationController.SetFloat("VerticalSpeed", localCurrentVelocity.z);
        }
    }
}
