using System.Collections.Generic;
using Arch;
using Arch.Core.Extensions;
using Arch.Resource;
using Arch.Tools;
using Assets.HotFix.Test.CharacterTest.StateMachine.Character;
using Assets.HotFix.Test.CharacterTest.StateMachine.Equip;
using Core.Core.Context;
using Core.Core.StatModifier.Context;
using Core.Core.Tool;
using Core.Entity;
using Core.Graph.Animation;
using Core.Graph.PhysicsWrapper;
using LayerBase.Async;
using Tools;
using UnityEngine;

namespace Assets.HotFix.Test.CharacterTest.Character
{
    [Character]
    public class TestCharacter : Core.Entity.Character
    {
        
        /// <summary>
        /// TODO:后续会直接将各部分用模板方法独立出来，模块化加载
        /// </summary>
        public override async LBTask Init()
        {
            //注册模型
            ArchLog.LogDebug("[TestCharacter]:Init");
            gameObject= await ArchRes.InstantiateAsync<GameObject>("TestCharacter");
            if (gameObject == null)
            {
                ArchLog.LogDebug("无法加载模型资源");
                return;
            }
            Entity.Setter<ViewComponent>((ref ViewComponent component) =>component.gameObject = gameObject );
            ArchLog.LogInfo("加载模型资源");
            
            //动画管理器注册
            var animator = gameObject.GetComponentInChildren<Animator>();
            if(animator == null)
            {
                ArchLog.LogError("动画管理器为空");
            }
            AnimationController = Layer.GraphLayer.GetService<AnimationRuntimeManager>().Register(Entity.Id,animator);
            
            //注册状态机
            StateMachineShell.InitialCharacterState(new TestCharacter_Idle_SM());
            StateMachineShell.InitialEquipState(new TestEquip_Idle_SM());
            ArchLog.LogInfo("注册状态机");
                
            //注册物理组件
            var CapsuleCollider = gameObject.GetComponent<CapsuleCollider>();
            RegisterPhysics(new PhysicsProbeConfig()
            {
                CapsuleCenter = CapsuleCollider.center,
                CapsuleRadius = CapsuleCollider.radius,
                CapsuleHeight = CapsuleCollider.height,
                SkinWidth = 0f,
                VerticalCheckDistance = 0.5f,
                GroundedDistanceThreshold = 0.08f,
                ForwardCheckDistance = 0.5f,
                StepOffset = 1f,
                SlopeLimit = 45f,
                CollisionMask = LayerMask.GetMask("Default"),
                GroundMask = LayerMask.GetMask("Ground"),
                CeilingMask = LayerMask.GetMask("Ground"),
                WallMask = LayerMask.GetMask("Wall"),
                StepMask = LayerMask.GetMask("Step"),
                TriggerInteraction = QueryTriggerInteraction.Ignore,
                IgnoreColliderInstanceId = CapsuleCollider.GetInstanceID()
            });
            ArchLog.LogInfo("注册物理组件");

            
            //注册角色上下文
            BaseMovementState = new Context<BaseMovementState>(new BaseMovementState()
            {
                RunSpeed = 6f,
                MoveSpeed = 3f,
                CrouchSpeed = 1f,
                JumpHeightAmount = 1f
            });

            BaseDodgeState = new Context<BaseDodgeState>(new BaseDodgeState()
            {
                CooldownSec = 0.45f,
                StartupSec = 0.05f,
                ActiveSec = 0.18f,
                RecoverySec = 0.2f,
                Distance = 3.2f,
                MaxSpeed = 14f,
                RecoveryBraking = 18f,
                MinInputMagnitude = 0.1f,
                EnableInvulnerability = true,
                InvulnerabilityStartSec = 0.03f,
                InvulnerabilityEndSec = 0.21f,
                DisableHurtboxQueryInActive = true,
                DisableAgentCollisionInActive = true,
                AllowAirDodge = false,
                KeepVerticalVelocity = true,
                AnimationStateName = "Dodge",
            });

            BaseAttackState = new Context<BaseAttackState>(new BaseAttackState()
            {
                ComboQueueOpenNormalized = 0.35f,
                ComboQueueCloseNormalized = 0.9f,
                AttackEndNormalized = 0.98f,
                HeavyPriorityOverLight = true,
            });
        }
    }
}
