using System.Collections.Generic;
using Arch.Core;
using Core.Core.BuffV2.Component;
using UnityEngine;

namespace Core.Core.BuffV2.Runtime
{
    public enum BuffApplyResultKind : byte
    {
        None = 0,
        Added = 1,
        Refreshed = 2,
        StackChanged = 3
    }

    public sealed class BuffRuntimeController
    {
        private readonly IBuffTemplateRepository templateRepository;
        private readonly IBuffRuntimeStore runtimeStore;
        private readonly IBuffCacheStore cacheStore;
        private readonly IBuffTagSetStore tagSetStore;
        private readonly BuffAttributeAggregator attributeAggregator;
        private readonly BuffPeriodicStateStore periodicStateStore;

        public BuffRuntimeController(
            IBuffTemplateRepository templateRepository,
            IBuffRuntimeStore runtimeStore,
            IBuffCacheStore cacheStore,
            IBuffTagSetStore tagSetStore,
            BuffAttributeAggregator attributeAggregator,
            BuffPeriodicStateStore periodicStateStore)
        {
            this.templateRepository = templateRepository;
            this.runtimeStore = runtimeStore;
            this.cacheStore = cacheStore;
            this.tagSetStore = tagSetStore;
            this.attributeAggregator = attributeAggregator;
            this.periodicStateStore = periodicStateStore;
        }

        public void EnsureInitialized(
            Arch.Core.Entity owner,
            ref BuffContainerRefComponent containerRef,
            ref BuffCacheRefComponent cacheRef,
            ref BuffTagSetRefComponent tagRef,
            ref BuffRuntimeStateComponent runtimeState,
            ref BuffDirtyComponent dirty)
        {
            if (runtimeState.Initialized)
            {
                return;
            }

            cacheRef.CacheId = cacheStore.CreateCache();
            tagRef.TagSetId = tagSetStore.CreateTagSet();
            containerRef.ContainerId = runtimeStore.CreateContainer(owner, cacheRef.CacheId, tagRef.TagSetId);
            runtimeState.Initialized = true;

            dirty.Flags |= BuffDirtyFlags.Attribute | BuffDirtyFlags.Tag | BuffDirtyFlags.Lifecycle;
            dirty.Version++;
        }

        public bool TryApply(
            Arch.Core.Entity owner,
            Arch.Core.Entity source,
            BuffTemplateId templateId,
            short stackDelta,
            float durationOverride,
            ref BuffContainerRefComponent containerRef,
            ref BuffCacheRefComponent cacheRef,
            ref BuffTagSetRefComponent tagRef,
            ref BuffRuntimeStateComponent runtimeState,
            ref BuffDirtyComponent dirty,
            out BuffInstanceState changedInstance,
            out BuffApplyResultKind resultKind)
        {
            EnsureInitialized(owner, ref containerRef, ref cacheRef, ref tagRef, ref runtimeState, ref dirty);

            if (!templateRepository.TryGet(templateId, out BuffTemplate template))
            {
                changedInstance = default;
                resultKind = BuffApplyResultKind.None;
                return false;
            }

            float now = Time.time;
            short appliedStacks = (short)Mathf.Max(1, stackDelta);

            if (template.StackPolicy != BuffStackPolicy.Independent &&
                runtimeStore.TryFindFirstInstance(containerRef.ContainerId, templateId, out BuffInstanceState instance))
            {
                short originalStack = instance.StackCount;
                switch (template.StackPolicy)
                {
                    case BuffStackPolicy.UniqueRefreshDuration:
                        instance.StackCount = (short)Mathf.Clamp(originalStack, 1, Mathf.Max(1, template.MaxStacks));
                        resultKind = BuffApplyResultKind.Refreshed;
                        break;
                    case BuffStackPolicy.AddStacksRefreshDuration:
                        instance.StackCount = (short)Mathf.Clamp(originalStack + appliedStacks, 1, Mathf.Max(1, template.MaxStacks));
                        resultKind = instance.StackCount == originalStack
                            ? BuffApplyResultKind.Refreshed
                            : BuffApplyResultKind.StackChanged;
                        break;
                    default:
                        resultKind = BuffApplyResultKind.Refreshed;
                        break;
                }

                instance.Source = source;
                instance.ExpireTime = ResolveExpireTime(template, durationOverride, now);
                instance.Flags |= BuffStateFlags.Active;

                runtimeStore.UpdateInstance(instance);
                periodicStateStore.Initialize(instance.InstanceId, template, now);
                RebuildTags(containerRef.ContainerId, tagRef.TagSetId);
                cacheStore.MarkAllDirty(cacheRef.CacheId);
                TouchDirty(ref dirty);

                changedInstance = instance;
                return true;
            }

            BuffInstanceState created = new BuffInstanceState
            {
                TemplateId = template.Id,
                Owner = owner,
                Source = source,
                StackCount = (short)Mathf.Clamp(appliedStacks, 1, Mathf.Max(1, template.MaxStacks)),
                StartTime = now,
                ExpireTime = ResolveExpireTime(template, durationOverride, now),
                Flags = BuffStateFlags.Active
            };

            BuffInstanceId instanceId = runtimeStore.AddInstance(containerRef.ContainerId, created);
            if (!runtimeStore.TryGetInstance(instanceId, out created))
            {
                changedInstance = default;
                resultKind = BuffApplyResultKind.None;
                return false;
            }

            periodicStateStore.Initialize(created.InstanceId, template, now);
            RebuildTags(containerRef.ContainerId, tagRef.TagSetId);
            cacheStore.MarkAllDirty(cacheRef.CacheId);
            TouchDirty(ref dirty);

            changedInstance = created;
            resultKind = BuffApplyResultKind.Added;
            return true;
        }

