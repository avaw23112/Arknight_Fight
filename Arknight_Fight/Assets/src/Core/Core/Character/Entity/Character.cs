using System;
using Arch;
using Arch.Core.Extensions;
using Arch.Tools;
using Core.Core.StateMachine;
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
    public abstract class Character :IDisposable
    {
        public NetworkIdentifyToken Identify;
        public CharacterStateMachine StateMachine;
        public BuffController BuffController;
        public Arch.Core.Entity Entity;
        public GameObject gameObject;
        
        public bool IsLocalCharacter = false;
        
        protected Character()
        {
            StateMachine = new EmptyCharacterState();
            StateMachine.Character = this;
            BuffController = new BuffController();
            Entity = NamedWorld.DefaultWord.Create(new PositionComponent(),new QuaternionComponent());
        }
        
        public void SyncPosition(Vector3 position)
        {
            if (IsLocalCharacter)
            {
                ArchLog.LogError("本地角色不应该由服务器同步，此乃客户端权威");
                return;
            }
            
            Entity.Set<PositionComponent>(new PositionComponent()
            {
                x = position.x,
                y = position.y,
                z = position.z
            });
        }
        
        public void SyncQuaternion(Quaternion quaternion)
        {
            if (IsLocalCharacter)
            {
                ArchLog.LogError("本地角色不应该由服务器同步，此乃客户端权威");
                return;
            }
            
            Entity.Set<QuaternionComponent>(new QuaternionComponent()
            {
                x = quaternion.x,
                y = quaternion.y,
                z = quaternion.z,
                w = quaternion.w
            });
        }
        
        public void UploadingCharacterState()
        {
            if (!gameObject)
            {
                ArchLog.LogError("此角色尚未初始化资源");
                return;
            }
            
            ref var position = ref Entity.Get<PositionComponent>();
            ref var rotation = ref Entity.Get<QuaternionComponent>();
            bool isDirty = false;
            
            //如果角色的数据位置和游戏对象的位置差距超出阈值，则进行一次同步
            Vector3 vector3 = gameObject.transform.position;
            if (Mathf.Abs(position.x - vector3.x) >= 0.1f ||
                Mathf.Abs(position.y - vector3.y) >= 0.1f ||
                Mathf.Abs(position.z - vector3.z) >= 0.1f)
            {
                position.x = vector3.x;
                position.y = vector3.y;
                position.z = vector3.z;

                NET_EVENTBUS.SendToServerOrBroadCast(new STC_CharacterPositionSyncMessage()
                {
                    Identity = Identify,
                    Position = vector3
                },new CTS_CharacterPositionSyncMessage()
                {
                    position = vector3
                });
            }
            
            var quaternion = gameObject.transform.rotation;
            if (Mathf.Abs(rotation.x - quaternion.x) >= 0.1f ||
                Mathf.Abs(rotation.y - quaternion.y) >= 0.1f ||
                Mathf.Abs(rotation.z - quaternion.z) >= 0.1f ||
                Mathf.Abs(rotation.w - quaternion.w) >= 0.1f)
            {
                quaternion.x = quaternion.x;
                quaternion.y = quaternion.y;
                quaternion.z = quaternion.z;
                quaternion.w = quaternion.w;

                NET_EVENTBUS.SendToServerOrBroadCast(new STC_CharacterQuaternionSyncMessage()
                {
                    Identity = Identify,
                    Rotation = quaternion,
                }, new CTS_CharacterQuaternionSyncMessage()
                {
                    rotation = quaternion
                });
            }
        }
        
        /// <summary>
        /// 绑定数值上下文，同时创建将上下文绑定到Entity.
        /// </summary>
        /// <param name="entity"></param>
        public abstract LBTask Init();
        
        public void Dispose()
        {
            IsLocalCharacter = false;
            NamedWorld.DefaultWord.Destroy(Entity);
            Object.Destroy(gameObject);
        }
    }
}
