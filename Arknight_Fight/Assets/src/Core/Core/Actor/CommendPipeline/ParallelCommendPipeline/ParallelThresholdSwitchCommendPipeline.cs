using System;
using Arch;
using Arch.Core;
using Arch.Core.Extensions;
using Tools.CommendPipeline.CommendChannel;
using Tools.CommendPipeline.CommendPipeline;
using Unity.Collections;

namespace Tools.CommendPipeline.Runtime
{
    public abstract class ParallelThresholdSwitchCommendPipeline<TPayload> : QuerySwitchThresholdProvider, IUpdate, IDisposable
        where TPayload : struct
    {
        protected readonly CommandChannel<PipelineCommend<TPayload>> payloadChannel;
        protected readonly QueryCommandIndexCache queryCache;

        protected ParallelThresholdSwitchCommendPipeline(int initialMapCapacity = 256)
        {
            payloadChannel = CommendChannelHub.Instance.GetOrCreate<PipelineCommend<TPayload>>();
            queryCache = new QueryCommandIndexCache(initialMapCapacity);
        }

        internal void Receive(in PipelineCommend<TPayload> payload)
        {
            payloadChannel.Enqueue(in payload);
        }

        protected bool TryGetFrameCommands(out ReadOnlySpan<PipelineCommend<TPayload>> commands)
        {
            payloadChannel.SwapFrame();
            commands = payloadChannel.GetReadBufferUnsafe();
            return commands.Length > 0;
        }

        protected static bool TryTakeSingleWorld(ReadOnlySpan<PipelineCommend<TPayload>> commands, out World world)
        {
            world = null;
            if (commands.Length <= 0)
            {
                return false;
            }

            int worldId = -1;
            for (int i = 0; i < commands.Length; i++)
            {
                Entity entity = commands[i].entity;
                if (!entity.isVaild())
                {
                    continue;
                }

                if (worldId < 0)
                {
                    worldId = entity.WorldId;
                    continue;
                }

                if (entity.WorldId != worldId)
                {
                    return false;
                }
            }

            if (worldId < 0)
            {
                return false;
            }

            try
            {
                world = World.Worlds[worldId];
                return world != null;
            }
            catch
            {
                return false;
            }
        }

        protected NativeParallelMultiHashMap<int, int> BuildCommandMap(ReadOnlySpan<PipelineCommend<TPayload>> commands)
        {
            queryCache.EnsureCapacity(commands.Length);
            queryCache.Clear();

            NativeParallelMultiHashMap<int, int> map = queryCache.Map;
            for (int i = 0; i < commands.Length; i++)
            {
                Entity entity = commands[i].entity;
                if (!entity.isVaild())
                {
                    continue;
                }

                map.Add(entity.Id, i);
            }

            return map;
        }

        public abstract void Update();

        public virtual void Dispose()
        {
            queryCache.Dispose();
        }
    }

    public abstract class ParallelThresholdSwitchCommendPipeline<TPayload, T1> : ParallelThresholdSwitchCommendPipeline<TPayload>
        where TPayload : struct
        where T1 : IComponent
    {
        private readonly QueryDescription query = new QueryDescription().WithAll<T1>();

        protected ParallelThresholdSwitchCommendPipeline(int initialMapCapacity = 256) : base(initialMapCapacity)
        {
        }

        public override void Update()
        {
            if (!TryGetFrameCommands(out ReadOnlySpan<PipelineCommend<TPayload>> commands))
            {
                return;
            }

            if (ShouldUseQuery(commands.Length) && TryTakeSingleWorld(commands, out World world))
            {
                ExecuteQuery(world, commands);
            }
            else
            {
                ExecuteDirect(commands);
            }
        }

        private void ExecuteDirect(ReadOnlySpan<PipelineCommend<TPayload>> commands)
        {
            for (int i = 0; i < commands.Length; i++)
            {
                PipelineCommend<TPayload> cmd = commands[i];
                Entity entity = cmd.entity;

                if (!entity.isVaild() || !entity.Has<T1>())
                {
                    continue;
                }

                ref T1 c1 = ref entity.Get<T1>();
                Run(in cmd.payload, entity, ref c1);
            }
        }

        private void ExecuteQuery(World world, ReadOnlySpan<PipelineCommend<TPayload>> commands)
        {
            NativeParallelMultiHashMap<int, int> map = BuildCommandMap(commands);
            world.ParallelQuery(in query, (Entity entity, ref T1 c1) =>
            {
                if (!map.TryGetFirstValue(entity.Id, out int cmdIndex, out NativeParallelMultiHashMapIterator<int> iterator))
                {
                    return;
                }

                do
                {
                    PipelineCommend<TPayload> cmd = payloadChannel.Get(cmdIndex);
                    Run(in cmd.payload, entity, ref c1);
                }
                while (map.TryGetNextValue(out cmdIndex, ref iterator));
            });
        }

        protected abstract void Run(in TPayload payload, Entity entity, ref T1 component1);
    }

