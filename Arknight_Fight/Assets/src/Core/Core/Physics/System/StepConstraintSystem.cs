using Arch;
using Arch.Core;
using Attributes;
using UnityEngine;
using Core.Graph.PhysicsWrapper;
using UnityEngine.Scripting;

namespace Core.Graph.PhysicsWrapper.System
{
    /// <summary>
    /// 台阶约束：当采样确认可踏步时，为本帧位移附加向上分量。
    /// </summary>
    [System]
    [Preserve]
    public class StepConstraintSystem : UpdateSystem<PhysicsContactComponent, KinematicDeltaComponent>
    {
        private const float MinStepHeight = 0.01f;

        protected override void Run(Arch.Core.Entity entity, ref PhysicsContactComponent contact, ref KinematicDeltaComponent delta)
        {
            if (!contact.State.HasStep || contact.State.StepHeight < MinStepHeight)
            {
                return;
            }

            // 空中不做踏步修正，避免覆盖重力下落过程。
            if (!contact.State.IsGrounded)
            {
                return;
            }

            float climbHeight = Mathf.Max(contact.State.StepHeight, 0f);
            if (climbHeight <= 0f)
            {
                return;
            }

            delta.Delta += Vector3.up * climbHeight;
        }
    }
}
