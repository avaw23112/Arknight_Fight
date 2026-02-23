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
            AnimationController = Layer.GraphLayer.GetService<AnimationRuntimeManager>().Register(Entity.Id,animator,new AnimationRuntimeConfig()
            {
                layers = new List<AnimationLayerConfig>()
                {
                    new AnimationLayerConfig()
                    {
                        layerName = "BaseMove",
                        avatarMask = ArchRes.Load<AvatarMask>("LegsMask"),
                        maskEnabled = true,
                        lod = 0,
                        weight = 0.8f,
                        animatorController = ArchRes.Load<RuntimeAnimatorController>("TestCharacter")
                    },
                    new AnimationLayerConfig()
                    {
                        layerName = "Equip",
                        lod = 0,
                        maskEnabled = true,
                        avatarMask = ArchRes.Load<AvatarMask>("UpperBodyMask"),
                        weight = 1f
                    }
                }
            });
            
            //注册状态机
            StateMachineShell.InitialCharacterState(new TestCharacter_Idle_SM());
            StateMachineShell.InitialEquipState(new TestEquip_Idle_SM());
            ArchLog.LogInfo("注册状态机");
                
            //注册物理组件
            var CapsuleCollider = gameObject.GetComponent<CapsuleCollider>();
            RegisterPhysics(new PhysicsProbeConfig()
            {
                CapsuleRadius = CapsuleCollider.radius,
                CapsuleHeight = CapsuleCollider.height,
                SkinWidth = 0.1f,
                VerticalCheckDistance = 0.5f,
                ForwardCheckDistance = 0.5f,
                StepOffset = 1f,
                SlopeLimit = 45f,
                CollisionMask = LayerMask.GetMask("Default"),
                TriggerInteraction = QueryTriggerInteraction.Ignore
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
        }
    }
}