    public abstract class ParallelThresholdSwitchCommendPipeline<TPayload, T1, T2> : ParallelThresholdSwitchCommendPipeline<TPayload>
        where TPayload : struct
        where T1 : IComponent
        where T2 : IComponent
    {
        private readonly QueryDescription query = new QueryDescription().WithAll<T1, T2>();

        protected ParallelThresholdSwitchCommendPipeline(int initialMapCapacity = 256) : base(initialMapCapacity)
        {
        }

        public override void Update()
        {
            if (!TryGetFrameCommands(out ReadOnlySpan<PipelineCommend<TPayload>> commands))
            {
                return;
            }

            if (ShouldUseQuery(commands.Length) && TryTakeSingleWorld(commands, out World world))
            {
                ExecuteQuery(world, commands);
            }
            else
            {
                ExecuteDirect(commands);
            }
        }

        private void ExecuteDirect(ReadOnlySpan<PipelineCommend<TPayload>> commands)
        {
            for (int i = 0; i < commands.Length; i++)
            {
                PipelineCommend<TPayload> cmd = commands[i];
                Entity entity = cmd.entity;

                if (!entity.isVaild() || !entity.Has<T1, T2>())
                {
                    continue;
                }

                var components = entity.Get<T1, T2>();
                Run(in cmd.payload, entity, ref components.t0.Value, ref components.t1.Value);
            }
        }

        private void ExecuteQuery(World world, ReadOnlySpan<PipelineCommend<TPayload>> commands)
        {
            NativeParallelMultiHashMap<int, int> map = BuildCommandMap(commands);
            world.ParallelQuery(in query, (Entity entity, ref T1 c1, ref T2 c2) =>
            {
                if (!map.TryGetFirstValue(entity.Id, out int cmdIndex, out NativeParallelMultiHashMapIterator<int> iterator))
                {
                    return;
                }

                do
                {
                    PipelineCommend<TPayload> cmd = payloadChannel.Get(cmdIndex);
                    Run(in cmd.payload, entity, ref c1, ref c2);
                }
                while (map.TryGetNextValue(out cmdIndex, ref iterator));
            });
        }

        protected abstract void Run(in TPayload payload, Entity entity, ref T1 component1, ref T2 component2);
    }

    public abstract class ParallelThresholdSwitchCommendPipeline<TPayload, T1, T2, T3> : ParallelThresholdSwitchCommendPipeline<TPayload>
        where TPayload : struct
        where T1 : IComponent
        where T2 : IComponent
        where T3 : IComponent
    {
        private readonly QueryDescription query = new QueryDescription().WithAll<T1, T2, T3>();

        protected ParallelThresholdSwitchCommendPipeline(int initialMapCapacity = 256) : base(initialMapCapacity)
        {
        }

        public override void Update()
        {
            if (!TryGetFrameCommands(out ReadOnlySpan<PipelineCommend<TPayload>> commands))
            {
                return;
            }

            if (ShouldUseQuery(commands.Length) && TryTakeSingleWorld(commands, out World world))
            {
                ExecuteQuery(world, commands);
            }
            else
            {
                ExecuteDirect(commands);
            }
        }

        private void ExecuteDirect(ReadOnlySpan<PipelineCommend<TPayload>> commands)
        {
            for (int i = 0; i < commands.Length; i++)
            {
                PipelineCommend<TPayload> cmd = commands[i];
                Entity entity = cmd.entity;

                if (!entity.isVaild() || !entity.Has<T1, T2, T3>())
                {
                    continue;
                }

                var components = entity.Get<T1, T2, T3>();
                Run(in cmd.payload, entity, ref components.t0.Value, ref components.t1.Value, ref components.t2.Value);
            }
        }

        private void ExecuteQuery(World world, ReadOnlySpan<PipelineCommend<TPayload>> commands)
        {
            NativeParallelMultiHashMap<int, int> map = BuildCommandMap(commands);
            world.ParallelQuery(in query, (Entity entity, ref T1 c1, ref T2 c2, ref T3 c3) =>
            {
                if (!map.TryGetFirstValue(entity.Id, out int cmdIndex, out NativeParallelMultiHashMapIterator<int> iterator))
                {
                    return;
                }

                do
                {
                    PipelineCommend<TPayload> cmd = payloadChannel.Get(cmdIndex);
                    Run(in cmd.payload, entity, ref c1, ref c2, ref c3);
                }
                while (map.TryGetNextValue(out cmdIndex, ref iterator));
            });
        }

        protected abstract void Run(
            in TPayload payload,
            Entity entity,
            ref T1 component1,
            ref T2 component2,
            ref T3 component3);
    }

