using Mirror;

namespace Core.Net.NetEvent.ClientEvent
{
    public struct LocalManagerSceneChangedEvent
    {
        
    }

    public struct LocalManagerSceneChangingEvent
    {
        public float progress;          
        public bool isLoading;
    }
    public struct LocalManagerSceneChangeEvent
    {
        public string newSceneName;
        public LocalManagerSceneChangeEvent(string newSceneName)
        {
            this.newSceneName = newSceneName;
        }
    }
}