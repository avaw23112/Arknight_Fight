using Core.Net.NetEvent.NetEvent.CharacterStateEvent;
using Mirror;

namespace Core.Net.NetEvent.NetEvent
{
    /// <summary>
    /// 一个世界状态同步事件，由许多其他事件组成.
    /// 用于快速发送服务器的当前快照,同步重连的或半途加入的客户端
    /// </summary>
    public struct STC_NetWorldStateSyncMessage : NetworkMessage
    {
        public CharactersCurrentState charactersCurrentState;
        public SceneState sceneState;
    }
}