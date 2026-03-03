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
            float baseSpeed = moveCtx.MoveSpeed;
            float finalSpeed = baseSpeed;
            Shell.CharacterSMHook.OnMove.Invoke(baseSpeed, ref finalSpeed);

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

            airHorizontalVelocity = new Vector3(velocity.x, 0f, velocity.z);
            if (Shell.Character.IsGrounded() && airHorizontalVelocity.sqrMagnitude <= 0.0001f &&
                Shell.CharacterAction.OnPlayerMove.TryGet(out LocalPlayerMoveEvent moveEvent))
            {
                Vector3 localInput = new Vector3(moveEvent.MoveVector.x, 0f, moveEvent.MoveVector.y);
                if (localInput.sqrMagnitude > 0.0001f && moveEvent.MoveAmount > 0f)
                {
                    Vector3 worldMoveDir = Shell.Character.LocalToWorld(localInput);
                    airHorizontalVelocity = worldMoveDir * finalSpeed;
                }
            }

            velocity.x = airHorizontalVelocity.x;
            velocity.z = airHorizontalVelocity.z;
            velocityComponent.Velocity = velocity;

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

  

            var moveCtx = Shell.Character.BaseMovementState.GetFinal();
            float baseSpeed = moveCtx.MoveSpeed;
            float finalSpeed = baseSpeed;
            Shell.CharacterSMHook.OnMove.Invoke(baseSpeed, ref finalSpeed);

            Vector3 localInput = new Vector3(moveEvent.MoveVector.x, 0f, moveEvent.MoveVector.y);
            Vector3 targetHorizontalVelocity = Vector3.zero;
            if (localInput.sqrMagnitude > 0.0001f && moveEvent.MoveAmount > 0f)
            {
                Vector3 worldMoveDir = Shell.Character.LocalToWorld(localInput);
                targetHorizontalVelocity = worldMoveDir * finalSpeed;
            }

            float accel = targetHorizontalVelocity.sqrMagnitude > 0f ? AirControlAcceleration : AirControlDeceleration;
            airHorizontalVelocity = Vector3.MoveTowards(airHorizontalVelocity, targetHorizontalVelocity, accel * Time.deltaTime);

            ref var velocityComponent = ref Shell.Character.Entity.Get<KinematicVelocityComponent>();
            Vector3 velocity = velocityComponent.Velocity;
            velocity.x = airHorizontalVelocity.x;
            velocity.z = airHorizontalVelocity.z;
            velocityComponent.Velocity = velocity;

            Vector3 localVelocity = Shell.Character.WorldToLocal(airHorizontalVelocity);
            if (localCurrentVelocity == Vector3.zero)
            {
                localCurrentVelocity = localVelocity;
            }
            else
            {
                localCurrentVelocity = Vector3.SmoothDamp(localCurrentVelocity, localVelocity, ref localSmoothVelocity, 0.1f);
            }
            Shell.Character.AnimationController.SetFloat("HorizontalSpeed", localCurrentVelocity.x);
            Shell.Character.AnimationController.SetFloat("VerticalSpeed", localCurrentVelocity.z);

            airborneTime += Time.deltaTime;
            bool isGrounded = Shell.Character.IsGrounded();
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
