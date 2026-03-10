using System;
using System.Collections.Generic;
using Arch.Core;

namespace Core.Core.BuffV2.Runtime
{
    [Flags]
    public enum BuffStateFlags : byte
    {
        None = 0,
        Active = 1 << 0,
        PendingRemove = 1 << 1
    }

    public struct BuffInstanceState
    {
        public BuffInstanceId InstanceId;
        public BuffTemplateId TemplateId;
        public Arch.Core.Entity Owner;
        public Arch.Core.Entity Source;
        public short StackCount;
        public float StartTime;
        public float ExpireTime;
        public BuffStateFlags Flags;
    }

    public struct BuffContainerState
    {
        public Arch.Core.Entity Owner;
        public int ContainerId;
        public int CacheId;
        public int TagSetId;
        public int ActiveVersion;
        public int ActiveCount;
    }

    public interface IBuffRuntimeStore
    {
        int CreateContainer(Arch.Core.Entity owner, int cacheId, int tagSetId);
        bool TryGetContainer(int containerId, out BuffContainerState state);
        bool TryGetInstance(BuffInstanceId instanceId, out BuffInstanceState instance);
        IReadOnlyList<BuffInstanceState> GetInstances(int containerId);
        BuffInstanceId AddInstance(int containerId, in BuffInstanceState prototype);
        bool UpdateInstance(in BuffInstanceState instance);
        bool RemoveInstance(BuffInstanceId instanceId);
        bool TryFindFirstInstance(int containerId, BuffTemplateId templateId, out BuffInstanceState instance);
    }

    public sealed class BuffRuntimeStore : IBuffRuntimeStore
    {
        private sealed class ContainerRuntime
        {
            public BuffContainerState State;
            public readonly List<BuffInstanceState> Instances = new List<BuffInstanceState>(4);
        }

        private readonly List<ContainerRuntime> containers = new List<ContainerRuntime>(64);
        private readonly Dictionary<BuffInstanceId, (int containerId, int index)> instanceLocations =
            new Dictionary<BuffInstanceId, (int containerId, int index)>();

        private int nextInstanceId = 1;

        public int CreateContainer(Arch.Core.Entity owner, int cacheId, int tagSetId)
        {
            int containerId = containers.Count + 1;
            containers.Add(new ContainerRuntime
            {
                State = new BuffContainerState
                {
                    Owner = owner,
                    ContainerId = containerId,
                    CacheId = cacheId,
                    TagSetId = tagSetId,
                    ActiveVersion = 1,
                    ActiveCount = 0
                }
            });

            return containerId;
        }

        public bool TryGetContainer(int containerId, out BuffContainerState state)
        {
            if (TryGetContainerRuntime(containerId, out ContainerRuntime runtime))
            {
                state = runtime.State;
                return true;
            }

            state = default;
            return false;
        }

        public bool TryGetInstance(BuffInstanceId instanceId, out BuffInstanceState instance)
        {
            if (instanceLocations.TryGetValue(instanceId, out (int containerId, int index) location) &&
                TryGetContainerRuntime(location.containerId, out ContainerRuntime runtime) &&
                location.index >= 0 &&
                location.index < runtime.Instances.Count)
            {
                instance = runtime.Instances[location.index];
                return true;
            }

            instance = default;
            return false;
        }

        public IReadOnlyList<BuffInstanceState> GetInstances(int containerId)
        {
            if (TryGetContainerRuntime(containerId, out ContainerRuntime runtime))
            {
                return runtime.Instances;
            }

            return Array.Empty<BuffInstanceState>();
        }

        public BuffInstanceId AddInstance(int containerId, in BuffInstanceState prototype)
        {
            if (!TryGetContainerRuntime(containerId, out ContainerRuntime runtime))
            {
                return default;
            }

            BuffInstanceId instanceId = new BuffInstanceId(nextInstanceId++);
            BuffInstanceState instance = prototype;
            instance.InstanceId = instanceId;

            runtime.Instances.Add(instance);
            instanceLocations[instanceId] = (containerId, runtime.Instances.Count - 1);

            runtime.State.ActiveCount = runtime.Instances.Count;
            runtime.State.ActiveVersion++;

            return instanceId;
        }

        public bool UpdateInstance(in BuffInstanceState instance)
        {
            if (!instanceLocations.TryGetValue(instance.InstanceId, out (int containerId, int index) location))
            {
                return false;
            }

            if (!TryGetContainerRuntime(location.containerId, out ContainerRuntime runtime))
            {
                return false;
            }

            if (location.index < 0 || location.index >= runtime.Instances.Count)
            {
                return false;
            }

            runtime.Instances[location.index] = instance;
            runtime.State.ActiveVersion++;
            return true;
        }

        public bool RemoveInstance(BuffInstanceId instanceId)
        {
            if (!instanceLocations.TryGetValue(instanceId, out (int containerId, int index) location))
            {
                return false;
            }

            if (!TryGetContainerRuntime(location.containerId, out ContainerRuntime runtime))
            {
                return false;
            }

            int lastIndex = runtime.Instances.Count - 1;
            if (location.index < 0 || location.index > lastIndex)
            {
                return false;
            }

            if (location.index != lastIndex)
            {
                BuffInstanceState moved = runtime.Instances[lastIndex];
                runtime.Instances[location.index] = moved;
                instanceLocations[moved.InstanceId] = (location.containerId, location.index);
            }

            runtime.Instances.RemoveAt(lastIndex);
            instanceLocations.Remove(instanceId);

            runtime.State.ActiveCount = runtime.Instances.Count;
            runtime.State.ActiveVersion++;
            return true;
        }

        public bool TryFindFirstInstance(int containerId, BuffTemplateId templateId, out BuffInstanceState instance)
        {
            if (TryGetContainerRuntime(containerId, out ContainerRuntime runtime))
            {
                for (int i = 0; i < runtime.Instances.Count; i++)
                {
                    BuffInstanceState current = runtime.Instances[i];
                    if (current.TemplateId == templateId)
                    {
                        instance = current;
                        return true;
                    }
                }
            }

            instance = default;
            return false;
        }

        private bool TryGetContainerRuntime(int containerId, out ContainerRuntime runtime)
        {
            int index = containerId - 1;
            if (index >= 0 && index < containers.Count)
            {
                runtime = containers[index];
                return true;
            }

            runtime = null;
            return false;
        }
    }
}
