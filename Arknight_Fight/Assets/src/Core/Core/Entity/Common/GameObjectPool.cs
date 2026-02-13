using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Core.Entity
{
    /// <summary>
    /// 简单的 GameObject 池，实现 ILogicViewPool。
    /// - 资源加载委托给 ILogicViewAssetService（防腐层，可替换 Addressables）。
    /// - 按 viewKey（字符串）区分不同 prefab。
    /// </summary>
    public sealed class GameObjectPool : ILogicViewPool
    {
        private readonly ILogicViewAssetService assetService;
        private readonly Dictionary<string, Stack<GameObject>> pool = new Dictionary<string, Stack<GameObject>>();
        private readonly Dictionary<string, GameObject> prefabs = new Dictionary<string, GameObject>();
        private readonly Dictionary<GameObject, string> instanceKey = new Dictionary<GameObject, string>();

        public GameObjectPool(ILogicViewAssetService assetService)
        {
            this.assetService = assetService;
        }

        public GameObject Rent(object viewKey, LogicSpawnParams spawnParams)
        {
            if (!(viewKey is string key) || string.IsNullOrEmpty(key))
            {
                return null;
            }

            if (!prefabs.TryGetValue(key, out var prefab))
            {
                // 阻塞加载；如需异步可提前调用 PreloadAsync
                prefab = assetService.LoadPrefabAsync(key).GetAwaiter().GetResult();
                if (prefab == null) return null;
                prefabs[key] = prefab;
            }

            if (!pool.TryGetValue(key, out var stack))
            {
                stack = new Stack<GameObject>();
                pool[key] = stack;
            }

            GameObject go;
            if (stack.Count > 0)
            {
                go = stack.Pop();
            }
            else
            {
                go = Object.Instantiate(prefab);
                instanceKey[go] = key;
            }
            go.SetActive(true);
            go.transform.SetPositionAndRotation(spawnParams.Position, spawnParams.Rotation);
            return go;
        }

        public void Return(GameObject view)
        {
            if (view == null) return;

            if (!instanceKey.TryGetValue(view, out var key) || string.IsNullOrEmpty(key))
            {
                Object.Destroy(view);
                return;
            }

            view.SetActive(false);
            if (!pool.TryGetValue(key, out var stack))
            {
                stack = new Stack<GameObject>();
                pool[key] = stack;
            }
            stack.Push(view);
        }

        /// <summary>可选：预加载指定 key 的 prefab。</summary>
        public async UniTask PreloadAsync(string key)
        {
            if (string.IsNullOrEmpty(key) || prefabs.ContainsKey(key)) return;
            var prefab = await assetService.LoadPrefabAsync(key);
            if (prefab != null) prefabs[key] = prefab;
        }

        public void Clear()
        {
            foreach (var stack in pool.Values)
            {
                while (stack.Count > 0)
                {
                    var go = stack.Pop();
                    Object.Destroy(go);
                }
            }
            pool.Clear();
            instanceKey.Clear();
            // 预留：不直接释放 prefab，由上层控制资源生命周期
        }
    }
}
