using Arch.Core;
using Arch.Core.Extensions;
using Core.Core.BuffV2.Component;

namespace Core.Core.BuffV2.Runtime
{
    public static class BuffEntityBootstrap
    {
        public static void EnsurePlaceholderComponents(Arch.Core.Entity entity)
        {
            if (!entity.Has<BuffContainerRefComponent>())
            {
                entity.Add(new BuffContainerRefComponent());
            }

            if (!entity.Has<BuffCacheRefComponent>())
            {
                entity.Add(new BuffCacheRefComponent());
            }

            if (!entity.Has<BuffTagSetRefComponent>())
            {
                entity.Add(new BuffTagSetRefComponent());
            }

            if (!entity.Has<BuffRuntimeStateComponent>())
            {
                entity.Add(new BuffRuntimeStateComponent
                {
                    Initialized = false
                });
            }

            if (!entity.Has<BuffDirtyComponent>())
            {
                entity.Add(new BuffDirtyComponent
                {
                    Flags = BuffDirtyFlags.Attribute | BuffDirtyFlags.Tag | BuffDirtyFlags.Lifecycle,
                    Version = 1
                });
            }
        }
    }
}
