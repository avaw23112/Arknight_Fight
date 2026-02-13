using Arch.Resource;
using UnityEngine;

namespace Core.Graph.Animation
{
    public class AnimationAssetProvider : IAnimationAssetProvider
    {
        public AnimationClip LoadClip(ClipHandle handle)
        {
            return ArchRes.Load<AnimationClip>(handle.key);
        }

        public AvatarMask LoadMask(string key)
        {
            return ArchRes.Load<AvatarMask>(key);
        }

        public RuntimeAnimatorController LoadAnimatorController(string key)
        {
            return ArchRes.Load<RuntimeAnimatorController>(key);
        }

        public void ReleaseClip(ClipHandle handle)
        {
            ArchRes.Release("Animation",handle.key);
        }
    }
}