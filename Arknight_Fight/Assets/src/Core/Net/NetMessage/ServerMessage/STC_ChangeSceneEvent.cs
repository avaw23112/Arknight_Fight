using Mirror;

namespace Core.Net.NetEvent.ServerMessage
{
    /// <summary>
    /// 当服务器场景切换完毕，对外广播的事件
    /// </summary>
    public struct STC_ChangedSceneMessage: NetworkMessage
    {
        /// <summary>
        /// 用于核对场景
        /// </summary>
        public string newSceneName;
        public STC_ChangedSceneMessage(string newSceneName)
        {
            this.newSceneName = newSceneName;
        }
    }

    /// <summary>
    /// 服务器关播给客户端的场景切换事件
    /// </summary>
    public struct STC_ChangeSceneMessage : NetworkMessage
    {
        public string newSceneName;
        public STC_ChangeSceneMessage(string newSceneName)
        {
            this.newSceneName = newSceneName;
        }
    }
}