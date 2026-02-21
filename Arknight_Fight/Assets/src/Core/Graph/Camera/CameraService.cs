using LayerBase.DI;
using LayerBase.DI.Options;
using LayerBase.Layers;
using Layers;

namespace Core.Graph.Camera
{
    [OwnerLayer(typeof(GraphLayer))]
    public class CameraService:IService,IUpdate
    {
        CameraGroupManager groupManager;
        TurnInPlaceManager turnManager;
        ViewManager viewManager;
        
        public void ConfigureServices(IServiceCollection services)
        {
            groupManager = new CameraGroupManager();
            viewManager = new ViewManager(this, groupManager);
            groupManager.Initialize(this);
            turnManager = new TurnInPlaceManager(this);
            
            services.AddSingleton(groupManager);
        }

        public void Update()
        {
            groupManager.Update();
            turnManager.Update();
        }
    }
}
