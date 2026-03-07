using Arch.Core.Extensions;
using Core.Entity;
using Core.Graph.Camera;
using Core.Graph.PhysicsWrapper;
using Core.InputSystem.CharacterControlEvent;
using LayerBase.LayerHub;
using Layers;
using UnityEngine;

namespace Core.Core.StateMachine.BaseMotion
{
    public static class CharacterLocomotionExtensions
    {
        private const float MoveInputEpsilon = 0.0001f;

        public static bool HasMoveInput(in LocalPlayerMoveEvent moveEvent)
        {
            return moveEvent.MoveAmount > 0f && moveEvent.MoveVector.sqrMagnitude > MoveInputEpsilon;
        }

        public static Vector3 ToLocalInput(in LocalPlayerMoveEvent moveEvent)
        {
            return new Vector3(moveEvent.MoveVector.x, 0f, moveEvent.MoveVector.y);
        }

        public static void PostTurnInPlace(this Character character, bool isIdle = false)
        {
            LayerHub.ResolveInstance<GraphLayer>()?.PostDrop(new LocalCommend_TurnInPlaceEvent
            {
                CharacterToken = character.Identify,
                ViewState = character.ViewState,
                isIdle = isIdle
            });
        }

        public static void ResetVelocity(this Character character)
        {
            ref var velocityComponent = ref character.Entity.Get<KinematicVelocityComponent>();
            velocityComponent.Velocity = Vector3.zero;
        }

        public static void ResetLocomotionAnimation(this Character character)
        {
            character.AnimationController.SetFloat("HorizontalSpeed", 0f);
            character.AnimationController.SetFloat("VerticalSpeed", 0f);
        }

        public static void ResetLocomotionRuntime(ref Vector3 localSmoothVelocity, ref Vector3 localCurrentVelocity)
        {
            localSmoothVelocity = Vector3.zero;
            localCurrentVelocity = Vector3.zero;
        }
    }
}
