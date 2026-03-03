using Arch;
using Arch.Core;
using Arch.Core.Extensions;
using Attributes;
using UnityEngine;
using Core.Graph.PhysicsWrapper;
using UnityEngine.Scripting;

namespace Core.Graph.PhysicsWrapper.System
{
    /// <summary>
    /// Walkable-slope support and anti-slide constraint.
    /// </summary>
    [System]
    [Preserve]
    public class SurfaceConstraintSystem : UpdateSystem<PhysicsContactComponent, RigidbodyComponent, KinematicVelocityComponent>
    {
        private const float MoveSpeedThresholdSqr = 1e-6f;
        private const float IdleTangentLockSpeed = 0.15f;
        private const float SlopeTolerance = 0.5f;

        protected override void Run(Arch.Core.Entity entity, ref PhysicsContactComponent contact, ref RigidbodyComponent body, ref KinematicVelocityComponent velocity)
        {
            if (body.Mass <= 0f)
            {
                return;
            }

            if (!contact.State.IsGrounded)
            {
                return;
            }

            Vector3 n = contact.State.GroundNormal.normalized;
            if (n.sqrMagnitude < 1e-6f)
            {
                return;
            }

            float slopeLimit = 89f;
            if (entity.Has<PhysicsProbeComponent>())
            {
                slopeLimit = entity.Get<PhysicsProbeComponent>().Config.SlopeLimit;
            }

            if (contact.State.GroundSlope > slopeLimit + SlopeTolerance)
            {
                return;
            }

            // Keep contact stable: cancel gravity normal and gravity tangent on walkable slopes.
            Vector3 gravityForce = Physics.gravity * body.Mass;
            Vector3 gravityNormal = Vector3.Project(gravityForce, n);
            Vector3 gravityTangent = gravityForce - gravityNormal;
            body.AccumulatedForce -= gravityNormal;
            body.AccumulatedForce -= gravityTangent;

            // Remove force pressing into the surface.
            float fN = Vector3.Dot(body.AccumulatedForce, n);
            if (fN < 0f)
            {
                body.AccumulatedForce -= n * fN;
            }

            // Decompose horizontal movement to the slope tangent.
            Vector3 horizontalVelocity = Vector3.ProjectOnPlane(velocity.Velocity, Vector3.up);
            if (horizontalVelocity.sqrMagnitude > MoveSpeedThresholdSqr)
            {
                velocity.Velocity = Vector3.ProjectOnPlane(horizontalVelocity, n);
            }
            else
            {
                // When almost idle, lock tiny tangent drift so gravity does not cause sliding.
                Vector3 tangentVelocity = Vector3.ProjectOnPlane(velocity.Velocity, n);
                if (tangentVelocity.sqrMagnitude < IdleTangentLockSpeed * IdleTangentLockSpeed)
                {
                    velocity.Velocity -= tangentVelocity;
                }
            }

            // Final safety: keep velocity from pushing into the ground.
            float vN = Vector3.Dot(velocity.Velocity, n);
            if (vN < 0f)
            {
                velocity.Velocity -= n * vN;
            }
        }
    }
}
