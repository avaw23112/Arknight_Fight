namespace Core.Net.NetEvent
{
    public enum NetworkStartType
    {
        Client,Host,Server
    }
    
    public struct NetworkServerStartEvent
    {
        public NetworkStartType type;
    }

    public struct NetworkClientRequireConnectEvent
    {
        public string address;
    }

    public struct NetworkConfigEvent
    {
        public ushort port;
    }

    public struct NetworkStopEvent
    {
        
    }
}