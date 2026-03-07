using Arch.Core.Extensions;
using Core.Entity;
using Core.Graph.PhysicsWrapper;
using UnityEngine;

namespace Core.Core.StateMachine.BaseMotion
{
    public static class CharacterJumpExtensions
    {
        private const float MinJumpHeight = 0.05f;
        private const float MinGravityY = -0.01f;
        private const float DefaultGravityY = -9.81f;

        public static void ApplyJumpImpulse(this Character character, float minMassEpsilon, float minDeltaTimeEpsilon)
        {
            var movementState = character.BaseMovementState.GetFinal();
            float gravityY = ResolveGravityY(character);
            float jumpHeight = Mathf.Max(MinJumpHeight, movementState.JumpHeightAmount);
            float jumpVelocity = Mathf.Sqrt(2f * Mathf.Abs(gravityY) * jumpHeight);

            ref var velocityComponent = ref character.Entity.Get<KinematicVelocityComponent>();
            ref var body = ref character.Entity.Get<RigidbodyComponent>();

            float mass = Mathf.Max(minMassEpsilon, body.Mass);
            float dt = Mathf.Max(minDeltaTimeEpsilon, Time.deltaTime);
            float requiredDeltaV = Mathf.Max(0f, jumpVelocity - velocityComponent.Velocity.y);
            float jumpForceY = requiredDeltaV * mass / dt;
            body.AccumulatedForce += Vector3.up * jumpForceY;
        }

        private static float ResolveGravityY(Character character)
        {
            float gravityY = Physics.gravity.y;
            if (character.Entity.Has<GravityComponent>())
            {
                var gravity = character.Entity.Get<GravityComponent>();
                if (gravity.Enabled)
                {
                    gravityY = gravity.Gravity.y * gravity.GravityScale;
                }
            }

            if (gravityY >= MinGravityY)
            {
                return DefaultGravityY;
            }

            return gravityY;
        }
    }
}
