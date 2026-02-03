namespace Core.Net.Event.LocalEvent
{
    /// <summary>
    /// 服务器/host发来的场景转化确认消息
    /// </summary>
    public struct LocalCRS_ChangedSceneEvent
    {
        
    }
    
    /// <summary>
    /// 服务器/host发来的场景转化事件
    /// </summary>
    public struct LocalCRS_ChangeSceneEvent
    {
        public string newSceneName;
    }
}