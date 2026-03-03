using UnityEngine;

namespace Core.Graph.PhysicsWrapper
{
    /// <summary>
    /// 纯采样器：仅查询接触信息，不直接修改位移或速度。
    /// </summary>
    public static class PhysicsContactSampler
    {
        private const float MinProbeMoveDistance = 0.001f;
        private const float ForwardLookAheadScale = 2f;
        private const float WalkableSlopeTolerance = 0.5f;
        private const float MinStepHeight = 0.01f;

        private static readonly RaycastHit[] groundHitBuffer = new RaycastHit[8];
        private static readonly RaycastHit[] ceilingHitBuffer = new RaycastHit[8];
        private static readonly RaycastHit[] wallHitBuffer = new RaycastHit[8];
        private static readonly RaycastHit[] stepHitBuffer = new RaycastHit[8];
        private static readonly RaycastHit[] stepDownHitBuffer = new RaycastHit[8];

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
            Vector3 center = position + rotation * config.CapsuleCenter;

            float halfHeight = Mathf.Max(config.CapsuleHeight * 0.5f - config.CapsuleRadius, 0f);
            Vector3 top = center + up * halfHeight;
            Vector3 bottom = center - up * halfHeight;
            float sampleRadius = Mathf.Max(config.CapsuleRadius - config.SkinWidth, 0.01f);

            int collisionMask = config.CollisionMask.value;
            int groundMask = ResolveMask(config.GroundMask, collisionMask);
            int ceilingMask = ResolveMask(config.CeilingMask, collisionMask);
            int wallMask = ResolveMask(config.WallMask, collisionMask);
            int stepMask = ResolveMask(config.StepMask, groundMask);

            // 可站立面（Ground + Step）统一参与接地/坡面管理。
            int walkableMask = CombineMasks(groundMask, stepMask);
            // 墙面探测同时查看显式 Wall 层和“可站立层里的不可走法线面”。
            int wallProbeMask = CombineMasks(wallMask, walkableMask);
            // 台阶探测只在离散层触发；未配置时退化到 walkableMask。
            int stepProbeMask = stepMask != 0 ? stepMask : walkableMask;

            SampleGround(ref state, top, bottom, sampleRadius, up, walkableMask, in config);
            SampleCeiling(ref state, top, bottom, sampleRadius, up, ceilingMask, in config);
            SampleWall(ref state, top, bottom, sampleRadius, up, moveDirection, moveLength, wallProbeMask, wallMask, walkableMask, in config);
            SampleStep(ref state, top, bottom, sampleRadius, up, moveDirection, moveLength, stepProbeMask, walkableMask, in config);

            return state;
        }

