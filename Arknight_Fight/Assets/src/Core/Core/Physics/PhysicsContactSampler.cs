using UnityEngine;

namespace Core.Graph.PhysicsWrapper
{
    /// <summary>
    /// 纯静态采样器：利用 Unity Physics 采样接触特征，但不驱动物理。
    /// 可在 ECS 系统中调用，将结果写回组件。
    /// </summary>
    public static class PhysicsContactSampler
    {
        // 复用缓冲，避免 GC
        private static readonly RaycastHit[] hitBuffer = new RaycastHit[8];

        /// <summary>
        /// 对胶囊体执行一次环境采样。
        /// moveDirection/length 用于墙体检测，可传入期望位移方向。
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
            SampleWall(ref state, top, bottom, sampleRadius, moveDirection, moveLength, in config);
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
            Vector3 moveDir,
            float moveLength,
            in PhysicsProbeConfig config)
        {
            if (moveDir.sqrMagnitude < 1e-6f)
            {
                state.HasWall = false;
                return;
            }

            Vector3 dir = moveDir.normalized;
            float distance = moveLength + config.ForwardCheckDistance + config.SkinWidth;

            if (Physics.CapsuleCast(top, bottom, radius, dir, out var hit, distance, config.CollisionMask, config.TriggerInteraction))
            {
                state.HasWall = true;
                state.WallNormal = hit.normal;
                state.WallDistance = hit.distance - config.SkinWidth;

                // 计算墙面与运动方向夹角，便于“滑墙/反弹”逻辑
                state.WallAngle = Vector3.Angle(-hit.normal, dir);
            }
            else
            {
                state.HasWall = false;
            }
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
            if (moveDir.sqrMagnitude < 1e-6f || state.HasWall == false)
            {
                state.HasStep = false;
                state.StepHeight = 0f;
                return;
            }

            Vector3 dir = moveDir.normalized;
            float stepCheck = config.StepOffset;

            // 在前方做一次略高于地面的投射，判断是否是可爬阶梯
            Vector3 offset = up * (stepCheck + config.SkinWidth);
            int hitCount = Physics.CapsuleCastNonAlloc(
                top + offset,
                bottom + offset,
                radius,
                dir,
                hitBuffer,
                moveLength + config.ForwardCheckDistance,
                config.CollisionMask,
                config.TriggerInteraction);

            if (hitCount > 0)
            {
                // 命中较低的障碍视为台阶
                for (int i = 0; i < hitCount; i++)
                {
                    float height = Vector3.Project(hitBuffer[i].point - bottom, up).magnitude;
                    if (height <= config.StepOffset + 0.01f)
                    {
                        state.HasStep = true;
                        state.StepHeight = height;
                        return;
                    }
                }
            }

            state.HasStep = false;
            state.StepHeight = 0f;
        }
    }
}
