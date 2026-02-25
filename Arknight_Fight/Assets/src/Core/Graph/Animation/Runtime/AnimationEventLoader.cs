using System;
using System.Collections;
using Arch.Resource;
using Cysharp.Threading.Tasks;

namespace Core.Graph.Animation
{
    /// <summary>
    /// 事件表加载器：使用 ArchRes（Addressables 封装）。
    /// </summary>
    public static class AnimationEventLoader
    {
        public static AnimationEventTable Load(string key)
        {
            return ArchRes.Load<AnimationEventTable>(key);
        }

        public static async UniTask<AnimationEventTable> LoadAsync(string key, Action onLoaded)
        {
           return await ArchRes.LoadAsync<AnimationEventTable>(key);
        }
    }
}
