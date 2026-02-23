using Arch.Tools;
using Core.Core.StateMachine;
using Core.Core.Tool;
using Core.Graph.Animation;
using Core.InputSystem.CharacterControlEvent;
using UnityEngine;

namespace Assets.HotFix.Test.CharacterTest.StateMachine.Character
{
    [StateMachine]
    public class TestCharacter_Idle_SM : CharacterStateMachine
    {
        public override void OnUpdate_Local()
        {
            if (Shell.CharacterAction.OnPlayerMove.TryGet(out LocalPlayerMoveEvent value))
            {
                if (value.MoveAmount != 0 || value.MoveVector != Vector2.zero)
                {
                    Shell.ChangeState<TestCharacter_Move_SM>();
                    return;
                }
            }

        }

        public override void OnUpdate_Net()
        {
        }

        public override void OnEnter_Local()
        {
            ArchLog.LogDebug("TestCharacter_Idle_SM:OnEnter_Local");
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