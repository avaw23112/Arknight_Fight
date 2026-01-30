using Mirror;

namespace Core.Net.NetEvent.ServerEvent
{
    public struct ServerAcceptConnectEvent
    {
        public NetworkConnectionToClient conn;
        public ServerAcceptConnectEvent(NetworkConnectionToClient conn)
        {
            this.conn = conn;
        }
    }
    public struct ServerLoseConnectEvent
    {
        public NetworkConnectionToClient conn;
        public ServerLoseConnectEvent(NetworkConnectionToClient conn)
        {
            this.conn = conn;
        }
    }
}