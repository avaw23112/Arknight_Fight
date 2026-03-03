using Arch.Core.Extensions;
using Core.Graph.PhysicsWrapper;
using Core.InputSystem.CharacterControlEvent;
using UnityEngine;

namespace Assets.HotFix.Test.CharacterTest.Character
{
    public static class CharacterMoveSystem
    {
        private const float AnimationSmoothTime = 0.1f;
        private const float InputEpsilon = 0.0001f;

        public static void CrouchMove(
            Core.Entity.Character character,
            Vector3 localInput,
            float localInputAmount,
            ref Vector3 localSmoothVelocity,
            ref Vector3 localCurrentVelocity)
        {
            var movementState = character.StateMachineShell.Character.BaseMovementState.GetFinal();
            float finalSpeed = ResolveMoveSpeed(character, movementState.CrouchSpeed);
            ApplyGroundMove(character, localInput, finalSpeed, "CrouchMove", ref localSmoothVelocity, ref localCurrentVelocity);
        }

        public static void Move(
            Core.Entity.Character character,
            Vector3 localInput,
            float localInputAmount,
            ref Vector3 localSmoothVelocity,
            ref Vector3 localCurrentVelocity)
        {
            var movementState = character.StateMachineShell.Character.BaseMovementState.GetFinal();
            float finalSpeed = ResolveMoveSpeed(character, movementState.MoveSpeed);
            ApplyGroundMove(character, localInput, finalSpeed, "Move", ref localSmoothVelocity, ref localCurrentVelocity);
        }
        
        /// <summary>
        /// 将最新的移动方向作为起跳的方向
        /// </summary>
        /// <param name="character"></param>
        /// <param name="isGrounded"></param>
        /// <param name="hasMoveEvent"></param>
        /// <param name="moveEvent"></param>
        /// <param name="airHorizontalVelocity"></param>
        public static void InitializeAirHorizontalVelocity(
            Core.Entity.Character character,
            bool isGrounded,
            bool hasMoveEvent,
            in LocalPlayerMoveEvent moveEvent,
            ref Vector3 airHorizontalVelocity)
        {
            ref var velocityComponent = ref character.Entity.Get<KinematicVelocityComponent>();
            Vector3 velocity = velocityComponent.Velocity;
            airHorizontalVelocity = new Vector3(velocity.x, 0f, velocity.z);

            if (isGrounded && airHorizontalVelocity.sqrMagnitude <= InputEpsilon && hasMoveEvent && HasMoveInput(moveEvent))
            {
                var movementState = character.StateMachineShell.Character.BaseMovementState.GetFinal();
                float finalSpeed = ResolveMoveSpeed(character, movementState.MoveSpeed);
                Vector3 worldMoveDir = character.LocalToWorld(ToLocalInput(moveEvent.MoveVector));
                airHorizontalVelocity = worldMoveDir * finalSpeed;
            }

            velocity.x = airHorizontalVelocity.x;
            velocity.z = airHorizontalVelocity.z;
            velocityComponent.Velocity = velocity;
        }
        
        /// <summary>
        /// 空中移动带有阻力关系，移动不会立马反馈
        /// </summary>
        /// <param name="character"></param>
        /// <param name="moveEvent"></param>
        /// <param name="airControlAcceleration"></param>
        /// <param name="airControlDeceleration"></param>
        /// <param name="airHorizontalVelocity"></param>
        /// <param name="localSmoothVelocity"></param>
        /// <param name="localCurrentVelocity"></param>
        public static void AirMove(
            Core.Entity.Character character,
            in LocalPlayerMoveEvent moveEvent,
            float airControlAcceleration,
            float airControlDeceleration,
            ref Vector3 airHorizontalVelocity,
            ref Vector3 localSmoothVelocity,
            ref Vector3 localCurrentVelocity)
        {
            var movementState = character.StateMachineShell.Character.BaseMovementState.GetFinal();
            float finalSpeed = ResolveMoveSpeed(character, movementState.MoveSpeed);

            Vector3 targetHorizontalVelocity = Vector3.zero;
            if (HasMoveInput(moveEvent))
            {
                Vector3 worldMoveDir = character.LocalToWorld(ToLocalInput(moveEvent.MoveVector));
                targetHorizontalVelocity = worldMoveDir * finalSpeed;
            }

            float acceleration = targetHorizontalVelocity.sqrMagnitude > 0f ? airControlAcceleration : airControlDeceleration;
            airHorizontalVelocity = Vector3.MoveTowards(airHorizontalVelocity, targetHorizontalVelocity, acceleration * Time.deltaTime);

            ApplyWorldPlanarVelocity(character, airHorizontalVelocity);
            UpdateAnimationByWorldVelocity(character, airHorizontalVelocity, ref localSmoothVelocity, ref localCurrentVelocity);
        }

        private static float ResolveMoveSpeed(Core.Entity.Character character, float baseSpeed)
        {
            float finalSpeed = baseSpeed;
            character.StateMachineShell.CharacterSMHook.OnMove.Invoke(baseSpeed, ref finalSpeed);
            return finalSpeed;
        }

        private static void ApplyGroundMove(
            Core.Entity.Character character,
            Vector3 localInput,
            float finalSpeed,
            string animationState,
            ref Vector3 localSmoothVelocity,
            ref Vector3 localCurrentVelocity)
        {
            Vector3 worldMoveDir = character.LocalToWorld(localInput);
            Vector3 worldVelocity = worldMoveDir * finalSpeed;
            ApplyWorldPlanarVelocity(character, worldVelocity);

            Vector3 targetLocalVelocity = localInput * finalSpeed;
            UpdateAnimation(character, targetLocalVelocity, ref localSmoothVelocity, ref localCurrentVelocity);

            float animationSpeed = finalSpeed / 3f;
            character.AnimationController.ApplyStateSpeed(0, animationState, speed: animationSpeed, true);
        }

        private static void ApplyWorldPlanarVelocity(Core.Entity.Character character, Vector3 worldVelocity)
        {
            ref var velocityComponent = ref character.Entity.Get<KinematicVelocityComponent>();
            velocityComponent.Velocity = new Vector3(worldVelocity.x, velocityComponent.Velocity.y, worldVelocity.z);
        }

        private static void UpdateAnimationByWorldVelocity(
            Core.Entity.Character character,
            Vector3 worldVelocity,
            ref Vector3 localSmoothVelocity,
            ref Vector3 localCurrentVelocity)
        {
            Vector3 targetLocalVelocity = character.WorldToLocal(worldVelocity);
            UpdateAnimation(character, targetLocalVelocity, ref localSmoothVelocity, ref localCurrentVelocity);
        }

        private static void UpdateAnimation(
            Core.Entity.Character character,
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

        private static Vector3 ToLocalInput(Vector2 moveVector)
        {
            return new Vector3(moveVector.x, 0f, moveVector.y);
        }

        private static bool HasMoveInput(in LocalPlayerMoveEvent moveEvent)
        {
            return moveEvent.MoveAmount > 0f && moveEvent.MoveVector != Vector2.zero;
        }
    }
}
