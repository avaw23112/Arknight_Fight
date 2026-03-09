using Arch;
using Arch.Core;
using Arch.Core.Extensions;
using Tools.CommendPipeline.CommendChannel;

namespace Tools.CommendPipeline.CommendPipeline
{
    /// <summary>
    /// 命令管线公共基类：
    /// 1) 默认构造自动获取对应 payload 频道；
    /// 2) 每帧只处理频道里写入的命令；
    /// 3) 仅对命令指定的目标实体执行，不扫全量实体。
    /// </summary>
    public abstract class CommendPipeline<PipelinePayload> : IUpdate
        where PipelinePayload : struct
    {
        private readonly CommandChannel<PipelineCommend<PipelinePayload>> payloadChannel;

        protected CommendPipeline()
        {
            payloadChannel = CommendChannelHub.Instance.GetOrCreate<PipelineCommend<PipelinePayload>>();
        }

        internal void Receive(in PipelineCommend<PipelinePayload> payload)
        {
            payloadChannel.Enqueue(in payload);
        }

        public void Update()
        {
            payloadChannel.SwapFrame();

            for (int i = 0; i < payloadChannel.Count; i++)
            {
                var commend = payloadChannel.Get(i);
                Entity entity = commend.entity;
                if (!entity.isVaild())
                {
                    continue;
                }

                Run(commend.payload, entity);
            }
        }

        protected abstract void Run(PipelinePayload value, Entity entity);
    }

    public abstract class CommendPipeline<PipelinePayload, T1> : CommendPipeline<PipelinePayload>
        where PipelinePayload : struct
        where T1 : IComponent
    {
        protected sealed override void Run(PipelinePayload value, Entity entity)
        {
            if (!entity.Has<T1>())
            {
                return;
            }

            ref T1 component1 = ref entity.Get<T1>();
            Run(value, entity, ref component1);
        }

        protected abstract void Run(PipelinePayload value, Entity entity, ref T1 component1);
    }

    public abstract class CommendPipeline<PipelinePayload, T1, T2> : CommendPipeline<PipelinePayload>
        where PipelinePayload : struct
        where T1 : IComponent
        where T2 : IComponent
    {
        protected sealed override void Run(PipelinePayload value, Entity entity)
        {
            if (!entity.Has<T1, T2>())
            {
                return;
            }

            var components = entity.Get<T1, T2>();
            Run(value, entity, ref components.t0.Value, ref components.t1.Value);
        }

        protected abstract void Run(PipelinePayload value, Entity entity, ref T1 component1, ref T2 component2);
    }

    public abstract class CommendPipeline<PipelinePayload, T1, T2, T3> : CommendPipeline<PipelinePayload>
        where PipelinePayload : struct
        where T1 : IComponent
        where T2 : IComponent
        where T3 : IComponent
    {
        protected sealed override void Run(PipelinePayload value, Entity entity)
        {
            if (!entity.Has<T1, T2, T3>())
            {
                return;
            }

            var components = entity.Get<T1, T2, T3>();
            Run(value, entity, ref components.t0.Value, ref components.t1.Value, ref components.t2.Value);
        }

        protected abstract void Run(
            PipelinePayload value,
            Entity entity,
            ref T1 component1,
            ref T2 component2,
            ref T3 component3);
    }

    public abstract class CommendPipeline<PipelinePayload, T1, T2, T3, T4> : CommendPipeline<PipelinePayload>
        where PipelinePayload : struct
        where T1 : IComponent
        where T2 : IComponent
        where T3 : IComponent
        where T4 : IComponent
    {
        protected sealed override void Run(PipelinePayload value, Entity entity)
        {
            if (!entity.Has<T1, T2, T3, T4>())
            {
                return;
            }

            var components = entity.Get<T1, T2, T3, T4>();
            Run(
                value,
                entity,
                ref components.t0.Value,
                ref components.t1.Value,
                ref components.t2.Value,
                ref components.t3.Value);
        }

        protected abstract void Run(
            PipelinePayload value,
            Entity entity,
            ref T1 component1,
            ref T2 component2,
            ref T3 component3,
            ref T4 component4);
    }

    public abstract class CommendPipeline<PipelinePayload, T1, T2, T3, T4, T5> : CommendPipeline<PipelinePayload>
        where PipelinePayload : struct
        where T1 : IComponent
        where T2 : IComponent
        where T3 : IComponent
        where T4 : IComponent
        where T5 : IComponent
    {
        protected sealed override void Run(PipelinePayload value, Entity entity)
        {
            if (!entity.Has<T1, T2, T3, T4, T5>())
            {
                return;
            }

            var components = entity.Get<T1, T2, T3, T4, T5>();
            Run(
                value,
                entity,
                ref components.t0.Value,
                ref components.t1.Value,
                ref components.t2.Value,
                ref components.t3.Value,
                ref components.t4.Value);
        }

        protected abstract void Run(
            PipelinePayload value,
            Entity entity,
            ref T1 component1,
            ref T2 component2,
            ref T3 component3,
            ref T4 component4,
            ref T5 component5);
    }

    public abstract class CommendPipeline<PipelinePayload, T1, T2, T3, T4, T5, T6> : CommendPipeline<PipelinePayload>
        where PipelinePayload : struct
        where T1 : IComponent
        where T2 : IComponent
        where T3 : IComponent
        where T4 : IComponent
        where T5 : IComponent
        where T6 : IComponent
    {
        protected sealed override void Run(PipelinePayload value, Entity entity)
        {
            if (!entity.Has<T1, T2, T3, T4, T5, T6>())
            {
                return;
            }

            var components = entity.Get<T1, T2, T3, T4, T5, T6>();
            Run(
                value,
                entity,
                ref components.t0.Value,
                ref components.t1.Value,
                ref components.t2.Value,
                ref components.t3.Value,
                ref components.t4.Value,
                ref components.t5.Value);
        }

        protected abstract void Run(
            PipelinePayload value,
            Entity entity,
            ref T1 component1,
            ref T2 component2,
            ref T3 component3,
            ref T4 component4,
            ref T5 component5,
            ref T6 component6);
    }
}
