using System;
using Arch;
using Arch.Core.Extensions;
using Arch.Tools;
using Core.Core.Context;
using Core.Core.Equip;
using Core.Core.Skill;
using Core.Core.StateMachine.StateMachineShell;
using Core.Core.StatModifier.Buff;
using Core.Core.StatModifier.Context;
using Core.Graph.Camera;
using Core.Graph.Camera.Mono;
using Core.Graph.PhysicsWrapper;
using Core.Entity.State;
using Core.Graph.Animation;
using Core.Net;
using Core.Net.Event.NetEvent.ClientMessage;
using Core.Net.NetEvent.ServerMessage;
using Core.Net.NetEventBus;
using LayerBase.Async;
using LayerBase.LayerHub;
using Layers;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Core.Entity
{
    /// <summary>
    /// 角色基类
    /// </summary>
    public abstract class Character :IDisposable
    {
        //基本组件
        public StateMachineShell StateMachineShell;
        public BuffController BuffController;
        public SkillController SkillController;
        public EquipController EquipController;
        public Arch.Core.Entity Entity;
        public GameObject gameObject;
        public AnimationRuntime AnimationController;
        
        //识别组件
        public NetworkIdentifyToken Identify;
        public CameraGroupToken CameraGroupToken = CameraGroupToken.Invalid;
        public bool IsLocalCharacter = false;
        
        // 控制层维护的瞬时状态（由 Control*System 写入，其他系统读取）
        public ViewState ViewState;
        public ActionState ActionState;
        
        //基础状态
        public Context<BaseMovementState> BaseMovementState;
        public Context<BaseDodgeState> BaseDodgeState;

        protected Character()
        {
            StateMachineShell = new StateMachineShell(this);
            SkillController = new SkillController(StateMachineShell);
            BuffController = new BuffController(StateMachineShell);
            EquipController = new EquipController(StateMachineShell);

            //TODO:Entity的组件必须先存在再修改,不能动态添加组件.
            Entity = NamedWorld.DefaultWord.Create(
                //基本组件
                new PositionComponent { Value = Vector3.zero },
                new RotationComponent { Value = Quaternion.identity },
                new CharacterTag() { isValid = true },
                new ViewComponent(),

                //物理组件
                new PhysicsProbeComponent(),
                new PhysicsContactComponent(),
                new CollisionToggleComponent(),
                // 默认启用 AutoClearForces，避免外力累计导致速度漂移
                RigidbodyComponent.Default,
                new KinematicVelocityComponent(),
                new KinematicDeltaComponent(),
                new GravityComponent(),
                new IsDodgeComponent()
                );
            
        }

        /// <summary>
        /// 一键为角色实体注册物理相关组件，重复调用安全且会更新配置。
        /// </summary>
        /// <param name="config">胶囊采样/碰撞配置。</param>
        /// <param name="enableCollision">是否参与碰撞/约束。</param>
        /// <param name="enableGravity">是否附加默认重力组件。</param>
        /// <param name="mass">刚体质量，<=0 视为静态。</param>
        public void RegisterPhysics(in PhysicsProbeConfig config, bool enableCollision = true, bool enableGravity = true, float mass = 1f)
        {
            PhysicsProbeConfig runtimeConfig = config;
            if (runtimeConfig.IgnoreColliderInstanceId == 0 && gameObject != null)
            {
                // 默认忽略角色自身主碰撞体，避免采样误判为墙/地面。
                Collider selfCollider = gameObject.GetComponent<Collider>();
                if (selfCollider == null)
                {
                    selfCollider = gameObject.GetComponentInChildren<Collider>();
                }
                if (selfCollider != null)
                {
                    runtimeConfig.IgnoreColliderInstanceId = selfCollider.GetInstanceID();
                }
            }

            PhysicsEntityBootstrap.EnsurePhysicsComponents(Entity, runtimeConfig, enableCollision);

            // 配置刚体质量（EnsurePhysicsComponents 已保证组件存在）。
            ref var body = ref Entity.Get<RigidbodyComponent>();
            body.Mass = mass;
            // 角色采用“每帧消费外力”的模式，注册时强制清理历史力并开启自动清零。
            body.AccumulatedForce = Vector3.zero;
            body.AutoClearForces = true;

            // 按需开关重力。
            if (enableGravity)
            {
                if (!Entity.Has<GravityComponent>())
                {
                    Entity.Set(GravityComponent.Default);
                }
                else
                {
                    ref var gravity = ref Entity.Get<GravityComponent>();
                    gravity.Enabled = true;
                }
            }
            else if (Entity.Has<GravityComponent>())
            {
                ref var gravity = ref Entity.Get<GravityComponent>();
                gravity.Enabled = false;
            }
        }

        public void SyncPosition(Vector3 position)
        {
            Entity.Set(new PositionComponent { Value = position });
        }
        
        public void SyncQuaternion(Quaternion quaternion)
        {
            Entity.Set(new RotationComponent { Value = quaternion });
        }
        
        public void UploadingCharacterState()
        {
            if (!gameObject)
            {
                ArchLog.LogError("此角色尚未初始化资源");
                return;
            }
            
            ref var position = ref Entity.Get<PositionComponent>();
            Vector3 entityPos = position.Value;
            Transform t = gameObject.transform;

            if ((t.position - entityPos).sqrMagnitude >= 0.01f) // ~0.1m 阈值
            {
                NET_EVENTBUS.SendToServerOrBroadCast(new STC_CharacterPositionSyncMessage()
                {
                    Identity = Identify,
                    Position = entityPos
                }, new CTS_CharacterPositionSyncMessage()
                {
                    position = entityPos
                });
            }
        }

        public Vector3 WorldToLocal(Vector3 worldDir)
        {
            return gameObject.GetComponent<ViewRigDriver>().yawRoot.InverseTransformDirection(worldDir);
        }

        public Vector3 LocalToWorld(Vector3 localDir)
        { 
            return  gameObject.GetComponent<ViewRigDriver>().yawRoot.TransformDirection(localDir);
        }
        public Vector3 Forward() => gameObject.GetComponent<ViewRigDriver>().yawRoot.forward;
        
        public abstract LBTask Init();
 
        public void Dispose()
        {
            IsLocalCharacter = false;
            NamedWorld.DefaultWord.Destroy(Entity);
            Object.Destroy(gameObject);
        }
    }
}