        public bool TryRemove(
            Arch.Core.Entity owner,
            BuffInstanceId instanceId,
            ref BuffContainerRefComponent containerRef,
            ref BuffCacheRefComponent cacheRef,
            ref BuffTagSetRefComponent tagRef,
            ref BuffRuntimeStateComponent runtimeState,
            ref BuffDirtyComponent dirty,
            out BuffInstanceState removedInstance)
        {
            EnsureInitialized(owner, ref containerRef, ref cacheRef, ref tagRef, ref runtimeState, ref dirty);

            if (!runtimeStore.TryGetInstance(instanceId, out removedInstance))
            {
                return false;
            }

            if (removedInstance.Owner != owner)
            {
                return false;
            }

            if (!runtimeStore.RemoveInstance(instanceId))
            {
                return false;
            }

            periodicStateStore.Remove(instanceId);
            RebuildTags(containerRef.ContainerId, tagRef.TagSetId);
            cacheStore.MarkAllDirty(cacheRef.CacheId);
            TouchDirty(ref dirty);
            return true;
        }

        public int CollectExpiredInstances(int containerId, float now, List<BuffInstanceId> buffer)
        {
            buffer.Clear();
            IReadOnlyList<BuffInstanceState> instances = runtimeStore.GetInstances(containerId);
            for (int i = 0; i < instances.Count; i++)
            {
                BuffInstanceState instance = instances[i];
                if ((instance.Flags & BuffStateFlags.Active) == 0)
                {
                    continue;
                }

                if (instance.ExpireTime != float.PositiveInfinity && instance.ExpireTime <= now)
                {
                    buffer.Add(instance.InstanceId);
                }
            }

            return buffer.Count;
        }

        public float QueryAttribute(
            Arch.Core.Entity owner,
            CombatStatId statId,
            ref BuffContainerRefComponent containerRef,
            ref BuffCacheRefComponent cacheRef,
            ref BuffTagSetRefComponent tagRef,
            ref BuffRuntimeStateComponent runtimeState,
            ref BuffDirtyComponent dirty)
        {
            EnsureInitialized(owner, ref containerRef, ref cacheRef, ref tagRef, ref runtimeState, ref dirty);

            if (cacheStore.TryGet(cacheRef.CacheId, statId, out float cached))
            {
                return cached;
            }

            float value = attributeAggregator.Evaluate(owner, containerRef.ContainerId, statId);
            cacheStore.Set(cacheRef.CacheId, statId, value);
            return value;
        }

        private static float ResolveExpireTime(BuffTemplate template, float durationOverride, float now)
        {
            if (template.DurationMode == BuffDurationMode.Infinite)
            {
                return float.PositiveInfinity;
            }

            float duration = durationOverride >= 0f ? durationOverride : template.DefaultDuration;
            return now + Mathf.Max(0f, duration);
        }

        private void RebuildTags(int containerId, int tagSetId)
        {
            tagSetStore.Clear(tagSetId);

            IReadOnlyList<BuffInstanceState> instances = runtimeStore.GetInstances(containerId);
            for (int i = 0; i < instances.Count; i++)
            {
                BuffInstanceState instance = instances[i];
                if ((instance.Flags & BuffStateFlags.Active) == 0)
                {
                    continue;
                }

                if (!templateRepository.TryGet(instance.TemplateId, out BuffTemplate template))
                {
                    continue;
                }

                int[] grantedTags = template.GrantedTags;
                for (int j = 0; j < grantedTags.Length; j++)
                {
                    tagSetStore.AddTag(tagSetId, grantedTags[j]);
                }
            }
        }

        private static void TouchDirty(ref BuffDirtyComponent dirty)
        {
            dirty.Flags |= BuffDirtyFlags.Attribute | BuffDirtyFlags.Tag | BuffDirtyFlags.Lifecycle;
            dirty.Version++;
        }
    }
}
