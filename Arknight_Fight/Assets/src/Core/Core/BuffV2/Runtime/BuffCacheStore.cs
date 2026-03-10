using System.Collections.Generic;

namespace Core.Core.BuffV2.Runtime
{
    public interface IBuffCacheStore
    {
        int CreateCache();
        bool TryGet(int cacheId, CombatStatId statId, out float value);
        void Set(int cacheId, CombatStatId statId, float value);
        void MarkDirty(int cacheId, CombatStatId statId);
        void MarkAllDirty(int cacheId);
    }

    public sealed class BuffCacheStore : IBuffCacheStore
    {
        private sealed class CacheRuntime
        {
            public readonly Dictionary<CombatStatId, float> Values = new Dictionary<CombatStatId, float>();
            public readonly HashSet<CombatStatId> DirtyStats = new HashSet<CombatStatId>();
            public bool DirtyAll = true;
        }

        private readonly List<CacheRuntime> caches = new List<CacheRuntime>(64);

        public int CreateCache()
        {
            caches.Add(new CacheRuntime());
            return caches.Count;
        }

        public bool TryGet(int cacheId, CombatStatId statId, out float value)
        {
            if (TryGetCache(cacheId, out CacheRuntime cache) &&
                !cache.DirtyAll &&
                !cache.DirtyStats.Contains(statId) &&
                cache.Values.TryGetValue(statId, out value))
            {
                return true;
            }

            value = default;
            return false;
        }

        public void Set(int cacheId, CombatStatId statId, float value)
        {
            if (!TryGetCache(cacheId, out CacheRuntime cache))
            {
                return;
            }

            cache.Values[statId] = value;
            cache.DirtyAll = false;
            cache.DirtyStats.Remove(statId);
        }

        public void MarkDirty(int cacheId, CombatStatId statId)
        {
            if (!TryGetCache(cacheId, out CacheRuntime cache))
            {
                return;
            }

            cache.DirtyStats.Add(statId);
        }

        public void MarkAllDirty(int cacheId)
        {
            if (!TryGetCache(cacheId, out CacheRuntime cache))
            {
                return;
            }

            cache.DirtyAll = true;
            cache.DirtyStats.Clear();
            cache.Values.Clear();
        }

        private bool TryGetCache(int cacheId, out CacheRuntime cache)
        {
            int index = cacheId - 1;
            if (index >= 0 && index < caches.Count)
            {
                cache = caches[index];
                return true;
            }

            cache = null;
            return false;
        }
    }
}
