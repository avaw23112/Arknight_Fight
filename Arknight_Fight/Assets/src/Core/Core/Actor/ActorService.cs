using Core.Core.Entity;
using LayerBase.DI;
using LayerBase.DI.Options;
using LayerBase.Layers;
using Layers;
using Tools.CommendPipeline.CommendDispatcher;

namespace Core.Core.Actor
{
    /// <summary>
    /// Actor 业务统一入口：
    /// - 本地业务事件只负责转成业务命令；
    /// - 网络回放事件只负责转成网络回放命令；
    /// - 具体“本地分发/网络广播”交给 CommendDispatcher。
    /// </summary>
    [OwnerLayer(typeof(CoreLayer))]
    public class ActorService : IService, IUpdate
    {
        private EntityManager entityManager;
        private CommendDispatcherManager commendDispatcherManager;

        public void ConfigureServices(IServiceCollection services)
        {
            commendDispatcherManager = new CommendDispatcherManager(this);
        }

        public void Update()
        {
            commendDispatcherManager.Update();
        }

        private void EnsureDependencies()
        {
            entityManager ??= this.GetService<EntityManager>();
        }

    }
}
