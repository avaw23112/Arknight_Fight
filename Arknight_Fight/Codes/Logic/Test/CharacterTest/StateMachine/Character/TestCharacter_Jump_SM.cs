using Arch.Core.Extensions;
using Arch.Tools;
using Assets.HotFix.Test.CharacterTest.Character;
using Core.Core.StateMachine;
using Core.Core.Tool;
using Core.Graph.Camera;
using Core.Graph.PhysicsWrapper;
using Core.InputSystem.CharacterControlEvent;
using Tools;
using UnityEngine;

namespace Assets.HotFix.Test.CharacterTest.StateMachine.Character
{
    [StateMachine]
    public class TestCharacter_Jump_SM : CharacterStateMachine
    {
        private const float AirControlAcceleration = 20f;
        private const float AirControlDeceleration = 8f;
        private const float JumpLockTime = 0.05f;

        private Vector3 airHorizontalVelocity;
        private Vector3 localSmoothVelocity;
        private Vector3 localCurrentVelocity;
        private bool hasLeftGround;
        private float airborneTime;

        public override void OnUpdate_Net()
        {
        }

        public override void OnExit_Net()
        {
        }

        public override void OnEnter_Local()
        {
            ArchLog.LogDebug("TestCharacter_Jump_SM:OnEnter_Local");
            Shell.Character.AnimationController.CrossfadeState(0, "Jump", 0.05f, loop: false);

            var moveCtx = Shell.Character.BaseMovementState.GetFinal();

            float gravityY = Physics.gravity.y;
            if (Shell.Character.Entity.Has<GravityComponent>())
            {
                var gravity = Shell.Character.Entity.Get<GravityComponent>();
                if (gravity.Enabled)
                {
                    gravityY = gravity.Gravity.y * gravity.GravityScale;
                }
            }
            if (gravityY >= -0.01f)
            {
                gravityY = -9.81f;
            }

            float jumpHeight = Mathf.Max(0.05f, moveCtx.JumpHeightAmount);
            float jumpVelocity = Mathf.Sqrt(2f * Mathf.Abs(gravityY) * jumpHeight);

            ref var velocityComponent = ref Shell.Character.Entity.Get<KinematicVelocityComponent>();
            var velocity = velocityComponent.Velocity;
            velocity.y = jumpVelocity;
            velocityComponent.Velocity = velocity;
            bool hasMoveEvent = Shell.CharacterAction.OnPlayerMove.TryGet(out LocalPlayerMoveEvent moveEvent);
            CharacterMoveSystem.InitializeAirHorizontalVelocity(
                Shell.Character,
                CharacterPhysicsSystem.IsGrounded(Shell.Character),
                hasMoveEvent,
                moveEvent,
                ref airHorizontalVelocity);

            localSmoothVelocity = Vector3.zero;
            localCurrentVelocity = Vector3.zero;
            hasLeftGround = false;
            airborneTime = 0f;
        }

        public override void OnEnter_Net()
        {
        }

        public override void OnUpdate_Local()
        {
            Shell.CharacterAction.OnPlayerMove.TryGet(out var moveEvent);

            if (Shell.CharacterAction.OnPlayerLook.TryGet(out _))
            {
                Layer.GraphLayer.PostDrop(new LocalCommend_TurnInPlaceEvent()
                {
                    CharacterToken = Shell.Character.Identify,
                    ViewState = Shell.Character.ViewState,
                });
            }

            CharacterMoveSystem.AirMove(
                Shell.Character,
                moveEvent,
                AirControlAcceleration,
                AirControlDeceleration,
                ref airHorizontalVelocity,
                ref localSmoothVelocity,
                ref localCurrentVelocity);
            
            ref var velocityComponent = ref Shell.Character.Entity.Get<KinematicVelocityComponent>();
            Vector3 velocity = velocityComponent.Velocity;

            airborneTime += Time.deltaTime;
            bool isGrounded =CharacterPhysicsSystem.IsGrounded(Shell.Character);
            if (!hasLeftGround && !isGrounded)
            {
                hasLeftGround = true;
            }

            if (airborneTime < JumpLockTime || !hasLeftGround || !isGrounded || velocity.y > 0f)
            {
                return;
            }

            if (moveEvent.MoveAmount > 0f && moveEvent.MoveVector != Vector2.zero)
            {
                Shell.ChangeState<TestCharacter_Move_SM>();
            }
            else
            {
                Shell.ChangeState<TestCharacter_Idle_SM>();
            }
        }

        public override void OnExit_Local()
        {
            ArchLog.LogDebug("TestCharacter_Jump_SM:OnExit_Local");
            localSmoothVelocity = Vector3.zero;
            localCurrentVelocity = Vector3.zero;
            airHorizontalVelocity = Vector3.zero;
            hasLeftGround = false;
            airborneTime = 0f;
        }
    }
}
