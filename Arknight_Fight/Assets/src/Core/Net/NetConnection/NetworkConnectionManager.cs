using System;
using System.Linq;
using Arch.Tools;
using Core.Core.Attack;
using Core.Net.Event.LocalEvent;
using Core.Net.Event.LocalEvent.Server;
using Core.Net.Event.NetEvent.ClientMessage;
using Core.Net.Event.NetEvent.Commen;
using Core.Net.NetEvent.ClientEvent;
using Core.Net.NetEvent.ServerEvent;
using Core.Net.NetEvent.ServerMessage;
using Core.Net.NetEventBus;
using Core.Net.NetEvent.NetEvent.State;
using LayerBase.DI;
using Mirror;

namespace Core.Net
{
    /// <summary>
    /// 统一管理所有网络事件，并且将网络事件转化为层级事件
    /// </summary>
    public class NetworkConnectionManager : NetworkManager
    {
        public IService layContainer;
        public NetworkConnectionManager(IService  service)
        {
            layContainer = service;
            
            NET_EVENTBUS.SubscribeClient<STC_ChangeSceneMessage>(OnServerChangeSceneMessage);
            NET_EVENTBUS.SubscribeClient<STC_ChangedSceneMessage>(OnServerChangedSceneMessage);

            NET_EVENTBUS.SubscribeServer<CTS_ChangedSceneMessage>(OnClientChangedSceneMessage);
     
            
            //角色状态机同步
            NET_EVENTBUS.SubscribeClient<STC_ChangeCharacterStateMessage>(OnServerCharacterChangeStateMessage);
            NET_EVENTBUS.SubscribeServer<CTS_ChangeCharacterStateMessage>(OnClientCharacterChangeStateMessage);
            NET_EVENTBUS.SubscribeClient<STC_ChangeEquipStateMessage>(OnServerCharacterChangeEquipStateMessage);
            NET_EVENTBUS.SubscribeServer<CTS_ChangeEquipStateMessage>(OnClientCharacterChangeEquipStateMessage);
            
            //角色基本数据同步
            NET_EVENTBUS.SubscribeClient<STC_CharacterPositionSyncMessage>(OnServerCharacterPositionSyncMessage);
            NET_EVENTBUS.SubscribeServer<CTS_CharacterPositionSyncMessage>(OnClientCharacterPositionSyncMessage);
            NET_EVENTBUS.SubscribeClient<STC_CharacterQuaternionSyncMessage>(OnServerCharacterQuaternionSyncMessage);
            NET_EVENTBUS.SubscribeServer<CTS_CharacterQuaternionSyncMessage>(OnClientCharacterQuaternionSyncMessage);
            
            //角色管理
            NET_EVENTBUS.SubscribeClient<STC_CreateCharacterMessage>(OnServerCreateCharacter);
            NET_EVENTBUS.SubscribeClient<STC_DestroyCharacterMessage>(OnServerDestroyCharacter);
            NET_EVENTBUS.SubscribeServer<CTS_CreateCharacterMessage>(OnClientCreateCharacter);
            NET_EVENTBUS.SubscribeClient<CTS_DestroyCharacterMessage>(OnClientDestroyCharacter);

            // 实体管理（Boss/Enemy）
            NET_EVENTBUS.SubscribeClient<STC_CreateEntityMessage>(OnServerCreateEntity);
            NET_EVENTBUS.SubscribeClient<STC_DestroyEntityMessage>(OnServerDestroyEntity);
            NET_EVENTBUS.SubscribeClient<STC_CreateEntitiesMessage>(OnServerCreateEntities);
            NET_EVENTBUS.SubscribeClient<STC_DestroyEntitiesMessage>(OnServerDestroyEntities);
            NET_EVENTBUS.SubscribeClient<STC_EntityWorldStateSyncMessage>(OnServerEntityWorldStateSync);

            // 攻击命中确认
            NET_EVENTBUS.SubscribeServer<CTS_AttackHitMessage>(OnClientAttackHit);
            NET_EVENTBUS.SubscribeServer<CTS_AttackHitBatchMessage>(OnClientAttackHitBatch);
            NET_EVENTBUS.SubscribeClient<STC_AttackHitMessage>(OnServerAttackHit);
            NET_EVENTBUS.SubscribeClient<STC_AttackHitBatchMessage>(OnServerAttackHitBatch);
        }

  
        #region 自定义网络事件

