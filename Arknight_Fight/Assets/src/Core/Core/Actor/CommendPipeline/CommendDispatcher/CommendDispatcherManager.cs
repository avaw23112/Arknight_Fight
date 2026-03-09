using System;
using System.Collections.Generic;
using Arch.Tools;
using Attributes;
using LayerBase.DI;
using LayerBase.DI.Options;
using Tools.Attributes;

namespace Tools.CommendPipeline.CommendDispatcher
{
    /// <summary>
    /// 分发器管理器：
    /// 1) 使用 AttributeSystem 捕获分发器类型；
    /// 2) 通过 TypeCollector 获取具体实例；
    /// 3) 自动完成 Ensure(事件订阅)；
    /// 4) 每帧统一 Dispatch。
    /// </summary>
    public class CommendDispatcherManager : IUpdate
    {
        private static readonly List<ICommendDispatcher> dispatchers = new List<ICommendDispatcher>(32);
        private static bool initialized;

        public CommendDispatcherManager(IService service)
        {
            if (initialized)
            {
                return;
            }

            Initialize(service);
            initialized = true;
        }

        private static void Initialize(IService service)
        {
            var attributes = new List<(CommendDispatcherAttribute, Type)>();
            Collector.CollectAttributes<CommendDispatcherAttribute>(attributes);

            foreach (var pair in attributes)
            {
                CommendDispatcherCollector.Register(pair.Item2);
            }

            foreach (var pair in attributes)
            {
                CommendDispatcherToken token = CommendDispatcherCollector.GetToken(pair.Item2);
                if (!token.IsValid)
                {
                    ArchLog.LogWarning($"CommendDispatcher token is invalid for type: {pair.Item2.FullName}");
                    continue;
                }

                if (!CommendDispatcherCollector.TryGetInstance(token, out ICommendDispatcher dispatcher))
                {
                    ArchLog.LogWarning($"CommendDispatcher instance create failed: {pair.Item2.FullName}");
                    continue;
                }

                dispatcher.Ensure(service);
                dispatchers.Add(dispatcher);
            }
        }

        public void Update()
        {
            for (int i = 0; i < dispatchers.Count; i++)
            {
                dispatchers[i].Dispatch();
            }
        }
    }
}
