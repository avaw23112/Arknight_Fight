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
    public class TestCharacter_Idle_SM : CharacterStateMachine
    {
        public override void OnUpdate_Local()
        {
       

            if (Shell.CharacterAction.OnPlayerCrouch.TryGet(out _))
            {
                Shell.ChangeState<TestCharacterCroch_SM>();
                return;
            }

            if (Shell.CharacterAction.OnPlayerMove.TryGet(out LocalPlayerMoveEvent value))
            {
                if (value.MoveAmount != 0 || value.MoveVector != Vector2.zero)
                {
                    Shell.ChangeState<TestCharacter_Move_SM>();
                    return;
                }
            }
            
            //发送转身更新事件
            if (Shell.CharacterAction.OnPlayerLook.TryGet(out _))
            {
                Layer.GraphLayer.PostDrop(new LocalCommend_TurnInPlaceEvent()
                {
                    CharacterToken = Shell.Character.Identify,
                    ViewState =  Shell.Character.ViewState,
                    isIdle = true
                });
            }
        }

        public override void OnUpdate_Net()
        {
        }

        public override void OnEnter_Local()
        {
            ArchLog.LogDebug("TestCharacter_Idle_SM:OnEnter_Local");
            Shell.Character.AnimationController.CrossfadeState(0,"Idle",0.05f,loop:true);
            ref var velocityComponent = ref Shell.Character.Entity.Get<KinematicVelocityComponent>();
            velocityComponent.Velocity = Vector3.zero;
        }   

        public override void OnEnter_Net()
        {
        }

        public override void OnExit_Local()
        {
            ArchLog.LogDebug("TestCharacter_Idle_SM:OnExit_Local");
        }

        public override void OnExit_Net()
        {
        }
    }
}