        private void OnClientDestroyCharacter(CTS_DestroyCharacterMessage obj)
        {
            layContainer.PostBubble(new LocalSRC_DestroyCharacterEvent()
            {
                identifyToken = obj.identifyToken,
            });
        }

        private void OnClientCreateCharacter(NetworkConnectionToClient arg1, CTS_CreateCharacterMessage arg2)
        {
            layContainer.PostBubble(new LocalSRC_CreateCharacterEvent()
            {
                identifyToken = new NetworkIdentifyToken(arg1),
                characterToken = arg2.characterToken,
                equipTokens = arg2.equipTokens,
                equipTokensSlotIndex = arg2.equipTokensSlotIndex,
                skillTokens = arg2.skillTokens,
                position = arg2.position,
                rotation = arg2.rotation
            });
        }

        private void OnServerDestroyCharacter(STC_DestroyCharacterMessage obj)
        {
            layContainer.PostBubble(new LocalCRS_DestroyCharacterEvent()
            {
                identifyToken = obj.identifyToken
            });
        }

        private void OnServerCreateCharacter(STC_CreateCharacterMessage obj)
        {
            layContainer.PostBubble(new LocalCRS_CreateCharacterEvent()
            {
                characterToken = obj.characterToken,
                equipTokens = obj.equipTokens,
                equipTokensSlotIndex = obj.equipSlotIndex,
                skillTokens = obj.skillTokens,
                position = obj.position,
                rotation = obj.rotation,
                identifyToken = obj.identifyToken
            });
        }

        private void OnServerCreateEntity(STC_CreateEntityMessage obj)
        {
            layContainer.PostBubble(new LocalCRS_CreateEntityEvent
            {
                isBoss = obj.isBoss,
                tokenId = obj.tokenId,
                position = obj.position,
                rotation = obj.rotation,
                enablePhysics = obj.enablePhysics,
                netToken = obj.netToken
            });
        }

        private void OnServerDestroyEntity(STC_DestroyEntityMessage obj)
        {
            layContainer.PostBubble(new LocalCRS_DestroyEntityEvent
            {
                netToken = obj.netToken
            });
        }

        private void OnServerCreateEntities(STC_CreateEntitiesMessage obj)
        {
            layContainer.PostBubble(new LocalCRS_CreateEntitiesEvent
            {
                items = obj.items is { Length: >0 }
                    ? obj.items.Select(m => new LocalCRS_CreateEntityEvent
                    {
                        isBoss = m.isBoss,
                        tokenId = m.tokenId,
                        position = m.position,
                        rotation = m.rotation,
                        enablePhysics = m.enablePhysics,
                        netToken = m.netToken
                    }).ToArray()
                    : Array.Empty<LocalCRS_CreateEntityEvent>()
            });
        }

        private void OnServerDestroyEntities(STC_DestroyEntitiesMessage obj)
        {
            layContainer.PostBubble(new LocalCRS_DestroyEntitiesEvent
            {
                tokens = obj.tokens ?? Array.Empty<NetEntityToken>()
            });
        }

        private void OnServerEntityWorldStateSync(STC_EntityWorldStateSyncMessage obj)
        {
            layContainer.PostBubble(new LocalCRS_EntityWorldStateSyncEvent
            {
                state = new EntitiesWorldState
                {
                    SchemaVersion = obj.schemaVersion,
                    Payload = obj.payload
                }
            });
        }

