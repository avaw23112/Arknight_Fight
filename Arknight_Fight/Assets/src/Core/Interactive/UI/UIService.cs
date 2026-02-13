using System;
using LayerBase.DI;
using LayerBase.DI.Options;
using LayerBase.Layers;
using Layers;

namespace Core.Interactive.UI
{
    /// <summary>
    /// 作为 InteractiveLayer 的入口，负责初始化 UI 相关服务并绑定静态 UI 门面。
    /// </summary>
    [OwnerLayer(typeof(InteractiveLayer))]
    public class UIService : IService, IUpdate, IDisposable
    {
        private UIViewRegistry registry;
        private UIManager manager;
        private IUIPoolService poolService;
        private IUIAssetService assetService;
        private IUITransitionService transitionService;

        public void ConfigureServices(IServiceCollection services)
        {
            registry = new UIViewRegistry();
            poolService = new UIPoolService();
            assetService = new UIAssetService();
            transitionService = new UITransitionService();
            manager = new UIManager(registry, assetService, poolService, transitionService);

            services.AddSingleton(manager);
        }

        public void Update()
        {
            // 预留给需要逐帧处理的 UI 功能（如过渡调度、计时调试），当前无需逻辑。
        }

        public void Dispose()
        {
            // 默认池化策略会在 Unity 生命周期结束时由 GC 清理，这里无需显式释放。
        }
    }
}
