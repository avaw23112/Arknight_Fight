using Core.Core.Manager;
using LayerBase.Core.Event;
using LayerBase.DI;

namespace Core.Core.EventReceiver
{
    public class NetPlayerEventReceiver
    {
        CharacterManager characterManager;
        IService layerContainer;

        public NetPlayerEventReceiver(CharacterManager characterManager,IService layerContainer)
        {
            this.layerContainer = layerContainer;
            this.characterManager = characterManager;
            
            
        }
        
    }
}