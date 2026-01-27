namespace Core.Net.NetEvent.ServerEvent
{
    public struct ServerChangeSceneEvent
    {
        public string newSceneName;
        public ServerChangeSceneEvent(string newSceneName)
        {
            this.newSceneName = newSceneName;
        }
    }
}