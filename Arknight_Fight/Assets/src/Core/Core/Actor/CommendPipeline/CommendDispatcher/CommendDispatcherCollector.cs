using System;
using System.Collections.Generic;
using Core.Core.Collector;

namespace Tools.CommendPipeline.CommendDispatcher
{
    /// <summary>
    /// CommendDispatcher 类型收集器：
    /// - Register 阶段由 AttributeSystem 捕获类型并登记；
    /// - 运行阶段按 Token 获取实例。
    /// </summary>
    public static class CommendDispatcherCollector
    {
        private static readonly TypeCollector<CommendDispatcherToken, ICommendDispatcher> collector =
            new TypeCollector<CommendDispatcherToken, ICommendDispatcher>(id => new CommendDispatcherToken(id));

        // 防止 TypeCollector Build 后重复 Register 触发异常
        private static readonly HashSet<string> registeredKeys = new HashSet<string>(StringComparer.Ordinal);
        private static bool built;

        public static void Register(Type dispatcherType)
        {
            if (dispatcherType == null)
            {
                return;
            }

            string key = GetTypeKey(dispatcherType);
            if (!registeredKeys.Add(key))
            {
                return;
            }

            if (built)
            {
                throw new InvalidOperationException(
                    $"CommendDispatcherCollector has been built. Cannot register new type: {dispatcherType.FullName}");
            }

            collector.Register(dispatcherType);
        }

        public static CommendDispatcherToken GetToken<T>() where T : ICommendDispatcher
        {
            built = true;
            return collector.GetToken<T>();
        }

        public static CommendDispatcherToken GetToken(Type type)
        {
            built = true;
            return collector.GetToken(type);
        }

        public static bool TryGetInstance(CommendDispatcherToken token, out ICommendDispatcher dispatcher)
        {
            built = true;
            return collector.TryGetInstance(token, out dispatcher);
        }

        public static bool TryReturnInstance(ICommendDispatcher dispatcher)
        {
            built = true;
            return collector.TryReturnInstance(dispatcher);
        }

        private static string GetTypeKey(Type type)
        {
            if (!string.IsNullOrEmpty(type.FullName))
            {
                return type.FullName;
            }

            if (!string.IsNullOrEmpty(type.AssemblyQualifiedName))
            {
                return type.AssemblyQualifiedName;
            }

            return type.Name;
        }
    }
}
