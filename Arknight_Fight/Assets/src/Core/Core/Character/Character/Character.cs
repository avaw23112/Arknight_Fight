using System;
using Arch;
using Arch.Core.Extensions;
using Arch.Tools;
using Core.Core.Affect.Impact;
using Core.Core.Attack.Attack;
using Core.Core.Skill;
using Core.Core.StateMachine.StateMachineShell;
using Core.Core.StatModifier.Buff;
using Core.Net;
using Core.Net.Event.NetEvent.ClientMessage;
using Core.Net.NetEvent.ServerMessage;
using Core.Net.NetEventBus;
using LayerBase.Async;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Core.Entity
{
    /// <summary>
    /// 角色基类
    /// </summary>
    public abstract class Character :IDisposable
    {
        public NetworkIdentifyToken Identify;
        public StateMachineShell StateMachineShell;
        public BuffController BuffController;
        public SkillController SkillController;
        public Arch.Core.Entity Entity;
        public GameObject gameObject;
        
        public bool IsLocalCharacter = false;
        
        protected Character()
        {
            StateMachineShell = new StateMachineShell();
            SkillController = new SkillController(StateMachineShell);
            BuffController = new BuffController(StateMachineShell);
            Entity = NamedWorld.DefaultWord.Create(
                new PositionComponent { Value = Vector3.zero },
                new RotationComponent { Value = Quaternion.identity },
                new CharacterTag() { isValid = true });
        }
        
        public void SyncPosition(Vector3 position)
        {
            if (IsLocalCharacter)
            {
                ArchLog.LogError("本地角色不应该由服务器同步，此乃客户端权威");
                return;
            }
            
            Entity.Set(new PositionComponent { Value = position });
        }
        
        public void SyncQuaternion(Quaternion quaternion)
        {
            if (IsLocalCharacter)
            {
                ArchLog.LogError("本地角色不应该由服务器同步，此乃客户端权威");
                return;
            }
            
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
            ref var rotation = ref Entity.Get<RotationComponent>();

            Vector3 entityPos = position.Value;
            Quaternion entityRot = rotation.Value;

            Transform t = gameObject.transform;

            if ((t.position - entityPos).sqrMagnitude >= 0.01f) // ~0.1m 阈值
            {
                t.position = entityPos;

                NET_EVENTBUS.SendToServerOrBroadCast(new STC_CharacterPositionSyncMessage()
                {
                    Identity = Identify,
                    Position = entityPos
                }, new CTS_CharacterPositionSyncMessage()
                {
                    position = entityPos
                });
            }

            if (Quaternion.Angle(t.rotation, entityRot) >= 0.1f)
            {
                t.rotation = entityRot;

                NET_EVENTBUS.SendToServerOrBroadCast(new STC_CharacterQuaternionSyncMessage()
                {
                    Identity = Identify,
                    Rotation = entityRot,
                }, new CTS_CharacterQuaternionSyncMessage()
                {
                    rotation = entityRot
                });
            }
        }
        
        public abstract LBTask Init();
 
        public void Dispose()
        {
            IsLocalCharacter = false;
            NamedWorld.DefaultWord.Destroy(Entity);
            Object.Destroy(gameObject);
        }
    }
}
