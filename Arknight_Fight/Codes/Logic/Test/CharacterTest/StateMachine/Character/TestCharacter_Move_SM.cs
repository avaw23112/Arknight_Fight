using Arch.Core.Extensions;
using Arch.Tools;
using Assets.HotFix.Test.CharacterTest.Character;
using Core.Core.StateMachine;
using Core.Core.Tool;
using Core.Graph.Camera;
using Core.Graph.PhysicsWrapper;
using Tools;
using UnityEngine;

namespace Assets.HotFix.Test.CharacterTest.StateMachine.Character
{
    [StateMachine]
    public class TestCharacter_Move_SM : CharacterStateMachine
    {
        private Vector3 localSmoothVelocity;
        private Vector3 localCurrentVelocity;
        
        public override void OnUpdate_Net()
        {
        }
        public override void OnUpdate_Local()
        {
            if (Shell.CharacterAction.OnPlayerMove.TryGet(out var value))
            {
                if (value.MoveAmount == 0 || value.MoveVector == Vector2.zero)
                {
                    Shell.ChangeState<TestCharacter_Idle_SM>();
                    return;
                }
            }
            
            //移动时让角色下半身面朝的方向同步视野方向
            //这么设计是考虑以后有些技能会锁下半身朝向
            if (Shell.CharacterAction.OnPlayerLook.TryGet(out _))
            {
                Layer.GraphLayer.PostDrop(new LocalCommend_TurnInPlaceEvent()
                {
                    CharacterToken = Shell.Character.Identify,
                    ViewState =  Shell.Character.ViewState,
                });
            }

            if (Shell.CharacterAction.OnPlayerJump.TryGet(out _) && CharacterPhysicsSystem.IsGrounded(Shell.Character))
            {
                Shell.ChangeState<TestCharacter_Jump_SM>();
                return;
            }

            if (Shell.CharacterAction.OnPlayerDodge.TryTake(out var dodgeEvent))
            {
                Shell.ChangeState<TestCharacter_Dodge_SM, DodgeEnterInfo>(
                    new DodgeEnterInfo { DodgeLocalDirection = dodgeEvent.DodgeLocalDirection },
                    (state, info) => state.SetEnterInfo(info));
                return;
            }


            if (Shell.CharacterAction.OnPlayerCrouch.TryTake(out _))
            {
                Shell.ChangeState<TestCharacterCroch_SM>();
                return;
            }
            
            var localInput = new Vector3(value.MoveVector.x,0, value.MoveVector.y);
            var localInputAmount = value.MoveAmount;
            CharacterMoveSystem.Move(Shell.Character,localInput,localInputAmount,ref localSmoothVelocity,ref localCurrentVelocity);
        }

        public override void OnExit_Net()
        {
        }

        public override void OnEnter_Local()
        {
            ArchLog.LogDebug("TestCharacter_Move_SM:OnEnter_Local");
            Shell.Character.AnimationController.CrossfadeState(0,"Move",0.05f, loop: true);
        }

        public override void OnEnter_Net()
        {
        }


        public override void OnExit_Local()
        {
            if (Shell == null)
            {
                ArchLog.LogDebug("TestCharacter_Move_SM:OnExit_Local:Shell is null");
                return;
            }

            if (Shell.Character == null)
            {
                ArchLog.LogDebug("TestCharacter_Move_SM:OnExit_Net : Shell.Character is null");
                return;
            }
            ref var velocityComponent = ref Shell.Character.Entity.Get<KinematicVelocityComponent>();
            velocityComponent.Velocity = Vector3.zero;
            
            Shell.Character.AnimationController.SetFloat("HorizontalSpeed",0);
            Shell.Character.AnimationController.SetFloat("VerticalSpeed",0);
            ArchLog.LogDebug("TestCharacter_Move_SM:OnExit_Local");
            
            localSmoothVelocity = Vector3.zero;
            localCurrentVelocity = Vector3.zero;
        }
    }
}
