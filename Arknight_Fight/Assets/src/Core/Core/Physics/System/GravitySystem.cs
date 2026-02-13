using Arch;
using Arch.Core;
using Arch.Core.Extensions;
using Attributes;
using UnityEngine;
using Core.Entity;
using Core.Graph.PhysicsWrapper;
using UnityEngine.Scripting;

namespace Core.Graph.PhysicsWrapper.System
{
    /// <summary>
    /// 对具有重力配置的实体施加重力，并处理贴地/顶头。
    /// </summary>
    [Preserve]
    [System]
    public class GravitySystem : UpdateSystem<PhysicsContactComponent, KinematicVelocityComponent, GravityComponent>
    {
        protected override void Run(Arch.Core.Entity entity, ref PhysicsContactComponent contact, ref KinematicVelocityComponent velocity, ref GravityComponent gravity)
        {
            if (!gravity.Enabled)
            {
                return;
            }

            float dt = Time.deltaTime;
            Vector3 v = velocity.Velocity;

            // 顶部撞击，清理上升速度
            if (contact.State.HasCeiling && v.y > 0f)
            {
                v.y = 0f;
            }

            // 贴地时保持微小下压，防抖
            if (contact.State.IsGrounded && v.y <= 0f)
            {
                v.y = Mathf.Max(v.y, gravity.GroundedGravity);
            }
            else
            {
                v += gravity.Gravity * gravity.GravityScale * dt;
            }

            velocity.Velocity = v;
        }
    }
}
