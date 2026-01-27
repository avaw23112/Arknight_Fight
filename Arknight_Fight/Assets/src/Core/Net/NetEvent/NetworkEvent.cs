namespace Core.Net.NetEvent
{
    public enum NetworkStartType
    {
        Client,Host,Server
    }
    
    public struct NetworkStartEvent
    {
        public NetworkStartType type;
    }

    public struct NetworkConfigEvent
    {
        public ushort port;
    }

    public struct NetworkStopEvent
    {
        
    }
}