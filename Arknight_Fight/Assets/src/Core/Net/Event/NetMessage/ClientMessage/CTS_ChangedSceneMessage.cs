using Core.Net.Event.NetEvent.Commen;
using Mirror;

namespace Core.Net.Event.NetEvent.ClientMessage
{
    public struct CTS_ChangedSceneMessage : NetworkMessage
    {
       public string sceneName;
       
       public string message;
       public NetworkFlag flag;
    }
}