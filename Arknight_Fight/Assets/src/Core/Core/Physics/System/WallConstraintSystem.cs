using Arch;
using Arch.Core;
using Attributes;
using UnityEngine;
using Core.Graph.PhysicsWrapper;
using UnityEngine.Scripting;

namespace Core.Graph.PhysicsWrapper.System
{
    /// <summary>
    /// 基于采样的墙面检测，移除指向墙面的速度/位移分量，避免穿墙。
    /// 开销极小：仅在命中墙时做几次向量投影。
    /// </summary>
    [System]
    [Preserve]
    public class WallConstraintSystem : UpdateSystem<PhysicsContactComponent, KinematicVelocityComponent, KinematicDeltaComponent>
    {
        protected override void Run(Arch.Core.Entity entity, ref PhysicsContactComponent contact, ref KinematicVelocityComponent velocity, ref KinematicDeltaComponent delta)
        {
            if (!contact.State.HasWall)
            {
                return;
            }

            Vector3 normal = contact.State.WallNormal; // 指向外侧
            Vector3 intoDir = -normal;                 // 朝向墙内

            // 速度：去掉指向墙内的分量
            float vInto = Vector3.Dot(velocity.Velocity, intoDir);
            if (vInto > 0f)
            {
                velocity.Velocity = Vector3.ProjectOnPlane(velocity.Velocity, normal);
            }

            // 位移：同样去掉指向墙内的分量，防止本帧穿透
            float dInto = Vector3.Dot(delta.Delta, intoDir);
            if (dInto > 0f)
            {
                delta.Delta = Vector3.ProjectOnPlane(delta.Delta, normal);
            }
        }
    }
}