    public abstract class ParallelThresholdSwitchCommendPipeline<TPayload, T1, T2, T3, T4> : ParallelThresholdSwitchCommendPipeline<TPayload>
        where TPayload : struct
        where T1 : IComponent
        where T2 : IComponent
        where T3 : IComponent
        where T4 : IComponent
    {
        private readonly QueryDescription query = new QueryDescription().WithAll<T1, T2, T3, T4>();

        protected ParallelThresholdSwitchCommendPipeline(int initialMapCapacity = 256) : base(initialMapCapacity)
        {
        }

        public override void Update()
        {
            if (!TryGetFrameCommands(out ReadOnlySpan<PipelineCommend<TPayload>> commands))
            {
                return;
            }

            if (ShouldUseQuery(commands.Length) && TryTakeSingleWorld(commands, out World world))
            {
                ExecuteQuery(world, commands);
            }
            else
            {
                ExecuteDirect(commands);
            }
        }

        private void ExecuteDirect(ReadOnlySpan<PipelineCommend<TPayload>> commands)
        {
            for (int i = 0; i < commands.Length; i++)
            {
                PipelineCommend<TPayload> cmd = commands[i];
                Entity entity = cmd.entity;

                if (!entity.isVaild() || !entity.Has<T1, T2, T3, T4>())
                {
                    continue;
                }

                var components = entity.Get<T1, T2, T3, T4>();
                Run(
                    in cmd.payload,
                    entity,
                    ref components.t0.Value,
                    ref components.t1.Value,
                    ref components.t2.Value,
                    ref components.t3.Value);
            }
        }

        private void ExecuteQuery(World world, ReadOnlySpan<PipelineCommend<TPayload>> commands)
        {
            NativeParallelMultiHashMap<int, int> map = BuildCommandMap(commands);
            world.ParallelQuery(in query, (Entity entity, ref T1 c1, ref T2 c2, ref T3 c3, ref T4 c4) =>
            {
                if (!map.TryGetFirstValue(entity.Id, out int cmdIndex, out NativeParallelMultiHashMapIterator<int> iterator))
                {
                    return;
                }

                do
                {
                    PipelineCommend<TPayload> cmd = payloadChannel.Get(cmdIndex);
                    Run(in cmd.payload, entity, ref c1, ref c2, ref c3, ref c4);
                }
                while (map.TryGetNextValue(out cmdIndex, ref iterator));
            });
        }

        protected abstract void Run(
            in TPayload payload,
            Entity entity,
            ref T1 component1,
            ref T2 component2,
            ref T3 component3,
            ref T4 component4);
    }