        private static void SampleGround(
            ref PhysicsContactState state,
            Vector3 top,
            Vector3 bottom,
            float radius,
            Vector3 up,
            int groundMask,
            in PhysicsProbeConfig config)
        {
            float distance = config.VerticalCheckDistance + config.SkinWidth;
            int hitCount = Physics.CapsuleCastNonAlloc(
                top,
                bottom,
                radius,
                -up,
                groundHitBuffer,
                distance,
                groundMask,
                config.TriggerInteraction);

            if (TryGetClosestHit(groundHitBuffer, hitCount, config.IgnoreColliderInstanceId, out var hit))
            {
                float groundDistance = Mathf.Max(0f, hit.distance - config.SkinWidth);
                float groundedThreshold = Mathf.Max(config.GroundedDistanceThreshold, config.SkinWidth);
                float slope = Vector3.Angle(hit.normal, up);
                float walkableSlopeLimit = GetWalkableSlopeLimit(config);

                state.GroundNormal = hit.normal;
                state.GroundDistance = groundDistance;
                state.GroundSlope = slope;
                state.IsGrounded = groundDistance <= groundedThreshold && slope <= walkableSlopeLimit;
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
            int ceilingMask,
            in PhysicsProbeConfig config)
        {
            float distance = config.VerticalCheckDistance;
            int hitCount = Physics.CapsuleCastNonAlloc(
                top,
                bottom,
                radius,
                up,
                ceilingHitBuffer,
                distance,
                ceilingMask,
                config.TriggerInteraction);

            if (TryGetClosestHit(ceilingHitBuffer, hitCount, config.IgnoreColliderInstanceId, out var hit))
            {
                state.HasCeiling = true;
                state.CeilingNormal = hit.normal;
                state.CeilingDistance = Mathf.Max(0f, hit.distance - config.SkinWidth);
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
            int wallProbeMask,
            int wallLayerMask,
            int walkableMask,
            in PhysicsProbeConfig config)
        {
            if (moveDir.sqrMagnitude < 1e-6f || moveLength <= MinProbeMoveDistance)
            {
                state.HasWall = false;
                state.WallNormal = Vector3.zero;
                state.WallDistance = 0f;
                state.WallAngle = 0f;
                return;
            }

            Vector3 dir = moveDir.normalized;
            float lookAhead = Mathf.Min(config.ForwardCheckDistance, moveLength * ForwardLookAheadScale);
            float distance = moveLength + lookAhead + config.SkinWidth;

            int hitCount = Physics.CapsuleCastNonAlloc(
                top,
                bottom,
                radius,
                dir,
                wallHitBuffer,
                distance,
                wallProbeMask,
                config.TriggerInteraction);

            if (hitCount <= 0)
            {
                state.HasWall = false;
                state.WallNormal = Vector3.zero;
                state.WallDistance = 0f;
                state.WallAngle = 0f;
                return;
            }

            float walkableSlopeLimit = GetWalkableSlopeLimit(config);
            float bestDistance = float.MaxValue;
            bool foundBlockingSurface = false;

            for (int i = 0; i < hitCount; i++)
            {
                var hit = wallHitBuffer[i];
                if (IsIgnoredHit(hit, config.IgnoreColliderInstanceId))
                {
                    continue;
                }

                float slope = Vector3.Angle(hit.normal, up);
                int hitLayer = hit.collider.gameObject.layer;
                bool fromWallLayer = IsLayerInMask(hitLayer, wallLayerMask);
                bool fromWalkableLayer = IsLayerInMask(hitLayer, walkableMask);

                bool isBlocking = fromWallLayer || (fromWalkableLayer && slope > walkableSlopeLimit);
                if (!isBlocking)
                {
                    continue;
                }

                float hitDistance = Mathf.Max(0f, hit.distance - config.SkinWidth);
                if (hitDistance >= bestDistance)
                {
                    continue;
                }

                bestDistance = hitDistance;
                foundBlockingSurface = true;
                state.WallNormal = hit.normal;
                state.WallDistance = hitDistance;
                state.WallAngle = Vector3.Angle(-hit.normal, dir);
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
            int stepProbeMask,
            int walkableMask,
            in PhysicsProbeConfig config)
        {
            if (moveDir.sqrMagnitude < 1e-6f || moveLength <= MinProbeMoveDistance || config.StepOffset <= 0f)
            {
                state.HasStep = false;
                state.StepHeight = 0f;
                return;
            }

            Vector3 dir = moveDir.normalized;
            float lookAhead = Mathf.Min(config.ForwardCheckDistance, moveLength * ForwardLookAheadScale);
            float forwardDistance = moveLength + lookAhead + config.SkinWidth;
            float walkableSlopeLimit = GetWalkableSlopeLimit(config);

            // 第一步：前方低位命中一个“不可走面”，才有必要尝试踏步。
            int hitCount = Physics.CapsuleCastNonAlloc(
                top,
                bottom,
                radius,
                dir,
                stepHitBuffer,
                forwardDistance,
                stepProbeMask,
                config.TriggerInteraction);

            if (!TryGetClosestBlockingHit(stepHitBuffer, hitCount, up, walkableSlopeLimit, config.IgnoreColliderInstanceId, out var obstacleHit))
            {
                state.HasStep = false;
                state.StepHeight = 0f;
                return;
            }

            // 第二步：在障碍前上方做下探，寻找可站立落点（由 Ground/Step 管理）。
            float probeForward = Mathf.Max(obstacleHit.distance + config.SkinWidth, radius + config.SkinWidth);
            Vector3 downProbeStart = bottom + dir * probeForward + up * (config.StepOffset + config.SkinWidth);
            float downDistance = config.StepOffset + config.VerticalCheckDistance + config.SkinWidth;

            int downHitCount = Physics.RaycastNonAlloc(
                downProbeStart,
                -up,
                stepDownHitBuffer,
                downDistance,
                walkableMask,
                config.TriggerInteraction);

            if (!TryGetClosestWalkableHit(stepDownHitBuffer, downHitCount, up, walkableSlopeLimit, config.IgnoreColliderInstanceId, out var landingHit))
            {
                state.HasStep = false;
                state.StepHeight = 0f;
                return;
            }

            float landingHeight = Vector3.Dot(landingHit.point - bottom, up);
            float stepHeight = Mathf.Clamp(landingHeight - config.SkinWidth, 0f, config.StepOffset);
            if (stepHeight < MinStepHeight)
            {
                state.HasStep = false;
                state.StepHeight = 0f;
                return;
            }

            state.HasStep = true;
            state.StepHeight = stepHeight;
        }

        private static float GetWalkableSlopeLimit(in PhysicsProbeConfig config)
        {
            return Mathf.Clamp(config.SlopeLimit, 0f, 89.9f) + WalkableSlopeTolerance;
        }

        private static bool TryGetClosestHit(RaycastHit[] buffer, int hitCount, int ignoreColliderInstanceId, out RaycastHit closestHit)
        {
            closestHit = default;
            float closestDistance = float.MaxValue;
            bool found = false;

            for (int i = 0; i < hitCount; i++)
            {
                var hit = buffer[i];
                if (IsIgnoredHit(hit, ignoreColliderInstanceId))
                {
                    continue;
                }

                if (hit.distance >= closestDistance)
                {
                    continue;
                }

                closestDistance = hit.distance;
                closestHit = hit;
                found = true;
            }

            return found;
        }

        private static bool TryGetClosestBlockingHit(
            RaycastHit[] buffer,
            int hitCount,
            Vector3 up,
            float walkableSlopeLimit,
            int ignoreColliderInstanceId,
            out RaycastHit closestHit)
        {
            closestHit = default;
            float bestDistance = float.MaxValue;
            bool found = false;

            for (int i = 0; i < hitCount; i++)
            {
                var hit = buffer[i];
                if (IsIgnoredHit(hit, ignoreColliderInstanceId))
                {
                    continue;
                }

                float slope = Vector3.Angle(hit.normal, up);
                if (slope <= walkableSlopeLimit)
                {
                    continue;
                }

                if (hit.distance >= bestDistance)
                {
                    continue;
                }

                bestDistance = hit.distance;
                closestHit = hit;
                found = true;
            }

            return found;
        }

        private static bool TryGetClosestWalkableHit(
            RaycastHit[] buffer,
            int hitCount,
            Vector3 up,
            float walkableSlopeLimit,
            int ignoreColliderInstanceId,
            out RaycastHit closestHit)
        {
            closestHit = default;
            float bestDistance = float.MaxValue;
            bool found = false;

            for (int i = 0; i < hitCount; i++)
            {
                var hit = buffer[i];
                if (IsIgnoredHit(hit, ignoreColliderInstanceId))
                {
                    continue;
                }

                float slope = Vector3.Angle(hit.normal, up);
                if (slope > walkableSlopeLimit)
                {
                    continue;
                }

                if (hit.distance >= bestDistance)
                {
                    continue;
                }

                bestDistance = hit.distance;
                closestHit = hit;
                found = true;
            }

            return found;
        }

        private static bool IsIgnoredHit(in RaycastHit hit, int ignoreColliderInstanceId)
        {
            if (hit.collider == null)
            {
                return true;
            }

            if (ignoreColliderInstanceId == 0)
            {
                return false;
            }

            return hit.collider.GetInstanceID() == ignoreColliderInstanceId;
        }

        private static int ResolveMask(LayerMask specificMask, int fallbackMask)
        {
            return specificMask.value != 0 ? specificMask.value : fallbackMask;
        }

        private static int CombineMasks(int maskA, int maskB)
        {
            return maskA | maskB;
        }

        private static bool IsLayerInMask(int layer, int mask)
        {
            return (mask & (1 << layer)) != 0;
        }
    }
}
