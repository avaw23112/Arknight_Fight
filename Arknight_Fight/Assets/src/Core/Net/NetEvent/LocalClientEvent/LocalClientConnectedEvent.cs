using Mirror;

namespace Core.Net.NetEvent.ClientEvent
{
    public struct LocalClientConnectedEvent
    {
        
    }

    public struct LocalClientDisconnectedEvent
    {
        
    }

    public struct LocalClientErrorEvent
    {
        public TransportError error;
        public string reason;
        public LocalClientErrorEvent(TransportError error, string reason)
        {
            this.error = error;
            this.reason = reason;
        }
    }
}