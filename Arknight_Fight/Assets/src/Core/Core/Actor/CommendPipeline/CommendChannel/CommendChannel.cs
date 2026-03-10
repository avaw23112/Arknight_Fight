using System;
using System.Collections.Generic;
using Arch.Core;

namespace Tools.CommendPipeline.CommendChannel
{
    /// <summary>
    /// 约束可进入命令频道的命令必须提供目标实体。
    /// </summary>
    public interface IEntityTargetCommend
    {
        Entity TargetEntity { get; }
    }

    public interface ICommendChannel
    {
        void SwapFrame();
    }

    /// <summary>
    /// 命令频道：
    /// 1) 写入阶段顺序追加（O(1)）；
    /// 2) SwapFrame 阶段按 entity.Id 做稳定基数排序（O(n)）；
    /// 3) 读阶段顺序遍历，天然同实体聚集。
    /// </summary>
    public sealed class CommandChannel<TCommand> : ICommendChannel where TCommand : struct, IEntityTargetCommend
    {
        private TCommand[] writeBuffer = new TCommand[64];
        private int writeCount;

        private TCommand[] readBuffer = new TCommand[64];
        private TCommand[] sortBuffer = new TCommand[64];
        private int readCount;

        public int Count => readCount;

        public TCommand Get(int index)
        {
            return readBuffer[index];
        }

        /// <summary>
        /// 获取当前帧读缓冲区只读视图。
        /// 仅允许在执行阶段只读使用，且调用方需保证不会并发触发 SwapFrame。
        /// </summary>
        public ReadOnlySpan<TCommand> GetReadBufferUnsafe()
        {
            return readBuffer.AsSpan(0, readCount);
        }

        public void Enqueue(in TCommand cmd)
        {
            EnsureWriteCapacity(writeCount + 1);
            writeBuffer[writeCount] = cmd;
            writeCount++;
        }

        public void SwapFrame()
        {
            int count = writeCount;
            EnsureReadCapacity(count);
            EnsureSortCapacity(count);

            if (count > 0)
            {
                Array.Copy(writeBuffer, 0, readBuffer, 0, count);
                StableSortByEntityId(readBuffer, sortBuffer, count);
            }

            readCount = count;
            writeCount = 0;
        }

        private void EnsureWriteCapacity(int target)
        {
            if (target <= writeBuffer.Length)
            {
                return;
            }

            int newSize = writeBuffer.Length;
            while (newSize < target)
            {
                newSize <<= 1;
            }

            Array.Resize(ref writeBuffer, newSize);
        }

        private void EnsureReadCapacity(int target)
        {
            if (target <= readBuffer.Length)
            {
                return;
            }

            int newSize = readBuffer.Length;
            while (newSize < target)
            {
                newSize <<= 1;
            }

            Array.Resize(ref readBuffer, newSize);
        }

        private void EnsureSortCapacity(int target)
        {
            if (target <= sortBuffer.Length)
            {
                return;
            }

            int newSize = sortBuffer.Length;
            while (newSize < target)
            {
                newSize <<= 1;
            }

            Array.Resize(ref sortBuffer, newSize);
        }

        private static void StableSortByEntityId(TCommand[] source, TCommand[] temp, int count)
        {
            if (count <= 1)
            {
                return;
            }

            const uint signMask = 0x80000000u;
            TCommand[] src = source;
            TCommand[] dst = temp;
            Span<int> counts = stackalloc int[256];

            for (int shift = 0; shift < 32; shift += 8)
            {
                counts.Clear();

                for (int i = 0; i < count; i++)
                {
                    uint key = ((uint)src[i].TargetEntity.Id) ^ signMask;
                    int bucket = (int)((key >> shift) & 0xFF);
                    counts[bucket]++;
                }

                int running = 0;
                for (int i = 0; i < counts.Length; i++)
                {
                    int bucketCount = counts[i];
                    counts[i] = running;
                    running += bucketCount;
                }

                for (int i = 0; i < count; i++)
                {
                    TCommand cmd = src[i];
                    uint key = ((uint)cmd.TargetEntity.Id) ^ signMask;
                    int bucket = (int)((key >> shift) & 0xFF);
                    int index = counts[bucket]++;
                    dst[index] = cmd;
                }

                (src, dst) = (dst, src);
            }
        }
    }

    /// <summary>
    /// 全局命令频道中心，按命令类型提供唯一频道实例。
    /// </summary>
    public sealed class CommendChannelHub
    {
        private static readonly CommendChannelHub instance = new CommendChannelHub();
        public static CommendChannelHub Instance => instance;

        private readonly Dictionary<Type, ICommendChannel> channels = new Dictionary<Type, ICommendChannel>(128);

        private CommendChannelHub()
        {
        }

        public CommandChannel<TCommand> GetOrCreate<TCommand>() where TCommand : struct, IEntityTargetCommend
        {
            Type key = typeof(TCommand);
            if (channels.TryGetValue(key, out ICommendChannel channel))
            {
                return (CommandChannel<TCommand>)channel;
            }

            var created = new CommandChannel<TCommand>();
            channels.Add(key, created);
            return created;
        }

        public bool TryGet<TCommand>(out CommandChannel<TCommand> channel) where TCommand : struct, IEntityTargetCommend
        {
            Type key = typeof(TCommand);
            if (channels.TryGetValue(key, out ICommendChannel found))
            {
                channel = (CommandChannel<TCommand>)found;
                return true;
            }

            channel = null;
            return false;
        }

        public void SwapAll()
        {
            foreach (var pair in channels)
            {
                pair.Value.SwapFrame();
            }
        }
    }
}
