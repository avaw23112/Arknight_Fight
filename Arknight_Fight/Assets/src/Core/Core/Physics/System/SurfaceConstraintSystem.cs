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
    /// 可行走坡面约束：
    /// 1) 将水平速度投影到坡面切平面，实现上坡速度分解衰减。
    /// 2) 移除压向地面的法线速度分量，保持贴地稳定。
    /// 3) 低速时清理切向微漂移，避免数值误差导致慢速滑动。
    /// </summary>
    [System]
    [Preserve]
    public class SurfaceConstraintSystem : UpdateSystem<PhysicsContactComponent, RigidbodyComponent, KinematicVelocityComponent>
    {
        private const float MoveSpeedThresholdSqr = 1e-6f;
        private const float IdleTangentLockSpeed = 0.15f;
        private const float SlopeTolerance = 0.5f;
        private const float GroundSeparationSpeedEpsilon = 0.01f;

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
            
            //获取地面当前坡度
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
            
            //如果当前坡度大于限制爬坡的坡度，就直接返回
            if (contact.State.GroundSlope > slopeLimit + SlopeTolerance)
            {
                return;
            }

            // 离地速度（如起跳）时不做地面约束，避免吞掉跳跃的向上速度。
            float separatingSpeed = Vector3.Dot(velocity.Velocity, n);
            if (separatingSpeed > GroundSeparationSpeedEpsilon)
            {
                return;
            }
            
            // 将输入给出的世界水平速度分解到坡面切平面。
            Vector3 horizontalVelocity = Vector3.ProjectOnPlane(velocity.Velocity, Vector3.up);
            if (horizontalVelocity.sqrMagnitude > MoveSpeedThresholdSqr)
            {
                velocity.Velocity = Vector3.ProjectOnPlane(horizontalVelocity, n);
            }
            else
            {
                // 低速下清理微小切向漂移，避免数值误差导致慢速滑动。
                Vector3 tangentVelocity = Vector3.ProjectOnPlane(velocity.Velocity, n);
                if (tangentVelocity.sqrMagnitude < IdleTangentLockSpeed * IdleTangentLockSpeed)
                {
                    velocity.Velocity -= tangentVelocity;
                }
            }
            //去掉压入地面的法线分量，防止抖动和穿入。
           float vN = Vector3.Dot(velocity.Velocity, n);
           if (vN < 0f)
           {
               velocity.Velocity -= n * vN;
           }
        }
    }
}
