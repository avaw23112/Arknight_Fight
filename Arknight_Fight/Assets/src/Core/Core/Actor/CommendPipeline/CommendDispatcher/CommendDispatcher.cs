using System.Collections.Concurrent;
using LayerBase.Core.Event;
using LayerBase.DI;
using Tools.CommendPipeline.CommendChannel;

namespace Tools.CommendPipeline.CommendDispatcher
{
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
        private readonly ConcurrentQueue<Commend.Commend<TPayload>> commends =
            new ConcurrentQueue<Commend.Commend<TPayload>>();

        private bool ensured;

        public void Ensure(IService service)
        {
            if (ensured)
            {
                return;
            }

            service.Subscribe<Commend.Commend<TPayload>>(OnReceiveCommend);
            ensured = true;
        }

        private EventHandledState OnReceiveCommend(in Commend.Commend<TPayload> @event)
        {
            commends.Enqueue(@event);
            return EventHandledState.Handled;
        }

        public void Dispatch()
        {
            while (commends.TryDequeue(out var commend))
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
