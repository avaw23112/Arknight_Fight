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
        
        public void ConfigureServices(IServiceCollection services)
        {
            groupManager = new CameraGroupManager();
            
            services.AddSingleton(groupManager);
        }

        public void Update()
        {
            groupManager.Update();
        }
    }
}