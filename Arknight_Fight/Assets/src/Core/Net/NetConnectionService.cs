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
        private const int DefaultPort = 7777;

        private NetworkConnectionManager m_networkManager ;
        private NetworkIdentifyManager m_networkIdentifyManager ;
        private ClientStateTracer m_clientStateTracer;
        private int? m_configuredPort;
        
        public void ConfigureServices(IServiceCollection services)
        {
            m_networkIdentifyManager = new NetworkIdentifyManager(this);
            m_clientStateTracer = new ClientStateTracer(this);
            
            // 懒加载 NetworkConnectionManager，防止尚未配置时注册一个 null 单例。
            services.AddSingleton<NetworkConnectionManager>(_ =>
            {
                EnsureNetworkManager(m_configuredPort ?? DefaultPort);
                return m_networkManager;
            });
            services.AddSingleton(m_networkIdentifyManager);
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
            m_configuredPort = networkCommendConfigEvent.port;
            EnsureNetworkManager(networkCommendConfigEvent.port);

            var transport = m_networkManager.GetComponent<KcpTransport>();
            transport.Port = networkCommendConfigEvent.port;

            m_networkIdentifyManager.layContainer = this;
            
            //禁止自动托管游戏事件,转而用事件命令完成
            m_networkManager.autoCreatePlayer = false;
            return EventHandledState.Handled;
        }

        /// <summary>
        /// 确保 NetworkConnectionManager 存在；如果已有 NetworkManager.singleton 则复用，否则创建。
        /// </summary>
        private void EnsureNetworkManager(int port)
        {
            if (m_networkManager)
            {
                return;
            }

            if (NetworkManager.singleton)
            {
                // 复用已有 NetworkManager，确保 Transport 存在
                m_networkManager = NetworkManager.singleton as NetworkConnectionManager
                                   ?? NetworkManager.singleton.GetComponent<NetworkConnectionManager>()
                                   ?? NetworkManager.singleton.gameObject.AddComponent<NetworkConnectionManager>();

                var transportExisting = NetworkManager.singleton.transport;
                if (!transportExisting)
                {
                    transportExisting = NetworkManager.singleton.gameObject.AddComponent<KcpTransport>();
                }

                if (transportExisting is KcpTransport kcpExisting)
                {
                    kcpExisting.Port = (ushort)port;
                }

                NetworkManager.singleton.transport = transportExisting;
                m_networkManager.transport = transportExisting;
            }
            else
            {
                var root = new GameObject("[NetworkRuntime]");
                Object.DontDestroyOnLoad(root);

                // 先添加 Transport，再添加 NetworkManager，避免 Awake 时报缺失 Transport。
                var transport = root.AddComponent<KcpTransport>();
                transport.Port = (ushort)port;

                m_networkManager = root.AddComponent<NetworkConnectionManager>();
                m_networkManager.transport = transport;
            }

            m_networkManager.layContainer = this;
            m_networkIdentifyManager.layContainer = this;
            m_networkManager.autoCreatePlayer = false;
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
