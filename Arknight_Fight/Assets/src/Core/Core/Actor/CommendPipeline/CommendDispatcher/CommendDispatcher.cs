using LayerBase.Core.Event;
using LayerBase.DI;
using Tools.CommendPipeline.CommendChannel;

namespace Tools.CommendPipeline.CommendDispatcher
{
    internal sealed class CommendRingBuffer<T> where T : struct
    {
        private T[] buffer;
        private int head;
        private int tail;
        private int count;

        public CommendRingBuffer(int initialCapacity = 64)
        {
            if (initialCapacity < 4)
            {
                initialCapacity = 4;
            }

            buffer = new T[initialCapacity];
        }

        public void Enqueue(in T item)
        {
            EnsureCapacity(count + 1);
            buffer[tail] = item;
            tail = (tail + 1) % buffer.Length;
            count++;
        }

        public bool TryDequeue(out T item)
        {
            if (count == 0)
            {
                item = default;
                return false;
            }

            item = buffer[head];
            head = (head + 1) % buffer.Length;
            count--;
            return true;
        }

        private void EnsureCapacity(int targetCount)
        {
            if (targetCount <= buffer.Length)
            {
                return;
            }

            int newSize = buffer.Length;
            while (newSize < targetCount)
            {
                newSize <<= 1;
            }

            T[] resized = new T[newSize];
            if (count > 0)
            {
                if (head < tail)
                {
                    System.Array.Copy(buffer, head, resized, 0, count);
                }
                else
                {
                    int rightCount = buffer.Length - head;
                    System.Array.Copy(buffer, head, resized, 0, rightCount);
                    System.Array.Copy(buffer, 0, resized, rightCount, tail);
                }
            }

            buffer = resized;
            head = 0;
            tail = count;
        }
    }

    public interface ICommendDispatcher
    {
        void Ensure(IService service);
        void Dispatch();
    }

    /// <summary>
    /// 外部命令分发器基类：
    /// 1) 自动订阅对应 payload 的层级事件；
    /// 2) 将外部命令缓存到本地队列；
    /// 3) 在固定阶段批量拆分并写入管线频道。
    /// </summary>
    public abstract class CommendDispatcher<TPayload> : ICommendDispatcher where TPayload : struct
    {
        // 事件总线在本项目主线程驱动，这里使用无锁环形缓冲替代 ConcurrentQueue。
        private readonly CommendRingBuffer<Commend.Commend<TPayload>> commends =
            new CommendRingBuffer<Commend.Commend<TPayload>>();

        private bool ensured;
        protected IService service;

        public void Ensure(IService service)
        {
            if (ensured)
            {
                return;
            }

            this.service = service;
            service.Subscribe<Commend.Commend<TPayload>>(OnReceiveCommend);
            ensured = true;
        }

        private EventHandledState OnReceiveCommend(in Commend.Commend<TPayload> @event)
        {
            commends.Enqueue(in @event);
            return EventHandledState.Handled;
        }

        public void Dispatch()
        {
            while (commends.TryDequeue(out Commend.Commend<TPayload> commend))
            {
                OnDispatch(in commend);
            }
        }

        public abstract void OnDispatch(in Commend.Commend<TPayload> commend);

        /// <summary>
        /// Dispatcher 内统一通过全局 ChannelHub 获取目标频道。
        /// </summary>
        protected CommandChannel<TCommand> GetChannel<TCommand>() where TCommand : struct, IEntityTargetCommend
        {
            return CommendChannelHub.Instance.GetOrCreate<TCommand>();
        }
    }
}
