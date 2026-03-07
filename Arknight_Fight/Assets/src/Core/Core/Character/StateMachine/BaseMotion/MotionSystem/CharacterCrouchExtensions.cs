using Arch.Core.Extensions;
using Core.Entity;
using Core.Graph.PhysicsWrapper;
using UnityEngine;

namespace Core.Core.StateMachine.BaseMotion
{
    public static class CharacterCrouchExtensions
    {
        public struct CrouchColliderRuntime
        {
            public bool Applied;
            public float OriginalProbeHeight;
            public Vector3 OriginalProbeCenter;
            public CapsuleCollider CapsuleCollider;
            public float OriginalColliderHeight;
            public Vector3 OriginalColliderCenter;
        }

        public static void OverrideMoveSpeedByCrouch(this Character character, ref float finalSpeed)
        {
            finalSpeed = character.BaseMovementState.GetFinal().CrouchSpeed;
        }

        public static void ApplyCrouchCollider(
            this Character character,
            ref CrouchColliderRuntime runtime,
            float crouchScale)
        {
            if (runtime.Applied || character == null)
            {
                return;
            }

            if (character.Entity.Has<PhysicsProbeComponent>())
            {
                ref var probeComponent = ref character.Entity.Get<PhysicsProbeComponent>();
                runtime.OriginalProbeHeight = probeComponent.Config.CapsuleHeight;
                runtime.OriginalProbeCenter = probeComponent.Config.CapsuleCenter;
                float crouchProbeHeight = Mathf.Max(
                    probeComponent.Config.CapsuleRadius * 2f,
                    runtime.OriginalProbeHeight * crouchScale);
                probeComponent.Config.CapsuleHeight = crouchProbeHeight;
            }

            if (character.gameObject != null)
            {
                var capsuleCollider = character.gameObject.GetComponent<CapsuleCollider>();
                if (capsuleCollider != null)
                {
                    runtime.CapsuleCollider = capsuleCollider;
                    runtime.OriginalColliderHeight = capsuleCollider.height;
                    runtime.OriginalColliderCenter = capsuleCollider.center;

                    float crouchColliderHeight = Mathf.Max(
                        capsuleCollider.radius * 2f,
                        runtime.OriginalColliderHeight * crouchScale);
                    Vector3 crouchCenter = runtime.OriginalColliderCenter;
                    crouchCenter.y -= (runtime.OriginalColliderHeight - crouchColliderHeight) * 0.5f;

                    capsuleCollider.height = crouchColliderHeight;
                    capsuleCollider.center = crouchCenter;

                    if (character.Entity.Has<PhysicsProbeComponent>())
                    {
                        ref var probeComponent = ref character.Entity.Get<PhysicsProbeComponent>();
                        probeComponent.Config.CapsuleCenter = crouchCenter;
                    }
                }
            }

            runtime.Applied = true;
        }

        public static void RestoreCrouchCollider(
            this Character character,
            ref CrouchColliderRuntime runtime)
        {
            if (!runtime.Applied)
            {
                return;
            }

            if (character != null && character.Entity.Has<PhysicsProbeComponent>())
            {
                ref var probeComponent = ref character.Entity.Get<PhysicsProbeComponent>();
                probeComponent.Config.CapsuleHeight = runtime.OriginalProbeHeight;
                probeComponent.Config.CapsuleCenter = runtime.OriginalProbeCenter;
            }

            if (runtime.CapsuleCollider != null)
            {
                runtime.CapsuleCollider.height = runtime.OriginalColliderHeight;
                runtime.CapsuleCollider.center = runtime.OriginalColliderCenter;
            }

            runtime = default;
        }
    }
}
