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
                .WithAny<KinematicVelocityComponent, DesiredMoveComponent>();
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
            if (moveDir.sqrMagnitude < 1e-6f && entity.Has<DesiredMoveComponent>())
            {
                moveDir = entity.Get<DesiredMoveComponent>().DesiredVelocity;
            }

            float moveLen = moveDir.magnitude * Time.deltaTime;

            contact.State = PhysicsContactSampler.SampleCapsule(
                pos.Value,
                rot.Value,
                in probe.Config,
                moveDir,
                moveLen);
        }
    }
}
