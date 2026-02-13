using UnityEngine;

namespace Core.Graph.Animation
{
    /// <summary>
    /// 动画资源防腐层接口。由外部实现，内核只依赖句柄，不直接操作资源系统。
    /// </summary>
    public interface IAnimationAssetProvider
    {
        /// <summary>根据句柄获取 AnimationClip，未找到返回 null。</summary>
        AnimationClip LoadClip(ClipHandle handle);

        /// <summary>根据键获取 AvatarMask，可返回 null 表示不使用。</summary>
        AvatarMask LoadMask(string key);

        /// <summary>根据键获取 AnimatorController，可选。</summary>
        RuntimeAnimatorController LoadAnimatorController(string key);

        /// <summary>释放指定 Clip 引用（若使用引用计数，可在此减少计数）。</summary>
        void ReleaseClip(ClipHandle handle);
    }
}
