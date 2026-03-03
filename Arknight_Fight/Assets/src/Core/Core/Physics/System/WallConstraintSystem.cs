using Arch;
using Arch.Core;
using Attributes;
using UnityEngine;
using Core.Graph.PhysicsWrapper;
using UnityEngine.Scripting;

namespace Core.Graph.PhysicsWrapper.System
{
    /// <summary>
    /// 墙面约束：移除朝向墙体内部的速度/位移分量，防止穿透。
    /// </summary>
    [System]
    [Preserve]
    public class WallConstraintSystem : UpdateSystem<PhysicsContactComponent, KinematicVelocityComponent, KinematicDeltaComponent>
    {
        private const float WallContactTolerance = 0.01f;

        protected override void Run(Arch.Core.Entity entity, ref PhysicsContactComponent contact, ref KinematicVelocityComponent velocity, ref KinematicDeltaComponent delta)
        {
            if (!contact.State.HasWall)
            {
                return;
            }

            // 可抬阶时由 StepConstraintSystem 处理，不在此处阻断前向分量。
            if (contact.State.HasStep && contact.State.StepHeight > 0f)
            {
                return;
            }

            // 墙探测可以“前瞻命中”，但只有本帧可能碰到墙时才执行阻挡。
            float frameTravel = delta.Delta.magnitude;
            if (frameTravel <= 1e-6f)
            {
                frameTravel = velocity.Velocity.magnitude * Time.deltaTime;
            }

            if (contact.State.WallDistance > frameTravel + WallContactTolerance)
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
