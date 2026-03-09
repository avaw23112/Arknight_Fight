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
    /// 小根堆命令频道：
    /// 1) 写入阶段入堆（按 entity.Id 升序）；
    /// 2) SwapFrame 阶段按升序弹出到读缓冲；
    /// 3) 读阶段顺序遍历，天然同实体聚集。
    /// </summary>
    public sealed class CommandChannel<TCommand> : ICommendChannel where TCommand : struct, IEntityTargetCommend
    {
        private TCommand[] writeHeap = new TCommand[64];
        private ulong[] writeSequence = new ulong[64];
        private int writeCount;
        private ulong nextSequence;

        private TCommand[] readBuffer = new TCommand[64];
        private int readCount;

        public int Count => readCount;

        public TCommand Get(int index)
        {
            return readBuffer[index];
        }

        public void Enqueue(in TCommand cmd)
        {
            EnsureWriteCapacity(writeCount + 1);

            int index = writeCount;
            writeHeap[index] = cmd;
            writeSequence[index] = nextSequence++;
            writeCount++;

            SiftUp(index);
        }

        public void SwapFrame()
        {
            int count = writeCount;
            EnsureReadCapacity(count);

            for (int i = 0; i < count; i++)
            {
                readBuffer[i] = ExtractMin();
            }

            readCount = count;
        }

        private void EnsureWriteCapacity(int target)
        {
            if (target <= writeHeap.Length)
            {
                return;
            }

            int newSize = writeHeap.Length;
            while (newSize < target)
            {
                newSize <<= 1;
            }

            Array.Resize(ref writeHeap, newSize);
            Array.Resize(ref writeSequence, newSize);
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

        private TCommand ExtractMin()
        {
            TCommand result = writeHeap[0];

            int lastIndex = writeCount - 1;
            writeCount = lastIndex;

            if (lastIndex > 0)
            {
                writeHeap[0] = writeHeap[lastIndex];
                writeSequence[0] = writeSequence[lastIndex];
                SiftDown(0);
            }

            return result;
        }

        private void SiftUp(int index)
        {
            while (index > 0)
            {
                int parent = (index - 1) >> 1;
                if (!Less(index, parent))
                {
                    break;
                }

                SwapNode(index, parent);
                index = parent;
            }
        }

        private void SiftDown(int index)
        {
            while (true)
            {
                int left = (index << 1) + 1;
                if (left >= writeCount)
                {
                    return;
                }

                int right = left + 1;
                int smallest = left;

                if (right < writeCount && Less(right, left))
                {
                    smallest = right;
                }

                if (!Less(smallest, index))
                {
                    return;
                }

                SwapNode(index, smallest);
                index = smallest;
            }
        }

        private bool Less(int left, int right)
        {
            int leftId = writeHeap[left].TargetEntity.Id;
            int rightId = writeHeap[right].TargetEntity.Id;

            if (leftId != rightId)
            {
                return leftId < rightId;
            }

            return writeSequence[left] < writeSequence[right];
        }

        private void SwapNode(int left, int right)
        {
            (writeHeap[left], writeHeap[right]) = (writeHeap[right], writeHeap[left]);
            (writeSequence[left], writeSequence[right]) = (writeSequence[right], writeSequence[left]);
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