        private void OnClientAttackHit(NetworkConnectionToClient conn, CTS_AttackHitMessage msg)
        {
            if (!NetworkServer.active) return;
            layContainer.PostBubble(new LocalSRC_AttackHitEvent
            {
                identifyToken = new NetworkIdentifyToken(conn),
                command = msg.command
            });
        }

        private void OnClientAttackHitBatch(NetworkConnectionToClient conn, CTS_AttackHitBatchMessage msg)
        {
            if (!NetworkServer.active) return;
            layContainer.PostBubble(new LocalSRC_AttackHitBatchEvent
            {
                identifyToken = new NetworkIdentifyToken(conn),
                batch = msg.batch
            });
        }

        private void OnServerAttackHit(STC_AttackHitMessage msg)
        {
            layContainer.PostBubble(new LocalCRS_AttackHitEvent
            {
                command = msg.command
            });
        }

        private void OnServerAttackHitBatch(STC_AttackHitBatchMessage msg)
        {
            layContainer.PostBubble(new LocalCRS_AttackHitBatchEvent
            {
                batch = msg.batch
            });
        }

        private void OnServerCharacterQuaternionSyncMessage(STC_CharacterQuaternionSyncMessage obj)
        {
            layContainer.PostBubble(new LocalCRS_CharacterQuaternionSyncMessage()
            {
                identifyToken = obj.Identity,
                quaternion = obj.Rotation
            });
        }
        
        private void OnServerCharacterPositionSyncMessage(STC_CharacterPositionSyncMessage obj)
        {
            layContainer.PostBubble(new LocalCRS_CharacterPositionSyncMessage()
            {
                identifyToken = obj.Identity,
                position = obj.Position
            }); 
        }
        
        private void OnClientCharacterQuaternionSyncMessage(NetworkConnectionToClient arg1, CTS_CharacterQuaternionSyncMessage arg2)
        {
            if (!NetworkServer.active)
            {
                return;
            }
            layContainer.PostBubble(new LocalSRC_CharacterQuaternionSyncMessage()
            {
                identity = new NetworkIdentifyToken(arg1),
                rotation = arg2.rotation
            });
        }
        private void OnClientCharacterPositionSyncMessage(NetworkConnectionToClient arg1, CTS_CharacterPositionSyncMessage arg2)
        {
            if (!NetworkServer.active)
            {
                return;
            }
            layContainer.PostBubble(new LocalSRC_CharacterPositionSyncMessage()
            {
                identity = new NetworkIdentifyToken(arg1),
                position = arg2.position
            });
        }
        private void OnServerCharacterChangeEquipStateMessage(STC_ChangeEquipStateMessage obj)
        {
            layContainer.PostBubble(new LocalCRS_ChangeEquipStateMessage()
            {
                Token = obj.Token,
                Identity = obj.Identity
            });
        }
        private void OnClientCharacterChangeEquipStateMessage(NetworkConnectionToClient arg1, CTS_ChangeEquipStateMessage arg2)
        {
            if (!NetworkServer.active)
            {
                return;
            }
            
            layContainer.PostBubble(new LocalSRC_ChangeEquipStateMessage()
            {
                stateMachineToken = arg2.token,
                identifyToken = new NetworkIdentifyToken(arg1)
            });
        }
        private void OnServerCharacterChangeStateMessage(STC_ChangeCharacterStateMessage obj)
        {
            layContainer.PostBubble(new LocalCRS_ChangeCharacterStateMessage()
            {
                Token = obj.Token,
                Identity = obj.Identity
            });
        }

        private void OnClientCharacterChangeStateMessage(NetworkConnectionToClient arg1, CTS_ChangeCharacterStateMessage arg2)
        {
            if (!NetworkServer.active)
            {
                return;
            }
            
            layContainer.PostBubble(new LocalSRC_ChangeCharacterStateMessage()
            {
                stateMachineToken = arg2.token,
                identifyToken = new NetworkIdentifyToken(arg1)
            });
        }
        
