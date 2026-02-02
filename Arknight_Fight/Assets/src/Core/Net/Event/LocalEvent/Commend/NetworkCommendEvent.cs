namespace Core.Net.NetEvent
{
    public enum NetworkStartType
    {
        Client,Host,Server
    }
    
    public struct NetworkCommendServerStartEvent
    {
        public NetworkStartType type;
    }

    public struct NetworkCommendClientRequireConnectEvent
    {
        public string address;
    }

    public struct NetworkCommendConfigEvent
    {
        public ushort port;
    }

    public struct NetworkCommendStopEvent
    {
        
    }
}