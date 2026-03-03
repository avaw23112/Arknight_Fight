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
    /// Remove movement components that push into blocking walls.
    /// </summary>
    [System]
    [Preserve]
    public class WallConstraintSystem : UpdateSystem<PhysicsContactComponent, KinematicVelocityComponent, KinematicDeltaComponent>
    {
        private const float SlopeTolerance = 0.5f;

        protected override void Run(Arch.Core.Entity entity, ref PhysicsContactComponent contact, ref KinematicVelocityComponent velocity, ref KinematicDeltaComponent delta)
        {
            if (!contact.State.HasWall)
            {
                return;
            }

            float slopeLimit = 89f;
            if (entity.Has<PhysicsProbeComponent>())
            {
                slopeLimit = entity.Get<PhysicsProbeComponent>().Config.SlopeLimit;
            }

            // Walkable slopes are handled by surface constraint and should not be treated as walls.
            if (contact.State.IsGrounded && contact.State.GroundSlope <= slopeLimit + SlopeTolerance)
            {
                return;
            }

            Vector3 normal = contact.State.WallNormal;
            Vector3 intoDir = -normal;

            float vInto = Vector3.Dot(velocity.Velocity, intoDir);
            if (vInto > 0f)
            {
                velocity.Velocity = Vector3.ProjectOnPlane(velocity.Velocity, normal);
            }

            float dInto = Vector3.Dot(delta.Delta, intoDir);
            if (dInto > 0f)
            {
                delta.Delta = Vector3.ProjectOnPlane(delta.Delta, normal);
            }
        }
    }
}
