using Arch;
using Arch.Tools;
using UnityEngine;
using UnityEngine.Scripting;

namespace Core.Graph.PhysicsWrapper.System
{
    /// <summary>
    /// 将速度积分为本帧位移量，写入 KinematicDeltaComponent。
    /// 逻辑层可据此更新 PositionComponent / Transform。
    /// </summary>
    [System]
    [Preserve]
    public class VelocityIntegrationSystem : UpdateSystem<KinematicVelocityComponent, KinematicDeltaComponent>
    {
        protected override void Run(Arch.Core.Entity entity, ref KinematicVelocityComponent velocity, ref KinematicDeltaComponent delta)
        {
            delta.Delta = velocity.Velocity * Time.deltaTime;
            ArchLog.LogDebug($"VelocityIntegrationSystem : {delta.Delta}");
        }
    }
}
