using Mirror;

namespace Core.Net.NetEvent.ClientEvent
{
    public struct LocalCRS_ConnectedEvent
    {
        
    }

    public struct LocalCRS_DisconnectedEvent
    {
        
    }

    public struct LocalCRS_ErrorEvent
    {
        public TransportError error;
        public string reason;
        public LocalCRS_ErrorEvent(TransportError error, string reason)
        {
            this.error = error;
            this.reason = reason;
        }
    }
}