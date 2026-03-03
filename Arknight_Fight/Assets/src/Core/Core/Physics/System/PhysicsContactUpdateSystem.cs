using Arch;
using Arch.Core;
using Arch.Core.Extensions;
using UnityEngine;
using Core.Entity;
using UnityEngine.Scripting;

namespace Core.Graph.PhysicsWrapper.System
{
    /// <summary>
    /// 采样并写入 PhysicsContactComponent.State。
    /// 墙面/台阶探测只看平面移动方向，避免把重力Y速度误判成“前进”。
    /// </summary>
    [System]
    [Preserve]
    public class PhysicsContactUpdateSystem : UpdateSystem
    {
        /// <summary>
        /// 平面速度死区（m/s）：低于该值视为静止，避免微小数值噪声触发墙体采样。
        /// </summary>
        private const float PlanarSpeedDeadzone = 0.05f;

        public override QueryDescription Filter()
        {
            return new QueryDescription()
                .WithAll<PhysicsProbeComponent, PhysicsContactComponent, PositionComponent, RotationComponent>()
                .WithAny<KinematicVelocityComponent>();
        }

        protected override void Run(Arch.Core.Entity entity)
        {
            ref var probe = ref entity.Get<PhysicsProbeComponent>();
            ref var contact = ref entity.Get<PhysicsContactComponent>();
            ref var pos = ref entity.Get<PositionComponent>();
            ref var rot = ref entity.Get<RotationComponent>();

            Vector3 moveDir = Vector3.zero;
            if (entity.Has<KinematicVelocityComponent>())
            {
                moveDir = entity.Get<KinematicVelocityComponent>().Velocity;
            }

            // 物理采样统一使用世界 Up，避免视角/骨骼旋转带来的伪平面速度。
            Vector3 planarMoveDir = Vector3.ProjectOnPlane(moveDir, Vector3.up);
            float planarSpeed = planarMoveDir.magnitude;
            if (planarSpeed < PlanarSpeedDeadzone)
            {
                planarMoveDir = Vector3.zero;
                planarSpeed = 0f;
            }

            float moveLen = planarSpeed * Time.deltaTime;

            contact.State = PhysicsContactSampler.SampleCapsule(
                pos.Value,
                rot.Value,
                in probe.Config,
                planarMoveDir,
                moveLen);
        }
    }
}
