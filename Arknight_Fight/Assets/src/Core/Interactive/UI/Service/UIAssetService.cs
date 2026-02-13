using Arch.Resource;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Core.Interactive.UI
{
    public interface IUIAssetService
    {
        UniTask<GameObject> LoadPrefabAsync(string key);
        void Release(string key, GameObject prefab);
    }

    /// <summary>
    /// MVP 默认实现：使用 Resources。后续可替换为 Addressables。
    /// </summary>
    public class UIAssetService : IUIAssetService
    {
        public async UniTask<GameObject> LoadPrefabAsync(string key)
        {
            return await ArchRes.LoadAsync<GameObject>(key);
        }

        public void Release(string key, GameObject prefab)
        {
            // Resources 模式下暂不需要释放；接口预留给 Addressables。
            ArchRes.Release(key);
            ArchRes.DestroyInstance(prefab);
        }
    }
}
