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
        NetworkConnectionManager networkManager;
        
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddSingleton(networkManager);
            
            this.Subscribe<NetworkStartEvent>(OnNetworkStartEvent);
            this.Subscribe<NetworkConfigEvent>(OnCreateNetworkManager);
            this.Subscribe<NetworkStopEvent>(OnNetworkStopEvent);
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
            
                networkManager = root.AddComponent<NetworkConnectionManager>();
                networkManager.transport = transport;
            
                //禁止自动托管游戏事件,转而用事件命令完成
                networkManager.autoCreatePlayer = false;
            }
            return EventHandledState.Handled;
        }
        
        private EventHandledState OnNetworkStopEvent(in NetworkStopEvent networkEvent)
        {
            if (!networkManager)
            {
                ArchLog.LogError("尚未配置网络");
                return EventHandledState.Handled;
            }
            if (!networkManager.isNetworkActive)
            {
                ArchLog.LogError("网络不可用");
                return EventHandledState.Handled;
            }
            
            //直接全部关闭
            networkManager.StopHost();
            return EventHandledState.Handled;
        }
        
        public EventHandledState OnNetworkStartEvent(in NetworkStartEvent networkEvent)
        {
            if (!networkManager)
            {
                ArchLog.LogError("尚未配置网络");
                return EventHandledState.Handled;
            }
            if (!networkManager.isNetworkActive)
            {
                ArchLog.LogError("网络不可用");
                return EventHandledState.Handled;
            }
            switch (networkEvent.type)
            {
                case NetworkStartType.Client:
                    networkManager.StartClient();
                    break;
                case NetworkStartType.Host:
                    networkManager.StartHost();
                    break;
                case NetworkStartType.Server:
                    networkManager.StartServer();
                    break;
            }
            return EventHandledState.Handled;
        }
    }
}