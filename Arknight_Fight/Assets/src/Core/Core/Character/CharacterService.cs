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
        NetPlayerEventReceiver netPlayerEventReceiver;
        CharacterStateManager characterStateManager;


        public void ConfigureServices(IServiceCollection services)
        {
            characterManager = new CharacterManager(this);
            characterStateManager = new CharacterStateManager(characterManager,this);
            localPlayerEventReceiver = new LocalPlayerEventReceiver(characterManager, this);
            netPlayerEventReceiver = new NetPlayerEventReceiver(characterManager, this);
            
            services.AddSingleton(characterManager);
            services.AddSingleton(characterStateManager);
        }
        
        public void Update()
        {
            characterManager.Update();
        }
   
    }
}