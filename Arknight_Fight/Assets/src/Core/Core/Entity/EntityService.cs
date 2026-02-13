using Arch;
using Arch.Tools;
using LayerBase.DI;
using LayerBase.Layers;
using Layers;
using Core.Entity;
using IUpdate = LayerBase.DI.Options.IUpdate;

namespace Core.Core.Entity
{
    /// <summary>
    /// 敌人 / Boss 实体工作流入口：注册原型收集器、视图池、Manager，并暴露查询/创建能力。
    /// </summary>
    [OwnerLayer(typeof(CoreLayer))]
    public class EntityService : IService,IUpdate
    {
        public EntityManager Manager { get; private set; }
        public ILogicViewPool ViewPool { get; private set; }
        public ILogicViewAssetService ViewAssetService { get; private set; }

        public void ConfigureServices(IServiceCollection services)
        {
            // 视图加载与池化
            ViewAssetService = new LogicViewAssetService();
            ViewPool = new GameObjectPool(ViewAssetService);

            // Manager 初始化
            Manager = new EntityManager(NamedWorld.DefaultWord, ViewPool);
            services.AddSingleton(Manager);
            services.AddSingleton(ViewPool);
            services.AddSingleton(ViewAssetService);

            // 原型收集器由 AttributeSystem 在启动时注册，这里仅确保类型被引用
            ArchLog.LogInfo("EntityService initialized: Enemy/Boss managers ready.");
        }


        public void Update()
        {
            //当客户端判定一个敌人已经死亡，会暂停其所有系统等待服务器确认死亡
            //若服务器判定死亡,才会调用销毁Buff进行销毁.
            
            //TODO:后续大概是每30帧调用一次实体销毁,会根据性能有所波动
            Manager.FlushDestroyBuffer();
        }
    }
}
