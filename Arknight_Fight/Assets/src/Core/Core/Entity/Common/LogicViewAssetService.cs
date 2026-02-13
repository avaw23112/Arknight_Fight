using Arch.Resource;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Core.Entity
{
    /// <summary>
    /// 默认实现：基于 ArchRes（可映射到 Resources/Addressables），与 UIAssetService 相同风格。
    /// </summary>
    public class LogicViewAssetService : ILogicViewAssetService
    {
        public async UniTask<GameObject> LoadPrefabAsync(string key)
        {
            return await ArchRes.LoadAsync<GameObject>(key);
        }

        public void Release(string key, GameObject prefab)
        {
            ArchRes.Release(key);
            ArchRes.DestroyInstance(prefab);
        }
    }
}
