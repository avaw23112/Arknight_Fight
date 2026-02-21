using Arch;
using Arch.Tools;
using Core.Entity;
using UnityEngine.Scripting;

namespace Core.Graph.PhysicsWrapper.System
{
    [System]
    [Preserve]
    public class ViewPositionSyncSystem: UpdateSystem<PositionComponent,ViewComponent>
    {
        protected override void Run(Arch.Core.Entity entity, ref PositionComponent component1, ref ViewComponent component2)
        {
            var go = component2.gameObject;
            if (go == null) return;
            
            ArchLog.LogDebug($"PositionIntegrationSystem ：Entity:{component1.Value}");
            go.transform.position = component1.Value;
            ArchLog.LogDebug($"PositionIntegrationSystem :transform:{go.transform.position}");
        }
    }
}
