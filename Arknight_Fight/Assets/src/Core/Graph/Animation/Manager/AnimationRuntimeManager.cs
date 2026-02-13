using System.Collections.Generic;
using Arch.Tools;
using UnityEngine;

namespace Core.Graph.Animation
{
    /// <summary>
    /// AnimationRuntime 管理器。负责批量调度已注册的 Runtime，统一创建/销毁，避免由实体直接管理。
    /// </summary>
    public class AnimationRuntimeManager
    {
        private readonly IAnimationAssetProvider provider;
        private readonly Dictionary<int, AnimationRuntime> runtimes = new Dictionary<int, AnimationRuntime>(256);
        private readonly Stack<AnimationRuntime> pool = new Stack<AnimationRuntime>(64);
        private readonly int poolCapacity = 128;

        public AnimationRuntimeManager(IAnimationAssetProvider provider)
        {
            this.provider = provider;
        }

        /// <summary>
        /// 注册一个新的 AnimationRuntime。若已存在同 ID，则先销毁旧实例后替换。
        /// </summary>
        public AnimationRuntime Register(int entityId, Animator animator, AnimationRuntimeConfig config)
        {
            if (animator == null)
            {
                ArchLog.LogWarning($"注册 AnimationRuntime 失败，Animator 为空，entityId={entityId}");
                return null;
            }

            if (runtimes.TryGetValue(entityId, out var old))
            {
                // 先回收到池子
                RecycleRuntime(old);
            }

            var runtime = GetRuntimeFromPool();
            runtime.ResetForReuse(animator, config, provider);
            runtime.Initialize();
            runtimes[entityId] = runtime;
            return runtime;
        }

        /// <summary>
        /// 移除并销毁指定实体的 Runtime。
        /// </summary>
        public void Unregister(int entityId)
        {
            if (runtimes.TryGetValue(entityId, out var runtime))
            {
                runtimes.Remove(entityId);
                RecycleRuntime(runtime);
            }
        }

        /// <summary>
        /// 查询是否已注册。
        /// </summary>
        public bool Has(int entityId) => runtimes.ContainsKey(entityId);

        /// <summary>
        /// 取出指定实体的 Runtime。
        /// </summary>
        public AnimationRuntime Get(int entityId)
        {
            runtimes.TryGetValue(entityId, out var runtime);
            return runtime;
        }

        /// <summary>
        /// 批量更新所有 Runtime。传入 deltaTime 以支持手动驱动或测试。
        /// </summary>
        public void UpdateAll(float deltaTime)
        {
            foreach (var kv in runtimes)
            {
                kv.Value.Update(deltaTime);
            }
        }

        /// <summary>
        /// 销毁所有 Runtime。
        /// </summary>
        public void DisposeAll()
        {
            foreach (var kv in runtimes)
            {
                RecycleRuntime(kv.Value);
            }
            runtimes.Clear();
            // 清空池子时确保已释放资源
            while (pool.Count > 0)
            {
                var rt = pool.Pop();
                rt.Dispose();
            }
        }

        private AnimationRuntime GetRuntimeFromPool()
        {
            if (pool.Count > 0)
            {
                return pool.Pop();
            }
            return new AnimationRuntime(null, null, provider);
        }

        private void RecycleRuntime(AnimationRuntime runtime)
        {
            runtime.Dispose();
            if (pool.Count < poolCapacity)
            {
                pool.Push(runtime);
            }
        }
    }
}
