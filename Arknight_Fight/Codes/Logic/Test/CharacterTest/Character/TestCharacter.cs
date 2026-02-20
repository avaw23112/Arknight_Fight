using Arch.Resource;
using Arch.Tools;
using Assets.HotFix.Test.CharacterTest.Equip;
using Assets.HotFix.Test.CharacterTest.StateMachine.Character;
using Assets.HotFix.Test.CharacterTest.StateMachine.Equip;
using Core.Core.StatModifier.Equip.Collector;
using Core.Core.Tool;
using Core.Graph.Camera;
using Core.Graph.Camera.Mono;
using Core.Graph.PhysicsWrapper;
using LayerBase.Async;
using LayerBase.LayerHub;
using Layers;
using Tools;
using UnityEngine;

namespace Assets.HotFix.Test.CharacterTest.Character
{
    [Character]
    public class TestCharacter : Core.Entity.Character
    {
        public override async LBTask Init()
        {
            //注册模型
            ArchLog.LogDebug("[TestCharacter]:Init");
            gameObject= await ArchRes.InstantiateAsync<GameObject>("TestCharacter_NoBody");
            if (gameObject == null)
            {
                ArchLog.LogDebug("无法加载模型资源");
                return;
            }
            ArchLog.LogInfo("加载模型资源");
            
            //注册相机组
            CameraGroupToken = Layer.GraphLayer.GetService<CameraGroupManager>().RegisterCharacter(this);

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
        }
    }
}
