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
    /// - 依赖 Position/Quaternion 表示 ECS 位姿
    /// - 可用 Velocity 或 DesiredMove 作为前向检测方向
    /// </summary>
    [System]
    [Preserve]
    public class PhysicsContactUpdateSystem : UpdateSystem
    {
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

            // Wall/step probing should follow planar movement intent, not gravity vertical speed.
            Vector3 planarMoveDir = Vector3.ProjectOnPlane(moveDir, rot.Value * Vector3.up);
            float moveLen = planarMoveDir.magnitude * Time.deltaTime;

            contact.State = PhysicsContactSampler.SampleCapsule(
                pos.Value,
                rot.Value,
                in probe.Config,
                planarMoveDir,
                moveLen);
        }
    }
}