    public abstract class ParallelThresholdSwitchCommendPipeline<TPayload, T1, T2, T3, T4, T5> : ParallelThresholdSwitchCommendPipeline<TPayload>
        where TPayload : struct
        where T1 : IComponent
        where T2 : IComponent
        where T3 : IComponent
        where T4 : IComponent
        where T5 : IComponent
    {
        private readonly QueryDescription query = new QueryDescription().WithAll<T1, T2, T3, T4, T5>();

        protected ParallelThresholdSwitchCommendPipeline(int initialMapCapacity = 256) : base(initialMapCapacity)
        {
        }

        public override void Update()
        {
            if (!TryGetFrameCommands(out ReadOnlySpan<PipelineCommend<TPayload>> commands))
            {
                return;
            }

            if (ShouldUseQuery(commands.Length) && TryTakeSingleWorld(commands, out World world))
            {
                ExecuteQuery(world, commands);
            }
            else
            {
                ExecuteDirect(commands);
            }
        }

        private void ExecuteDirect(ReadOnlySpan<PipelineCommend<TPayload>> commands)
        {
            for (int i = 0; i < commands.Length; i++)
            {
                PipelineCommend<TPayload> cmd = commands[i];
                Entity entity = cmd.entity;

                if (!entity.isVaild() || !entity.Has<T1, T2, T3, T4, T5>())
                {
                    continue;
                }

                var components = entity.Get<T1, T2, T3, T4, T5>();
                Run(
                    in cmd.payload,
                    entity,
                    ref components.t0.Value,
                    ref components.t1.Value,
                    ref components.t2.Value,
                    ref components.t3.Value,
                    ref components.t4.Value);
            }
        }

        private void ExecuteQuery(World world, ReadOnlySpan<PipelineCommend<TPayload>> commands)
        {
            NativeParallelMultiHashMap<int, int> map = BuildCommandMap(commands);
            world.ParallelQuery(in query, (Entity entity, ref T1 c1, ref T2 c2, ref T3 c3, ref T4 c4, ref T5 c5) =>
            {
                if (!map.TryGetFirstValue(entity.Id, out int cmdIndex, out NativeParallelMultiHashMapIterator<int> iterator))
                {
                    return;
                }

                do
                {
                    PipelineCommend<TPayload> cmd = payloadChannel.Get(cmdIndex);
                    Run(in cmd.payload, entity, ref c1, ref c2, ref c3, ref c4, ref c5);
                }
                while (map.TryGetNextValue(out cmdIndex, ref iterator));
            });
        }

        protected abstract void Run(
            in TPayload payload,
            Entity entity,
            ref T1 component1,
            ref T2 component2,
            ref T3 component3,
            ref T4 component4,
            ref T5 component5);
    }

    public abstract class ParallelThresholdSwitchCommendPipeline<TPayload, T1, T2, T3, T4, T5, T6> : ParallelThresholdSwitchCommendPipeline<TPayload>
        where TPayload : struct
        where T1 : IComponent
        where T2 : IComponent
        where T3 : IComponent
        where T4 : IComponent
        where T5 : IComponent
        where T6 : IComponent
    {
        private readonly QueryDescription query = new QueryDescription().WithAll<T1, T2, T3, T4, T5, T6>();

        protected ParallelThresholdSwitchCommendPipeline(int initialMapCapacity = 256) : base(initialMapCapacity)
        {
        }

        public override void Update()
        {
            if (!TryGetFrameCommands(out ReadOnlySpan<PipelineCommend<TPayload>> commands))
            {
                return;
            }

            if (ShouldUseQuery(commands.Length) && TryTakeSingleWorld(commands, out World world))
            {
                ExecuteQuery(world, commands);
            }
            else
            {
                ExecuteDirect(commands);
            }
        }

        private void ExecuteDirect(ReadOnlySpan<PipelineCommend<TPayload>> commands)
        {
            for (int i = 0; i < commands.Length; i++)
            {
                PipelineCommend<TPayload> cmd = commands[i];
                Entity entity = cmd.entity;

                if (!entity.isVaild() || !entity.Has<T1, T2, T3, T4, T5, T6>())
                {
                    continue;
                }

                var components = entity.Get<T1, T2, T3, T4, T5, T6>();
                Run(
                    in cmd.payload,
                    entity,
                    ref components.t0.Value,
                    ref components.t1.Value,
                    ref components.t2.Value,
                    ref components.t3.Value,
                    ref components.t4.Value,
                    ref components.t5.Value);
            }
        }

        private void ExecuteQuery(World world, ReadOnlySpan<PipelineCommend<TPayload>> commands)
        {
            NativeParallelMultiHashMap<int, int> map = BuildCommandMap(commands);
            world.ParallelQuery(in query, (Entity entity, ref T1 c1, ref T2 c2, ref T3 c3, ref T4 c4, ref T5 c5, ref T6 c6) =>
            {
                if (!map.TryGetFirstValue(entity.Id, out int cmdIndex, out NativeParallelMultiHashMapIterator<int> iterator))
                {
                    return;
                }

                do
                {
                    PipelineCommend<TPayload> cmd = payloadChannel.Get(cmdIndex);
                    Run(in cmd.payload, entity, ref c1, ref c2, ref c3, ref c4, ref c5, ref c6);
                }
                while (map.TryGetNextValue(out cmdIndex, ref iterator));
            });
        }

        protected abstract void Run(
            in TPayload payload,
            Entity entity,
            ref T1 component1,
            ref T2 component2,
            ref T3 component3,
            ref T4 component4,
            ref T5 component5,
            ref T6 component6);
    }
}
