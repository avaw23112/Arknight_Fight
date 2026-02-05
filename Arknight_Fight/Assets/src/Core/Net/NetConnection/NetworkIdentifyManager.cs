using System.Collections.Generic;
using Arch.Tools;
using Core.Net.NetEvent.ServerEvent;
using LayerBase.Core.Event;
using LayerBase.DI;
using Mirror;

namespace Core.Net
{
    public class NetworkIdentifyManager
    {
        public IService layContainer;
        
        private Dictionary<NetworkIdentifyToken, NetworkConnection> identifyTokenToConnection = new Dictionary<NetworkIdentifyToken, NetworkConnection>();
        
        public NetworkIdentifyManager(IService service)
        {
            this.layContainer = service;
            layContainer.Subscribe<LocalSRC_AcceptConnectEvent>(OnServerAcceptConnectEvent);
            layContainer.Subscribe<LocalSRC_LoseConnectEvent>(OnServerLoseConnectEvent);
        }

        //--------------事件监听------------------
        
        private EventHandledState OnServerAcceptConnectEvent(in LocalSRC_AcceptConnectEvent value)
        {
            var id = new NetworkIdentifyToken(value.conn);
            Register(id, value.conn);
            ArchLog.LogInfo($"{value.conn} 已经连接");
            return EventHandledState.Handled;
        }
        
        private EventHandledState OnServerLoseConnectEvent(in LocalSRC_LoseConnectEvent value)
        {
            var id = new NetworkIdentifyToken(value.conn);
            UnRegister(id);
            ArchLog.LogInfo($"{value.conn} 已经断开连接");
            return EventHandledState.Handled;
        }
        
        //--------------主动API-------------------
        
        public void Register(NetworkIdentifyToken token, NetworkConnection connection)
        {
            identifyTokenToConnection.Add(token, connection);
        }
        
        public void UnRegister(NetworkIdentifyToken token)
        {
            identifyTokenToConnection.Remove(token);
        }
        
        public NetworkConnection GetConnection(NetworkIdentifyToken token)
        {
            if (!identifyTokenToConnection.TryGetValue(token, out var connection))
                return null;
            return connection;
        }
        
        public bool Contains(NetworkIdentifyToken token)
        {
            return identifyTokenToConnection.ContainsKey(token);
        }
        
        public void Clear()
        {
            identifyTokenToConnection.Clear();
        }
        public bool TryGetConnection(NetworkIdentifyToken token, out NetworkConnection connection)
        {
            return identifyTokenToConnection.TryGetValue(token, out connection);
        }
    }
}