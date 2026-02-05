using Arch.Tools;
using Core.Core.Scene;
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
        private NetworkConnectionManager m_networkManager ;
        private NetworkIdentifyManager m_networkIdentifyManager ;
        private ClientStateTracer m_clientStateTracer;
        
        public void ConfigureServices(IServiceCollection services)
        {
            m_networkIdentifyManager = new NetworkIdentifyManager(this);
            m_clientStateTracer = new ClientStateTracer(this);
            
            services.AddSingleton(m_networkManager);
            services.AddSingleton(m_clientStateTracer);
            
            this.Subscribe<NetworkCommendServerStartEvent>(OnNetworkServerStartEvent);
            this.Subscribe<NetworkCommendClientRequireConnectEvent>(OnNetworkClientRequireConnectEvent);
            this.Subscribe<NetworkCommendConfigEvent>(OnCreateNetworkManager);
            this.Subscribe<NetworkCommendStopEvent>(OnNetworkStopEvent);
        }
        
        /// <summary>
        /// 客户端请求网络连接事件
        /// </summary>
        /// <param name="netEvent"></param>
        /// <returns></returns>
        private EventHandledState OnNetworkClientRequireConnectEvent(in NetworkCommendClientRequireConnectEvent netEvent)
        {
            m_networkManager.RequestConnect(netEvent.address);
            return EventHandledState.Handled;
        }
        
        /// <summary>
        /// 配置网络管理器
        /// TODO:后续还需修改Transport
        /// </summary>
        /// <param name="networkCommendConfigEvent"></param>
        /// <returns></returns>
        private EventHandledState OnCreateNetworkManager(in NetworkCommendConfigEvent  networkCommendConfigEvent)
        {
            if (NetworkManager.singleton)
            {
                var transport = NetworkManager.singleton.GetComponent<KcpTransport>();
                transport.Port = networkCommendConfigEvent.port;
            }
            else
            {
                var root = new GameObject("[NetworkRuntime]"); 
                Object.DontDestroyOnLoad(root);
                var transport = root.AddComponent<KcpTransport>(); 
                
                transport.Port = networkCommendConfigEvent.port;             
            
                m_networkManager = root.AddComponent<NetworkConnectionManager>();
                m_networkManager.transport = transport;
                m_networkManager.layContainer = this;
                
                m_networkIdentifyManager.layContainer = this;

            
                //禁止自动托管游戏事件,转而用事件命令完成
                m_networkManager.autoCreatePlayer = false;
            }
            return EventHandledState.Handled;
        }
        
        private EventHandledState OnNetworkStopEvent(in NetworkCommendStopEvent networkCommendEvent)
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
        
        public EventHandledState OnNetworkServerStartEvent(in NetworkCommendServerStartEvent networkCommendServerEvent)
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
            switch (networkCommendServerEvent.type)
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