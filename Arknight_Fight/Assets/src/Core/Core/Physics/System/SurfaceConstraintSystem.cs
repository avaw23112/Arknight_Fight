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
    /// 斜面支撑与投影约束：
    /// - 地面且坡度在限制内：为刚体提供法向支撑力抵消重力，禁止向地法线方向的速度/力，保持贴地不下滑。
    /// - 陡坡或空中：不处理，交给重力。
    /// 目的：角色/敌人在斜面可正常前进、不穿透、不因重力掉落。
    /// </summary>
    [System]
    [Preserve]
    public class SurfaceConstraintSystem : UpdateSystem<PhysicsContactComponent, RigidbodyComponent, KinematicVelocityComponent>
    {
        protected override void Run(Arch.Core.Entity entity, ref PhysicsContactComponent contact, ref RigidbodyComponent body, ref KinematicVelocityComponent velocity)
        {
            if (body.Mass <= 0f)
                return; // 静态体不处理

            if (!contact.State.IsGrounded)
                return;

            Vector3 n = contact.State.GroundNormal.normalized;
            if (n.sqrMagnitude < 1e-6f)
                return;

            // 以探针配置为坡度上限（若可访问）
            float slopeLimit = 89f;
            if (entity.Has<PhysicsProbeComponent>())
            {
                slopeLimit = entity.Get<PhysicsProbeComponent>().Config.SlopeLimit;
            }
            if (contact.State.GroundSlope > slopeLimit)
            {
                return;
            }

            // 1) 支撑力：抵消重力在法线方向的分量，避免下沉/滑落
            Vector3 g = Physics.gravity * body.Mass;
            float gN = Vector3.Dot(g, n);
            if (gN < 0f) // 重力朝向地表
            {
                body.AccumulatedForce -= n * gN; // 添加等大反向力
            }

            // 2) 投影外力：禁止朝法线方向的合力（尤其输入力的垂直分量）
            float fN = Vector3.Dot(body.AccumulatedForce, n);
            if (fN < 0f)
            {
                body.AccumulatedForce -= n * fN; // 去除压向地表的分量
            }

            // 3) 投影速度：移除朝向地表的速度，避免数值下沉/抖动
            float vN = Vector3.Dot(velocity.Velocity, n);
            if (vN < 0f)
            {
                velocity.Velocity -= n * vN;
            }
        }
    }
}
