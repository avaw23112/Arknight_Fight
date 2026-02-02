namespace Core.Net.NetEvent.ClientEvent
{
    /// <summary>
    /// 内部用于切换场景的事件
    /// </summary>
    public struct LocalCommendChangeSceneEvent
    {
        public string newSceneName;
        public LocalCommendChangeSceneEvent(string newSceneName)
        {
            this.newSceneName = newSceneName;
        }
    }

    /// <summary>
    /// 由服务器调用的命令,当所有客户端准备完毕或确认异常后,服务器使用该事件向所有正常的客户端确认场景切换完成
    /// </summary>
    public struct LocalCommendChangedSceneEvent
    {
        
    }
}