        private void OnClientChangedSceneMessage(NetworkConnectionToClient arg1, CTS_ChangedSceneMessage arg2)
        {
            if (!NetworkServer.active)
            {
                return;
            }

            if (arg2.flag == NetworkFlag.Failed)
            {
                ArchLog.LogError(arg2.message);
                return;
            }
            
            layContainer.PostBubble(new LocalSRC_ChangedSceneEvent()
            {
                token =  new NetworkIdentifyToken(arg1.connectionId),
                SceneName = arg2.sceneName
            });
        }
        
        /// <summary>
        /// 由客户端接受，处理服务器发送的场景转化完毕事件
        /// </summary>
        /// <param name="value"></param>
        private void OnServerChangedSceneMessage(STC_ChangedSceneMessage value)
        {
            layContainer.PostBubble(new LocalCRS_ChangedSceneEvent());
        }
        
        /// <summary>
        /// 由客户端接收，处理服务器发送的场景切换事件
        /// </summary>
        /// <param name="obj"></param>
        private void OnServerChangeSceneMessage(STC_ChangeSceneMessage value)
        {
            layContainer.PostBubble(new LocalCRS_ChangeSceneEvent());
        }
        
        
        #endregion
     

        /// <summary>
        /// 客户端请求连接服务器
        /// </summary>
        /// <param name="address"></param>
        /// <returns></returns>
        public bool RequestConnect(string address)
        {
            if (NetworkClient.active)
                return false;                             // 已经在连接/已连接：拒绝重复连接

            networkAddress = address;                     // 设置要连接的服务器地址

            if (transport == null)
            {
                ArchLog.LogError("No Transport assigned on NetworkManager."); // 没Transport就无法连接
                return false;
            }

            StartClient();

            return true;                                  // 成功发起连接
        }
        
 
        
        #region 客户端网络事件
        
        
        /// <summary>
        /// 当该客户端连接上服务器时调用
        /// </summary>
        public override void OnClientConnect()
        {
            layContainer.PostBubble(new LocalCRS_ConnectedEvent());
            base.OnClientConnect();
        }
        
        /// <summary>
        /// 当该客户端断开连接时调用
        /// </summary>
        public override void OnClientDisconnect()
        {
            layContainer.PostBubble(new LocalCRS_DisconnectedEvent());
            base.OnClientDisconnect();
        }
        
        /// <summary>
        /// 当该客户端的连接出现问题时调用
        /// </summary>
        public override void OnClientError(TransportError error, string reason)
        {
            layContainer.PostBubble(new LocalCRS_ErrorEvent(error,reason));
            base.OnClientError(error, reason);
        }
        
        
        #endregion
        
        #region 服务器网络事件
        
        /// <summary>
        /// 当作为服务器接受到一个连接请求时触发
        /// </summary>
        /// <param name="conn"></param>
        public override void OnServerConnect(NetworkConnectionToClient conn)
        {
            layContainer.PostBubble(new LocalSRC_AcceptConnectEvent(conn));
            base.OnServerConnect(conn);
        }
        
        /// <summary>
        /// 当作为服务器得知一个连接断开时触发
        /// </summary>
        public override void OnServerDisconnect(NetworkConnectionToClient conn)
        {
            layContainer.PostBubble(new LocalSRC_LoseConnectEvent(conn));
            base.OnServerDisconnect(conn);
        }
        
        /// <summary>
        /// 当服务器出现错误时触发
        /// </summary>
        /// <param name="conn"></param>
        /// <param name="error"></param>
        /// <param name="reason"></param>
        public override void OnServerError(NetworkConnectionToClient conn, TransportError error, string reason)
        {
            layContainer.PostBubble(new LocalSRC_AcceptErrorEvent(conn,error, reason));
            base.OnServerError(conn, error, reason);
        }

        #endregion
    }
}
