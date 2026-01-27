using Mirror;

namespace Core.Net.NetEvent.ServerEvent
{
    public struct ServerAcceptErrorEvent
    {
        public NetworkConnectionToClient conn;
        public TransportError error;
        public string reason;
        public ServerAcceptErrorEvent(NetworkConnectionToClient conn, TransportError error, string reason)
        {
            this.conn = conn;
            this.error = error;
            this.reason = reason;
        }
    }
}