using Core.Core.Attack.Attack;
using LayerBase.DI;
using LayerBase.Layers;
using Layers;

namespace Core.Core.Attack
{
    [OwnerLayer(typeof(CoreLayer))]
    public class AttackService : IService
    {
        AttackManager attackManager;
        
        public void ConfigureServices(IServiceCollection services)
        {
            attackManager = new AttackManager(this);
            
            services.AddSingleton<AttackManager>(attackManager);
        }
    }
}