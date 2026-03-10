using System;
using Arch;

namespace Core.Core.BuffV2.Component
{
    public struct BuffContainerRefComponent : IComponent
    {
        public int ContainerId;
    }

    public struct BuffCacheRefComponent : IComponent
    {
        public int CacheId;
    }

    public struct BuffTagSetRefComponent : IComponent
    {
        public int TagSetId;
    }

    public struct BuffRuntimeStateComponent : IComponent
    {
        public bool Initialized;
    }

    [Flags]
    public enum BuffDirtyFlags : ushort
    {
        None = 0,
        Attribute = 1 << 0,
        Tag = 1 << 1,
        Lifecycle = 1 << 2
    }

    public struct BuffDirtyComponent : IComponent
    {
        public BuffDirtyFlags Flags;
        public uint Version;
    }
}
