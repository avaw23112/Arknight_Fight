using Arch.Core.Extensions;
using Arch.Tools;
using Core.Core.StateMachine;
using Core.Core.Tool;
using Core.Graph.PhysicsWrapper;
using UnityEngine;

namespace Assets.HotFix.Test.CharacterTest.StateMachine.Character
{
    [StateMachine]
    public class TestCharacter_Move_SM : CharacterStateMachine
    {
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
                ArchLog.LogDebug($"TestCharacter_Move_SM:OnUpdate_Local:{value.MoveVector}");
            }
            
            //取出已经配置的静态数值
            var ctx= Shell.Character.BaseMovementState.GetFinal();
            float finalSpeed = ctx.MoveSpeed;
            //经由buff系统、状态机或其他系统进行动态运算
            Shell.CharacterSMHook.OnMove.Invoke(ctx.MoveSpeed,ref finalSpeed);
            //获得速度值后经过向量转化
            var result = value.MoveVector * finalSpeed;
            ArchLog.LogDebug($"result velocity is :{result}");
            //将获得的实际数值怼到运动系统
            ref var velocityComponent = ref Shell.Character.Entity.Get<KinematicVelocityComponent>();
            velocityComponent.Velocity = new Vector3(result.x,0,result.y);
        }

        public override void OnExit_Net()
        {
        }

        public override void OnEnter_Local()
        {
            ArchLog.LogDebug("TestCharacter_Move_SM:OnEnter_Local");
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
            ArchLog.LogDebug("TestCharacter_Move_SM:OnExit_Local");
        }
    }
}