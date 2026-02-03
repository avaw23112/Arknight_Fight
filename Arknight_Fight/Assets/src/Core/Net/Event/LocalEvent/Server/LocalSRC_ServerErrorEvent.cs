using Mirror;

namespace Core.Net.NetEvent.ServerEvent
{
    public struct LocalSRC_AcceptErrorEvent
    {
        public NetworkConnectionToClient conn;
        public TransportError error;
        public string reason;
        public LocalSRC_AcceptErrorEvent(NetworkConnectionToClient conn, TransportError error, string reason)
        {
            this.conn = conn;
            this.error = error;
            this.reason = reason;
        }
    }
}