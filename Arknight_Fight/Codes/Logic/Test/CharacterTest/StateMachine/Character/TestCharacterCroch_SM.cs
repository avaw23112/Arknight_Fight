using Arch.Core.Extensions;
using Arch.Tools;
using Assets.HotFix.Test.CharacterTest.Character;
using Core.Core.StateMachine;
using Core.Core.StatModifier.Modifier;
using Core.Core.Tool;
using Core.Graph.Camera;
using Core.Graph.PhysicsWrapper;
using Core.InputSystem.CharacterControlEvent;
using Tools;
using UnityEngine;

namespace Assets.HotFix.Test.CharacterTest.StateMachine.Character
{
    [StateMachine]
    public class TestCharacterCroch_SM : CharacterStateMachine
    {
        private const float CrouchColliderScale = 0.5f;

        private Vector3 localSmoothVelocity;
        private Vector3 localCurrentVelocity;
        private bool crouchColliderApplied;
        private float originalProbeHeight;
        private Vector3 originalProbeCenter;
        private CapsuleCollider capsuleCollider;
        private float originalColliderHeight;
        private Vector3 originalColliderCenter;

        private void ApplyCrouchMoveSpeed(in float _, ref float finalSpeed)
        {
            finalSpeed = Shell.Character.BaseMovementState.GetFinal().CrouchSpeed;
        }

        private void ApplyCrouchCollider()
        {
            if (crouchColliderApplied || Shell?.Character == null)
            {
                return;
            }

            if (Shell.Character.Entity.Has<PhysicsProbeComponent>())
            {
                ref var probeComponent = ref Shell.Character.Entity.Get<PhysicsProbeComponent>();
                originalProbeHeight = probeComponent.Config.CapsuleHeight;
                originalProbeCenter = probeComponent.Config.CapsuleCenter;
                float crouchProbeHeight = Mathf.Max(probeComponent.Config.CapsuleRadius * 2f, originalProbeHeight * CrouchColliderScale);
                probeComponent.Config.CapsuleHeight = crouchProbeHeight;
            }

            if (Shell.Character.gameObject != null)
            {
                capsuleCollider = Shell.Character.gameObject.GetComponent<CapsuleCollider>();
                if (capsuleCollider != null)
                {
                    originalColliderHeight = capsuleCollider.height;
                    originalColliderCenter = capsuleCollider.center;

                    float crouchColliderHeight = Mathf.Max(capsuleCollider.radius * 2f, originalColliderHeight * CrouchColliderScale);
                    Vector3 crouchCenter = originalColliderCenter;
                    crouchCenter.y -= (originalColliderHeight - crouchColliderHeight) * 0.5f;

                    capsuleCollider.height = crouchColliderHeight;
                    capsuleCollider.center = crouchCenter;

                    if (Shell.Character.Entity.Has<PhysicsProbeComponent>())
                    {
                        ref var probeComponent = ref Shell.Character.Entity.Get<PhysicsProbeComponent>();
                        probeComponent.Config.CapsuleCenter = crouchCenter;
                    }
                }
            }

            crouchColliderApplied = true;
        }

        private void RestoreCrouchCollider()
        {
            if (!crouchColliderApplied)
            {
                return;
            }

            if (Shell?.Character != null && Shell.Character.Entity.Has<PhysicsProbeComponent>())
            {
                ref var probeComponent = ref Shell.Character.Entity.Get<PhysicsProbeComponent>();
                probeComponent.Config.CapsuleHeight = originalProbeHeight;
                probeComponent.Config.CapsuleCenter = originalProbeCenter;
            }

            if (capsuleCollider != null)
            {
                capsuleCollider.height = originalColliderHeight;
                capsuleCollider.center = originalColliderCenter;
            }

            crouchColliderApplied = false;
            capsuleCollider = null;
        }

        public override void OnUpdate_Net()
        {
        }

        public override void OnExit_Net()
        {
        }

        public override void OnEnter_Local()
        {
            ArchLog.LogDebug("TestCharacterCroch_SM:OnEnter_Local");
            Shell.CharacterSMHook.OnMove.Add(Op.AddFlat, ApplyCrouchMoveSpeed);
            ApplyCrouchCollider();
            Shell.Character.AnimationController.CrossfadeState(0, "CouchIdle", 0.05f, loop: true);
        }

        public override void OnEnter_Net()
        {
        }

        public override void OnUpdate_Local()
        {
            Shell.CharacterAction.OnPlayerMove.TryGet(out LocalPlayerMoveEvent moveEvent);

            if (Shell.CharacterAction.OnPlayerDodge.TryGet(out var dodgeEvent))
            {
                Shell.ChangeState<TestCharacter_Dodge_SM, DodgeEnterInfo>(
                    new DodgeEnterInfo { DodgeLocalDirection = dodgeEvent.DodgeLocalDirection },
                    (state, info) => state.SetEnterInfo(info));
                return;
            }

            if (Shell.CharacterAction.OnPlayerJump.TryGet(out _) &&CharacterPhysicsSystem.IsGrounded(Shell.Character))
            {
                Shell.ChangeState<TestCharacter_Jump_SM>();
                return;
            }

            if (!Shell.CharacterAction.OnPlayerCrouch.TryTake(out _))
            {
                if (moveEvent.MoveAmount > 0f && moveEvent.MoveVector != Vector2.zero)
                {
                    Shell.ChangeState<TestCharacter_Move_SM>();
                }
                else
                {
                    Shell.ChangeState<TestCharacter_Idle_SM>();
                }
                return;
            }

            if (Shell.CharacterAction.OnPlayerLook.TryGet(out _))
            {
                Layer.GraphLayer.PostDrop(new LocalCommend_TurnInPlaceEvent()
                {
                    CharacterToken = Shell.Character.Identify,
                    ViewState = Shell.Character.ViewState,
                });
            }

            var localInput = new Vector3(moveEvent.MoveVector.x, 0, moveEvent.MoveVector.y);
           CharacterMoveSystem.CrouchMove(Shell.Character,localInput, moveEvent.MoveAmount, ref localSmoothVelocity, ref localCurrentVelocity);
        }

        public override void OnExit_Local()
        {
            RestoreCrouchCollider();

            if (Shell == null)
            {
                localSmoothVelocity = Vector3.zero;
                localCurrentVelocity = Vector3.zero;
                return;
            }

            Shell.CharacterSMHook.OnMove.Remove(Op.AddFlat, ApplyCrouchMoveSpeed);

            if (Shell.Character == null)
            {
                localSmoothVelocity = Vector3.zero;
                localCurrentVelocity = Vector3.zero;
                return;
            }

            ref var velocityComponent = ref Shell.Character.Entity.Get<KinematicVelocityComponent>();
            velocityComponent.Velocity = Vector3.zero;

            Shell.Character.AnimationController.SetFloat("HorizontalSpeed", 0);
            Shell.Character.AnimationController.SetFloat("VerticalSpeed", 0);
            ArchLog.LogDebug("TestCharacterCroch_SM:OnExit_Local");

            localSmoothVelocity = Vector3.zero;
            localCurrentVelocity = Vector3.zero;
        }
    }
}
