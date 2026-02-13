using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Core.Entity
{
    /// <summary>
    /// 视图资源防腐层，参考 UIAssetService：可替换 Resources/Addressables。
    /// </summary>
    public interface ILogicViewAssetService
    {
        UniTask<GameObject> LoadPrefabAsync(string key);
        void Release(string key, GameObject prefab);
    }
}
