using Arch;
using Arch.Core;
using Attributes;
using UnityEngine;
using Core.Entity;
using Core.Graph.PhysicsWrapper;
using UnityEngine.Scripting;

namespace Core.Graph.PhysicsWrapper.System
{
    /// <summary>
    /// 将物理位移量累加到 PositionComponent，并清空增量。
    /// </summary>
    [System]
    [Preserve]
    public class PositionIntegrationSystem : UpdateSystem<KinematicDeltaComponent, PositionComponent>
    {
        /// <summary>小于该阈值的位移会被忽略，避免抖动与无谓写入。</summary>
        private const float MinDeltaSqr = 1e-8f; // 约等于 0.0001m 的位移量级

        protected override void Run(Arch.Core.Entity entity, ref KinematicDeltaComponent delta, ref PositionComponent position)
        {
            Vector3 d = delta.Delta;

            // 抖动/浮点残差剔除
            if (d.sqrMagnitude < MinDeltaSqr)
            {
                delta.Delta = Vector3.zero;
                return;
            }

            position.Value += d;

            // 清空，避免后续系统重复消费同一位移
            delta.Delta = Vector3.zero;
        }
    }
}
