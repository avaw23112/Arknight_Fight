using System;
using Arch.Core;
using Arch.Core.Extensions;
using UnityEngine;
using Core.Entity;

namespace Core.Graph.PhysicsWrapper
{
    /// <summary>
    /// 便捷辅助：为实体补齐物理/接触相关组件，表示其参与物理解算。
    /// </summary>
    public static class PhysicsEntityBootstrap
    {
        public static void EnsurePhysicsComponents(Arch.Core.Entity entity, PhysicsProbeConfig config, bool enableCollision = true)
        {
            if (!entity.Has<PositionComponent>())
                entity.Set(new PositionComponent { Value = Vector3.zero });
            if (!entity.Has<RotationComponent>())
                entity.Set(new RotationComponent { Value = Quaternion.identity });

            if (!entity.Has<PhysicsProbeComponent>())
                entity.Set(new PhysicsProbeComponent { Config = config });
            else
            {
                ref var probe = ref entity.Get<PhysicsProbeComponent>();
                probe.Config = config;
            }

            if (!entity.Has<PhysicsContactComponent>())
                entity.Set(new PhysicsContactComponent());

            if (!entity.Has<CollisionToggleComponent>())
                entity.Set(enableCollision ? CollisionToggleComponent.On : CollisionToggleComponent.Off);
            else
            {
                ref var toggle = ref entity.Get<CollisionToggleComponent>();
                toggle.Enabled = enableCollision;
            }

            if (!entity.Has<RigidbodyComponent>())
                entity.Set(RigidbodyComponent.Default);

            if (!entity.Has<KinematicVelocityComponent>())
                entity.Set(new KinematicVelocityComponent());

            if (!entity.Has<KinematicDeltaComponent>())
                entity.Set(new KinematicDeltaComponent());
        }
    }
}
