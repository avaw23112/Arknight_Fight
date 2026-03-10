using System;
using Unity.Collections;

namespace Tools.CommendPipeline.Runtime
{
    /// <summary>
    /// Query 路径的命令命中索引缓存。
    /// Key: Entity.Id
    /// Value: 命令在读缓冲中的索引
    /// </summary>
    public sealed class QueryCommandIndexCache : IDisposable
    {
        private NativeParallelMultiHashMap<int, int> entityToCommandIndices;

        public QueryCommandIndexCache(int initialCapacity = 256)
        {
            if (initialCapacity < 1)
            {
                initialCapacity = 1;
            }

            entityToCommandIndices = new NativeParallelMultiHashMap<int, int>(initialCapacity, Allocator.Persistent);
        }

        public NativeParallelMultiHashMap<int, int> Map => entityToCommandIndices;

        public void EnsureCapacity(int commandCount)
        {
            if (!entityToCommandIndices.IsCreated || commandCount <= 0)
            {
                return;
            }

            if (entityToCommandIndices.Capacity < commandCount)
            {
                entityToCommandIndices.Capacity = commandCount;
            }
        }

        public void Clear()
        {
            if (entityToCommandIndices.IsCreated)
            {
                entityToCommandIndices.Clear();
            }
        }

        public void Dispose()
        {
            if (entityToCommandIndices.IsCreated)
            {
                entityToCommandIndices.Dispose();
            }
        }
    }
}
