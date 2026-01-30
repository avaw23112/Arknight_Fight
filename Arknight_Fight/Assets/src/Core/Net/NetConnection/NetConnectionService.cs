using Arch.Tools;
using Core.Net.NetEvent;
using kcp2k;
using LayerBase.Core.Event;
using LayerBase.DI;
using LayerBase.Layers;
using Layers;
using Mirror;
using UnityEngine;

namespace Core.Net
{
    [OwnerLayer(typeof(NetLayer))]
    public class NetConnectionService : IService
    {
        private NetworkConnectionManager m_networkManager;
        private NetworkIdentifyManager m_networkIdentifyManager;
        
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddSingleton(m_networkManager);
            
            this.Subscribe<NetworkServerStartEvent>(OnNetworkServerStartEvent);
            this.Subscribe<NetworkClientRequireConnectEvent>(OnNetworkClientRequireConnectEvent);
            this.Subscribe<NetworkConfigEvent>(OnCreateNetworkManager);
            this.Subscribe<NetworkStopEvent>(OnNetworkStopEvent);
        }
        
        /// <summary>
        /// 客户端请求网络连接事件
        /// </summary>
        /// <param name="netEvent"></param>
        /// <returns></returns>
        private EventHandledState OnNetworkClientRequireConnectEvent(in NetworkClientRequireConnectEvent netEvent)
        {
            m_networkManager.RequestConnect(netEvent.address);
            return EventHandledState.Handled;
        }
        
        /// <summary>
        /// 配置网络管理器
        /// TODO:后续还需修改Transport
        /// </summary>
        /// <param name="networkConfigEvent"></param>
        /// <returns></returns>
        private EventHandledState OnCreateNetworkManager(in NetworkConfigEvent  networkConfigEvent)
        {
            if (NetworkManager.singleton)
            {
                var transport = NetworkManager.singleton.GetComponent<KcpTransport>();
                transport.Port = networkConfigEvent.port;
            }
            else
            {
                var root = new GameObject("[NetworkRuntime]"); 
                Object.DontDestroyOnLoad(root);
                var transport = root.AddComponent<KcpTransport>(); 
                
                transport.Port = networkConfigEvent.port;             
            
                m_networkManager = root.AddComponent<NetworkConnectionManager>();
                m_networkManager.transport = transport;
                m_networkManager.layContainer = this;
                
                m_networkIdentifyManager = new NetworkIdentifyManager();
                m_networkIdentifyManager.layContainer = this;
            
                //禁止自动托管游戏事件,转而用事件命令完成
                m_networkManager.autoCreatePlayer = false;
            }
            return EventHandledState.Handled;
        }
        
        private EventHandledState OnNetworkStopEvent(in NetworkStopEvent networkEvent)
        {
            if (!m_networkManager)
            {
                ArchLog.LogError("尚未配置网络");
                return EventHandledState.Handled;
            }
            if (!m_networkManager.isNetworkActive)
            {
                ArchLog.LogError("网络不可用");
                return EventHandledState.Handled;
            }
            
            //直接全部关闭
            m_networkManager.StopHost();
            return EventHandledState.Handled;
        }
        
        public EventHandledState OnNetworkServerStartEvent(in NetworkServerStartEvent networkServerEvent)
        {
            if (!m_networkManager)
            {
                ArchLog.LogError("尚未配置网络");
                return EventHandledState.Handled;
            }
            if (!m_networkManager.isNetworkActive)
            {
                ArchLog.LogError("网络不可用");
                return EventHandledState.Handled;
            }
            switch (networkServerEvent.type)
            {
                case NetworkStartType.Client:
                    m_networkManager.StartClient();
                    break;
                case NetworkStartType.Host:
                    m_networkManager.StartHost();
                    break;
                case NetworkStartType.Server:
                    m_networkManager.StartServer();
                    break;
            }
            return EventHandledState.Handled;
        }
    }
}