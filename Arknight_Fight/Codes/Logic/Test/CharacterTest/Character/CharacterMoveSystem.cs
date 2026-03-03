using Arch.Core.Extensions;
using Core.Core.StateMachine.StateMachineShell;
using Core.Graph.PhysicsWrapper;
using UnityEngine;

namespace Assets.HotFix.Test.CharacterTest.Character
{
    public static class CharacterMoveSystem
    {
        public static void CrouchMove(this Core.Entity.Character character, Vector3 localInput, float localInputAmount,
                                      ref  Vector3  localSmoothVelocity, ref Vector3 localCurrentVelocity)
        {
            var Shell = character.StateMachineShell;
            var ctx = Shell.Character.BaseMovementState.GetFinal();
            float finalSpeed = ctx.CrouchSpeed;
            Shell.CharacterSMHook.OnMove.Invoke(ctx.CrouchSpeed, ref finalSpeed);
            
            Vector3 worldMoveDir = Shell.Character.LocalToWorld(localInput);
            Vector3 worldVelocity = worldMoveDir * finalSpeed;
            ref var velocityComponent = ref Shell.Character.Entity.Get<KinematicVelocityComponent>();
            velocityComponent.Velocity = new Vector3(worldVelocity.x, 0f, worldVelocity.z);
            
            //动画速度设置
            Vector3 localVelocity = localInput * finalSpeed;        
            if (localCurrentVelocity == Vector3.zero)
            {
                localCurrentVelocity = localVelocity;
            }
            else
            {
                localCurrentVelocity = Vector3.SmoothDamp(localCurrentVelocity, localVelocity, ref localSmoothVelocity, 0.1f);
            }
            Shell.Character.AnimationController.SetFloat("HorizontalSpeed",localCurrentVelocity.x);
            Shell.Character.AnimationController.SetFloat("VerticalSpeed",localCurrentVelocity.z);
            
            float animationSpeed = finalSpeed / 3;
            Shell.Character.AnimationController.ApplyStateSpeed(0,"CrouchMove",speed:animationSpeed,true);
        }
        public static void Move(this Core.Entity.Character character,Vector3 localInput,float localInputAmount,ref Vector3 localSmoothVelocity,ref Vector3 localCurrentVelocity)
        {
            var Shell = character.StateMachineShell;
            var ctx = Shell.Character.BaseMovementState.GetFinal();
            float finalSpeed = ctx.MoveSpeed;
            Shell.CharacterSMHook.OnMove.Invoke(ctx.MoveSpeed, ref finalSpeed);

            // 世界输入方向 → 角色本地
            Vector3 worldMoveDir = Shell.Character.LocalToWorld(localInput);
            Vector3 worldVelocity = worldMoveDir * finalSpeed;
            ref var velocityComponent = ref Shell.Character.Entity.Get<KinematicVelocityComponent>();
            velocityComponent.Velocity = new Vector3(worldVelocity.x, 0f, worldVelocity.z);
            
            //动画速度设置
            Vector3 localVelocity = localInput * finalSpeed;        
            if (localCurrentVelocity == Vector3.zero)
            {
                localCurrentVelocity = localVelocity;
            }
            else
            {
                localCurrentVelocity = Vector3.SmoothDamp(localCurrentVelocity, localVelocity, ref localSmoothVelocity, 0.1f);
            }
            Shell.Character.AnimationController.SetFloat("HorizontalSpeed",localCurrentVelocity.x);
            Shell.Character.AnimationController.SetFloat("VerticalSpeed",localCurrentVelocity.z);

            float animationSpeed = finalSpeed / 3;
            Shell.Character.AnimationController.ApplyStateSpeed(0,"Move",speed:animationSpeed,true);
        }
    }
}