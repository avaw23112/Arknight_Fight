using Mirror;

namespace Core.Net.NetEvent.ServerEvent
{
    public struct LocalSRC_AcceptConnectEvent
    {
        public NetworkConnectionToClient conn;
        public LocalSRC_AcceptConnectEvent(NetworkConnectionToClient conn)
        {
            this.conn = conn;
        }
    }
    public struct LocalSRC_LoseConnectEvent
    {
        public NetworkConnectionToClient conn;
        public LocalSRC_LoseConnectEvent(NetworkConnectionToClient conn)
        {
            this.conn = conn;
        }
    }
}