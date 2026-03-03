using UnityEngine;

namespace Core.Graph.PhysicsWrapper
{
    /// <summary>
    /// Stateless physics contact sampler. It only queries contact features and writes results for ECS systems.
    /// </summary>
    public static class PhysicsContactSampler
    {
        private static readonly RaycastHit[] stepHitBuffer = new RaycastHit[8];
        private static readonly RaycastHit[] wallHitBuffer = new RaycastHit[8];

        /// <summary>
        /// Sample a capsule contact state.
        /// moveDirection/moveLength are used for wall/step probing.
        /// </summary>
        public static PhysicsContactState SampleCapsule(
            Vector3 position,
            Quaternion rotation,
            in PhysicsProbeConfig config,
            Vector3 moveDirection,
            float moveLength)
        {
            var state = new PhysicsContactState
            {
                LastSamplePosition = position,
                LastSampleRotation = rotation
            };

            Vector3 up = rotation * Vector3.up;

            float halfHeight = Mathf.Max(config.CapsuleHeight * 0.5f - config.CapsuleRadius, 0f);
            Vector3 top = position + up * halfHeight;
            Vector3 bottom = position - up * halfHeight;
            float sampleRadius = Mathf.Max(config.CapsuleRadius - config.SkinWidth, 0.01f);

            SampleGround(ref state, top, bottom, sampleRadius, up, in config);
            SampleCeiling(ref state, top, bottom, sampleRadius, up, in config);
            SampleWall(ref state, top, bottom, sampleRadius, up, moveDirection, moveLength, in config);
            SampleStep(ref state, top, bottom, sampleRadius, up, moveDirection, moveLength, in config);

            return state;
        }

        private static void SampleGround(
            ref PhysicsContactState state,
            Vector3 top,
            Vector3 bottom,
            float radius,
            Vector3 up,
            in PhysicsProbeConfig config)
        {
            float distance = config.VerticalCheckDistance + config.SkinWidth;
            if (Physics.CapsuleCast(top, bottom, radius, -up, out var hit, distance, config.CollisionMask, config.TriggerInteraction))
            {
                state.IsGrounded = true;
                state.GroundNormal = hit.normal;
                state.GroundDistance = hit.distance - config.SkinWidth;
                state.GroundSlope = Vector3.Angle(hit.normal, up);
            }
            else
            {
                state.IsGrounded = false;
                state.GroundNormal = up;
                state.GroundDistance = distance;
                state.GroundSlope = 90f;
            }
        }

        private static void SampleCeiling(
            ref PhysicsContactState state,
            Vector3 top,
            Vector3 bottom,
            float radius,
            Vector3 up,
            in PhysicsProbeConfig config)
        {
            float distance = config.VerticalCheckDistance;
            if (Physics.CapsuleCast(top, bottom, radius, up, out var hit, distance, config.CollisionMask, config.TriggerInteraction))
            {
                state.HasCeiling = true;
                state.CeilingNormal = hit.normal;
                state.CeilingDistance = hit.distance - config.SkinWidth;
            }
            else
            {
                state.HasCeiling = false;
                state.CeilingNormal = -up;
                state.CeilingDistance = distance;
            }
        }

        private static void SampleWall(
            ref PhysicsContactState state,
            Vector3 top,
            Vector3 bottom,
            float radius,
            Vector3 up,
            Vector3 moveDir,
            float moveLength,
            in PhysicsProbeConfig config)
        {
            if (moveDir.sqrMagnitude < 1e-6f)
            {
                state.HasWall = false;
                state.WallNormal = Vector3.zero;
                state.WallDistance = 0f;
                state.WallAngle = 0f;
                return;
            }

            Vector3 dir = moveDir.normalized;
            float distance = moveLength + config.ForwardCheckDistance + config.SkinWidth;
            int hitCount = Physics.CapsuleCastNonAlloc(
                top,
                bottom,
                radius,
                dir,
                wallHitBuffer,
                distance,
                config.CollisionMask,
                config.TriggerInteraction);

            if (hitCount <= 0)
            {
                state.HasWall = false;
                state.WallNormal = Vector3.zero;
                state.WallDistance = 0f;
                state.WallAngle = 0f;
                return;
            }

            float walkableSlopeLimit = Mathf.Clamp(config.SlopeLimit, 0f, 89.9f) + 0.5f;
            bool foundBlockingSurface = false;
            float bestDistance = float.MaxValue;

            for (int i = 0; i < hitCount; i++)
            {
                var hit = wallHitBuffer[i];
                if (hit.collider == null)
                {
                    continue;
                }

                // Ignore walkable slopes in wall probing.
                float slope = Vector3.Angle(hit.normal, up);
                if (slope <= walkableSlopeLimit)
                {
                    continue;
                }

                float hitDistance = hit.distance - config.SkinWidth;
                if (hitDistance < bestDistance)
                {
                    bestDistance = hitDistance;
                    foundBlockingSurface = true;
                    state.WallNormal = hit.normal;
                    state.WallDistance = hitDistance;
                    state.WallAngle = Vector3.Angle(-hit.normal, dir);
                }
            }

            if (!foundBlockingSurface)
            {
                state.HasWall = false;
                state.WallNormal = Vector3.zero;
                state.WallDistance = 0f;
                state.WallAngle = 0f;
                return;
            }

            state.HasWall = true;
        }

        private static void SampleStep(
            ref PhysicsContactState state,
            Vector3 top,
            Vector3 bottom,
            float radius,
            Vector3 up,
            Vector3 moveDir,
            float moveLength,
            in PhysicsProbeConfig config)
        {
            if (moveDir.sqrMagnitude < 1e-6f || !state.HasWall)
            {
                state.HasStep = false;
                state.StepHeight = 0f;
                return;
            }

            Vector3 dir = moveDir.normalized;
            Vector3 offset = up * (config.StepOffset + config.SkinWidth);
            int hitCount = Physics.CapsuleCastNonAlloc(
                top + offset,
                bottom + offset,
                radius,
                dir,
                stepHitBuffer,
                moveLength + config.ForwardCheckDistance,
                config.CollisionMask,
                config.TriggerInteraction);

            if (hitCount <= 0)
            {
                state.HasStep = false;
                state.StepHeight = 0f;
                return;
            }

            for (int i = 0; i < hitCount; i++)
            {
                var hit = stepHitBuffer[i];
                if (hit.collider == null)
                {
                    continue;
                }

                float height = Vector3.Project(hit.point - bottom, up).magnitude;
                if (height <= config.StepOffset + 0.01f)
                {
                    state.HasStep = true;
                    state.StepHeight = height;
                    return;
                }
            }

            state.HasStep = false;
            state.StepHeight = 0f;
        }
    }
}
