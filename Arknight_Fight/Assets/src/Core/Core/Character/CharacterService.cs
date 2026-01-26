using Core.Core.EventReceiver;
using Core.Core.Manager;
using LayerBase.DI;
using LayerBase.DI.Options;
using LayerBase.Layers;
using Layers;

namespace Core.Core
{
    [OwnerLayer(typeof(CoreLayer))]
    public class CharacterService : IService,IUpdate
    {
        CharacterManager characterManager;
        LocalPlayerEventReceiver localPlayerEventReceiver; 
        
        public void ConfigureServices(IServiceCollection services)
        {
            characterManager = new CharacterManager(this);
            localPlayerEventReceiver = new LocalPlayerEventReceiver(characterManager, this);
            
            services.AddSingleton(characterManager);
        }
        
        public void Update()
        {
            characterManager.Update();
        }
   
    }
}