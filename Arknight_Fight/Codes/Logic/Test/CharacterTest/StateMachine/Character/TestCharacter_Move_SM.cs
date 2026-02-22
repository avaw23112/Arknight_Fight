using Arch.Core.Extensions;
using Arch.Tools;
using Core.Core.StateMachine;
using Core.Core.Tool;
using Core.Graph.Camera;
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
            }

            // 计算最终速度（可被 buff/状态机修改）
            var ctx = Shell.Character.BaseMovementState.GetFinal();
            float finalSpeed = ctx.MoveSpeed;
            Shell.CharacterSMHook.OnMove.Invoke(ctx.MoveSpeed, ref finalSpeed);

            // 世界输入方向 → 角色本地
            Vector3 worldInput = new Vector3(value.MoveVector.x, 0f, value.MoveVector.y);
            Vector3 worldMoveDir = Shell.Character.LocalToWorld(worldInput);
            Vector3 result = worldMoveDir * finalSpeed;
            ref var velocityComponent = ref Shell.Character.Entity.Get<KinematicVelocityComponent>();
            velocityComponent.Velocity = new Vector3(result.x, 0f, result.z);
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
