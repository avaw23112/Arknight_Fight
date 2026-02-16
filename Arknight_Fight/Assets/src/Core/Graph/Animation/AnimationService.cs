using System;
using Arch.Tools;
using LayerBase.DI;
using LayerBase.DI.Options;
using LayerBase.Layers;
using Layers;
using UnityEngine;

namespace Core.Graph.Animation
{
    /// <summary>
    /// 动画服务，注册到 CoreLayer，集中管理 AnimationRuntimeManager。
    /// </summary>
    [OwnerLayer(typeof(GraphLayer))]
    public class AnimationService : IService, IUpdate, IDisposable
    {
        private AnimationRuntimeManager runtimeManager;
        private IAnimationAssetProvider assetProvider;

        public void ConfigureServices(IServiceCollection services)
        {
            assetProvider = new AnimationAssetProvider();
            if (assetProvider == null)
            {
                ArchLog.LogWarning("AnimationService 未设置 IAnimationAssetProvider，将无法加载动画资源。");
            }

            runtimeManager = new AnimationRuntimeManager(assetProvider);
            services.AddSingleton(runtimeManager);
        }

        /// <summary>
        /// 每帧更新：批量驱动所有注册的 AnimationRuntime。
        /// </summary>
        public void Update()
        {
            // 使用 Unity 的 deltaTime 统一驱动；Runtime 内部会处理 manualEvaluate 选项。
            runtimeManager?.UpdateAll(Time.deltaTime);
        }

        public void Dispose()
        {
            runtimeManager?.DisposeAll();
            runtimeManager = null;
        }
    }
}
