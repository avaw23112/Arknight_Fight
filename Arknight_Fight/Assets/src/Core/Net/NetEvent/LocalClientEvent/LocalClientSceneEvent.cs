using Mirror;

namespace Core.Net.NetEvent.ClientEvent
{
    public struct LocalClientSceneChangedEvent
    {
        
    }
    public struct LocalClientSceneChangeEvent
    {
        public string newSceneName;
        public SceneOperation sceneOperation;
        public bool customHandling;
        public LocalClientSceneChangeEvent(string newSceneName, SceneOperation sceneOperation, bool customHandling)
        {
            this.newSceneName = newSceneName;
            this.sceneOperation = sceneOperation;
            this.customHandling = customHandling;
        }
    }
}