using Arch.Tools;
using Core.Net.Event.LocalEvent;
using Core.Net.Event.NetEvent.ClientMessage;
using Core.Net.Event.NetEvent.Commen;
using Core.Net.NetEvent.ClientEvent;
using Core.Net.NetEvent.ServerEvent;
using Core.Net.NetEvent.ServerMessage;
using Core.Net.NetEventBus;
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
        }

        #region 自定义网络事件
        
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
            
            layContainer.PostBubble(new LocalCTS_ChangedSceneEvent()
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
            if (NetworkServer.active)
            {
                return;
            }
            
            layContainer.PostBubble(new LocalSTC_ChangedSceneEvent());
        }
        
        /// <summary>
        /// 由客户端接收，处理服务器发送的场景切换事件
        /// </summary>
        /// <param name="obj"></param>
        private void OnServerChangeSceneMessage(STC_ChangeSceneMessage value)
        {
            if (NetworkServer.active)
            {
                return;
            }

            layContainer.PostBubble(new LocalSTC_ChangeSceneEvent());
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