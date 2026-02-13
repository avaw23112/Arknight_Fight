using Arch;
using Arch.Core;
using Attributes;
using UnityEngine;
using Core.Graph.PhysicsWrapper;
using UnityEngine.Scripting;

namespace Core.Graph.PhysicsWrapper.System
{
    /// <summary>
    /// 将累积外力转换为速度增量：v += F/m * dt。
    /// </summary>
    [System]
    [Preserve]
    public class ForceIntegrationSystem : UpdateSystem<RigidbodyComponent, KinematicVelocityComponent>
    {
        protected override void Run(Arch.Core.Entity entity, ref RigidbodyComponent body, ref KinematicVelocityComponent velocity)
        {
            float dt = Time.deltaTime;
            if (dt <= 0f)
            {
                return;
            }

            if (body.Mass <= 0f)
            {
                if (body.AutoClearForces)
                {
                    body.AccumulatedForce = Vector3.zero;
                }
                return;
            }

            Vector3 acceleration = body.AccumulatedForce / body.Mass;
            velocity.Velocity += acceleration * dt;

            if (body.AutoClearForces)
            {
                body.AccumulatedForce = Vector3.zero;
            }
        }
    }
}
