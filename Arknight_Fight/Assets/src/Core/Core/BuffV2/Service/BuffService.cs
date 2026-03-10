using System;
using System.Collections.Generic;
using Arch;
using Arch.Core;
using Arch.Core.Extensions;
using Arch.Tools;
using Attributes;
using Core.Core.BuffV2.Commend;
using Core.Core.BuffV2.Component;
using Core.Core.BuffV2.Context;
using Core.Core.BuffV2.Event;
using Core.Core.BuffV2.Feature;
using Core.Core.BuffV2.Runtime;
using LayerBase.Core.Event;
using LayerBase.DI;
using LayerBase.Layers;
using Layers;
using UnityEngine;
using IUpdate = LayerBase.DI.Options.IUpdate;

namespace Core.Core.BuffV2.Service
{
    public interface IBuffFacade
    {
        bool TryApply(in LocalBuffApplyRequest request, out BuffInstanceId instanceId);
        bool TryRemove(in LocalBuffRemoveRequest request);
        bool TryRemoveFirst(Arch.Core.Entity owner, BuffTemplateId templateId, BuffRemoveReason reason, out BuffInstanceId instanceId);
        float QueryAttribute(Arch.Core.Entity owner, CombatStatId statId);
        BuffEffectResult EvaluateEffect(in BuffEffectContext context);
        BuffEffectResult ResolveEffect(in BuffEffectContext context);
        BuffStatusApplyResult EvaluateStatusApply(in BuffStatusApplyContext context);
        BuffStatusApplyResult ResolveStatusApply(in BuffStatusApplyContext context, out BuffInstanceId instanceId);
        bool HasTag(Arch.Core.Entity owner, int tagId);
        bool RaiseEvent(in BuffEventContext context);
    }

    [OwnerLayer(typeof(CoreLayer))]
    public sealed class BuffService : IService, IUpdate, IBuffFacade
    {
        private const uint MaxEventChainDepth = 8;

        private readonly QueryDescription runtimeQuery = new QueryDescription()
            .WithAll<BuffContainerRefComponent, BuffCacheRefComponent, BuffTagSetRefComponent, BuffRuntimeStateComponent, BuffDirtyComponent>();

        private readonly List<BuffInstanceId> expiredBuffer = new List<BuffInstanceId>(16);
        private readonly List<BuffDeferredCommand> deferredCommands = new List<BuffDeferredCommand>(32);
        private readonly List<PendingRemovedEvent> expiredRemovedEvents = new List<PendingRemovedEvent>(16);

        private World world;
        private BuffTemplateRepository templateRepository;
        private BuffRuntimeStore runtimeStore;
        private BuffCacheStore cacheStore;
        private BuffTagSetStore tagSetStore;
        private BuffFeatureRegistry featureRegistry;
        private BuffPeriodicStateStore periodicStateStore;
        private BuffRuntimeController runtimeController;
        private BuffEventRouter eventRouter;
        private BuffPeriodicScheduler periodicScheduler;
        private BuffEffectAggregator effectAggregator;
        private BuffStatusApplyAggregator statusApplyAggregator;
        private BuffApplyCommendPipeline applyCommendPipeline;
        private BuffRemoveCommendPipeline removeCommendPipeline;
        private BuffEventCommendPipeline eventCommendPipeline;

        private readonly struct PendingRemovedEvent
        {
            public readonly BuffInstanceState Instance;
            public readonly BuffRemoveReason Reason;

            public PendingRemovedEvent(in BuffInstanceState instance, BuffRemoveReason reason)
            {
                Instance = instance;
                Reason = reason;
            }
        }

        public void ConfigureServices(IServiceCollection services)
        {
            world = NamedWorld.DefaultWord;

            templateRepository = new BuffTemplateRepository();
            runtimeStore = new BuffRuntimeStore();
            cacheStore = new BuffCacheStore();
            tagSetStore = new BuffTagSetStore();
            featureRegistry = new BuffFeatureRegistry();
            periodicStateStore = new BuffPeriodicStateStore();

            var statResolver = new BuffBaseStatResolver();
            var attributeAggregator = new BuffAttributeAggregator(templateRepository, runtimeStore, statResolver);
            effectAggregator = new BuffEffectAggregator(templateRepository, runtimeStore, tagSetStore, featureRegistry);
            statusApplyAggregator = new BuffStatusApplyAggregator(templateRepository, runtimeStore, tagSetStore, featureRegistry);
            runtimeController = new BuffRuntimeController(
                templateRepository,
                runtimeStore,
                cacheStore,
                tagSetStore,
                attributeAggregator,
                periodicStateStore);
            eventRouter = new BuffEventRouter(templateRepository, runtimeStore, tagSetStore, featureRegistry);
            periodicScheduler = new BuffPeriodicScheduler(
                templateRepository,
                runtimeStore,
                tagSetStore,
                featureRegistry,
                periodicStateStore,
                GetTagSetId);
            applyCommendPipeline = new BuffApplyCommendPipeline(this);
            removeCommendPipeline = new BuffRemoveCommendPipeline(this);
            eventCommendPipeline = new BuffEventCommendPipeline(this);

            InitializeFeatureModules();

            services.AddSingleton<IBuffFacade>(this);
            services.AddSingleton<IBuffTemplateRegistry>(templateRepository);
            services.AddSingleton<IBuffTemplateRepository>(templateRepository);
            services.AddSingleton<IBuffRuntimeStore>(runtimeStore);
            services.AddSingleton<IBuffCacheStore>(cacheStore);
            services.AddSingleton<IBuffTagSetStore>(tagSetStore);
            services.AddSingleton<IBuffFeatureRegistry>(featureRegistry);
            services.AddSingleton<IBuffFeatureResolver>(featureRegistry);

            this.Subscribe<LocalBuffApplyRequest>(OnApplyRequest);
            this.Subscribe<LocalBuffRemoveRequest>(OnRemoveRequest);
            this.Subscribe<LocalBuffEventRequest>(OnEventRequest);
        }

        public void Update()
        {
            float now = Time.time;

            applyCommendPipeline.Update();
            removeCommendPipeline.Update();
            eventCommendPipeline.Update();
            InitializePendingEntities();
            TickPeriodicBuffs(now);
            ExpireTimedBuffs(now);
        }

        public bool TryApply(in LocalBuffApplyRequest request, out BuffInstanceId instanceId)
        {
            return TryApplyInternal(in request, 0, out instanceId);
        }

        public bool TryRemove(in LocalBuffRemoveRequest request)
        {
            return TryRemoveInternal(in request, 0);
        }

        public bool TryRemoveFirst(Arch.Core.Entity owner, BuffTemplateId templateId, BuffRemoveReason reason, out BuffInstanceId instanceId)
        {
            instanceId = default;
            if (!owner.isVaild() || !templateId.IsValid)
            {
                return false;
            }

            int containerId = GetContainerId(owner);
            if (containerId <= 0 ||
                !runtimeStore.TryFindFirstInstance(containerId, templateId, out BuffInstanceState instance))
            {
                return false;
            }

            instanceId = instance.InstanceId;
            return TryRemoveInternal(new LocalBuffRemoveRequest(owner, instance.InstanceId, reason), 0);
        }

        public BuffEffectResult EvaluateEffect(in BuffEffectContext context)
        {
            int sourceContainerId = GetContainerId(context.Source);
            int sourceTagSetId = GetTagSetId(context.Source);
            int targetContainerId = GetContainerId(context.Target);
            int targetTagSetId = GetTagSetId(context.Target);
            return effectAggregator.Evaluate(in context, sourceContainerId, sourceTagSetId, targetContainerId, targetTagSetId);
        }

        public BuffEffectResult ResolveEffect(in BuffEffectContext context)
        {
            BuffEffectResult result = EvaluateEffect(in context);
            this.PostDrop(new LocalBuffEffectResolvedEvent(context, result));

            if (result.IsCancelled)
            {
                return result;
            }

            bool hasEffectValue = result.FinalDamage > 0f || result.FinalPoiseDamage > 0f;
            if (context.Source.isVaild() && hasEffectValue)
            {
                RaiseEventInternal(new BuffEventContext(
                    BuffEventKind.OnHit,
                    context.Source,
                    context.Source,
                    context.Target,
                    default,
                    default,
                    result.FinalDamage,
                    Mathf.RoundToInt(result.FinalPoiseDamage),
                    0));
            }

            if (context.Target.isVaild() && hasEffectValue)
            {
                RaiseEventInternal(new BuffEventContext(
                    BuffEventKind.OnDamageTaken,
                    context.Target,
                    context.Source,
                    context.Target,
                    default,
                    default,
                    result.FinalDamage,
                    Mathf.RoundToInt(result.FinalPoiseDamage),
                    0));
            }

            if (context.IsCritical && context.Source.isVaild())
            {
                RaiseEventInternal(new BuffEventContext(
                    BuffEventKind.OnCrit,
                    context.Source,
                    context.Source,
                    context.Target,
                    default,
                    default,
                    result.FinalDamage,
                    0,
                    0));
            }

            return result;
        }

        public BuffStatusApplyResult EvaluateStatusApply(in BuffStatusApplyContext context)
        {
            int sourceContainerId = GetContainerId(context.Source);
            int sourceTagSetId = GetTagSetId(context.Source);
            int targetContainerId = GetContainerId(context.Target);
            int targetTagSetId = GetTagSetId(context.Target);
            return statusApplyAggregator.Evaluate(in context, sourceContainerId, targetContainerId, sourceTagSetId, targetTagSetId);
        }

        public BuffStatusApplyResult ResolveStatusApply(in BuffStatusApplyContext context, out BuffInstanceId instanceId)
        {
            instanceId = default;

            BuffStatusApplyResult evaluated = EvaluateStatusApply(in context);
            if (evaluated.IsCancelled || !evaluated.PassedChance || !context.Target.isVaild() || !context.TemplateId.IsValid)
            {
                this.PostDrop(new LocalBuffStatusApplyResolvedEvent(context, evaluated));
                return evaluated;
            }

            bool applied = TryApplyInternal(
                new LocalBuffApplyRequest(
                    context.Target,
                    context.Source,
                    context.TemplateId,
                    evaluated.FinalStacks,
                    evaluated.FinalDuration),
                0,
                out instanceId);

            var resolved = new BuffStatusApplyResult(
                evaluated.FinalChance,
                evaluated.FinalDuration,
                evaluated.FinalStacks,
                evaluated.IsCancelled,
                evaluated.BypassImmunity,
                evaluated.PassedChance,
                applied);

            this.PostDrop(new LocalBuffStatusApplyResolvedEvent(context, resolved));
            return resolved;
        }

        public float QueryAttribute(Arch.Core.Entity owner, CombatStatId statId)
        {
            if (!owner.isVaild())
            {
                return 0f;
            }

            BuffEntityBootstrap.EnsurePlaceholderComponents(owner);
            var components = owner.Get<BuffContainerRefComponent, BuffCacheRefComponent, BuffTagSetRefComponent, BuffRuntimeStateComponent, BuffDirtyComponent>();

            float value = runtimeController.QueryAttribute(
                owner,
                statId,
                ref components.t0.Value,
                ref components.t1.Value,
                ref components.t2.Value,
                ref components.t3.Value,
                ref components.t4.Value);

            owner.Set(in components.t0.Value, in components.t1.Value, in components.t2.Value, in components.t3.Value, in components.t4.Value);
            return value;
        }

        public bool HasTag(Arch.Core.Entity owner, int tagId)
        {
            if (!owner.isVaild())
            {
                return false;
            }

            BuffEntityBootstrap.EnsurePlaceholderComponents(owner);
            var components = owner.Get<BuffContainerRefComponent, BuffCacheRefComponent, BuffTagSetRefComponent, BuffRuntimeStateComponent, BuffDirtyComponent>();
            runtimeController.EnsureInitialized(
                owner,
                ref components.t0.Value,
                ref components.t1.Value,
                ref components.t2.Value,
                ref components.t3.Value,
                ref components.t4.Value);

            bool hasTag = tagSetStore.HasTag(components.t2.Value.TagSetId, tagId);
            owner.Set(in components.t0.Value, in components.t1.Value, in components.t2.Value, in components.t3.Value, in components.t4.Value);
            return hasTag;
        }

        public bool RaiseEvent(in BuffEventContext context)
        {
            return RaiseEventInternal(in context);
        }

        private EventHandledState OnApplyRequest(in LocalBuffApplyRequest request)
        {
            TryApplyInternal(in request, 0, out _);
            return EventHandledState.Handled;
        }

        private EventHandledState OnRemoveRequest(in LocalBuffRemoveRequest request)
        {
            TryRemoveInternal(in request, 0);
            return EventHandledState.Handled;
        }

        private EventHandledState OnEventRequest(in LocalBuffEventRequest request)
        {
            RaiseEventInternal(in request.Context);
            return EventHandledState.Handled;
        }

        private bool TryApplyInternal(in LocalBuffApplyRequest request, uint chainDepth, out BuffInstanceId instanceId)
        {
            instanceId = default;

            if (!request.Owner.isVaild())
            {
                return false;
            }

            BuffEntityBootstrap.EnsurePlaceholderComponents(request.Owner);

            var components = request.Owner.Get<BuffContainerRefComponent, BuffCacheRefComponent, BuffTagSetRefComponent, BuffRuntimeStateComponent, BuffDirtyComponent>();

            bool applied = runtimeController.TryApply(
                request.Owner,
                request.Source,
                request.TemplateId,
                request.StackDelta,
                request.DurationOverride,
                ref components.t0.Value,
                ref components.t1.Value,
                ref components.t2.Value,
                ref components.t3.Value,
                ref components.t4.Value,
                out BuffInstanceState changedInstance,
                out BuffApplyResultKind resultKind);

            request.Owner.Set(in components.t0.Value, in components.t1.Value, in components.t2.Value, in components.t3.Value, in components.t4.Value);

            if (!applied)
            {
                return false;
            }

            instanceId = changedInstance.InstanceId;
            HandleApplyLifecycle(in changedInstance, resultKind, chainDepth);
            return true;
        }

        private bool TryRemoveInternal(in LocalBuffRemoveRequest request, uint chainDepth)
        {
            if (!request.Owner.isVaild() ||
                !request.Owner.Has<BuffContainerRefComponent, BuffCacheRefComponent, BuffTagSetRefComponent, BuffRuntimeStateComponent, BuffDirtyComponent>())
            {
                return false;
            }

            var components = request.Owner.Get<BuffContainerRefComponent, BuffCacheRefComponent, BuffTagSetRefComponent, BuffRuntimeStateComponent, BuffDirtyComponent>();
            bool removed = runtimeController.TryRemove(
                request.Owner,
                request.InstanceId,
                ref components.t0.Value,
                ref components.t1.Value,
                ref components.t2.Value,
                ref components.t3.Value,
                ref components.t4.Value,
                out BuffInstanceState removedInstance);

            request.Owner.Set(in components.t0.Value, in components.t1.Value, in components.t2.Value, in components.t3.Value, in components.t4.Value);

            if (!removed)
            {
                return false;
            }

            HandleRemoveLifecycle(in removedInstance, request.Reason, chainDepth);
            return true;
        }

        private bool RaiseEventInternal(in BuffEventContext context)
        {
            if (!context.Owner.isVaild())
            {
                return false;
            }

            if (context.ChainDepth >= MaxEventChainDepth)
            {
                ArchLog.LogWarning($"Buff event chain depth reached limit: {context.EventKind} depth={context.ChainDepth}");
                return false;
            }

            BuffEntityBootstrap.EnsurePlaceholderComponents(context.Owner);
            var components = context.Owner.Get<BuffContainerRefComponent, BuffCacheRefComponent, BuffTagSetRefComponent, BuffRuntimeStateComponent, BuffDirtyComponent>();
            runtimeController.EnsureInitialized(
                context.Owner,
                ref components.t0.Value,
                ref components.t1.Value,
                ref components.t2.Value,
                ref components.t3.Value,
                ref components.t4.Value);

            var commandBuffer = new BuffDeferredCommandBuffer();
            int sourceTagSetId = GetTagSetId(context.Source);
            int targetTagSetId = GetTagSetId(context.Target);
            eventRouter.Route(
                components.t0.Value.ContainerId,
                components.t2.Value.TagSetId,
                sourceTagSetId,
                targetTagSetId,
                in context,
                commandBuffer);
            context.Owner.Set(in components.t0.Value, in components.t1.Value, in components.t2.Value, in components.t3.Value, in components.t4.Value);

            return ProcessDeferredCommands(commandBuffer, context.ChainDepth + 1);
        }

        private void HandleApplyLifecycle(in BuffInstanceState instance, BuffApplyResultKind resultKind, uint chainDepth)
        {
            switch (resultKind)
            {
                case BuffApplyResultKind.Added:
                    this.PostDrop(new LocalBuffAddedEvent(instance));
                    RaiseEventInternal(new BuffEventContext(
                        BuffEventKind.OnBuffAdded,
                        instance.Owner,
                        instance.Source,
                        instance.Owner,
                        instance.TemplateId,
                        instance.InstanceId,
                        instance.StackCount,
                        instance.StackCount,
                        chainDepth));
                    break;
                case BuffApplyResultKind.StackChanged:
                    this.PostDrop(new LocalBuffStackChangedEvent(instance));
                    RaiseEventInternal(new BuffEventContext(
                        BuffEventKind.OnBuffStackChanged,
                        instance.Owner,
                        instance.Source,
                        instance.Owner,
                        instance.TemplateId,
                        instance.InstanceId,
                        instance.StackCount,
                        instance.StackCount,
                        chainDepth));
                    break;
            }
        }

        private void HandleRemoveLifecycle(in BuffInstanceState instance, BuffRemoveReason reason, uint chainDepth)
        {
            this.PostDrop(new LocalBuffRemovedEvent(instance, reason));
            RaiseEventInternal(new BuffEventContext(
                BuffEventKind.OnBuffRemoved,
                instance.Owner,
                instance.Source,
                instance.Owner,
                instance.TemplateId,
                instance.InstanceId,
                0f,
                (int)reason,
                chainDepth));
        }

        private bool ProcessDeferredCommands(BuffDeferredCommandBuffer commandBuffer, uint chainDepth)
        {
            if (!commandBuffer.HasPending)
            {
                return false;
            }

            if (chainDepth > MaxEventChainDepth)
            {
                ArchLog.LogWarning($"Buff deferred command chain depth reached limit: {chainDepth}");
                return false;
            }

            deferredCommands.Clear();
            commandBuffer.DrainTo(deferredCommands);

            bool changed = false;
            for (int i = 0; i < deferredCommands.Count; i++)
            {
                BuffDeferredCommand command = deferredCommands[i];
                switch (command.Kind)
                {
                    case BuffDeferredCommandKind.Apply:
                        LocalBuffApplyRequest applyRequest = command.ApplyRequest;
                        if (TryApplyInternal(in applyRequest, chainDepth, out _))
                        {
                            changed = true;
                        }

                        break;
                    case BuffDeferredCommandKind.Remove:
                        LocalBuffRemoveRequest removeRequest = command.RemoveRequest;
                        if (TryRemoveInternal(in removeRequest, chainDepth))
                        {
                            changed = true;
                        }

                        break;
                }
            }

            deferredCommands.Clear();
            return changed;
        }

        private int GetContainerId(Arch.Core.Entity owner)
        {
            if (!owner.isVaild())
            {
                return 0;
            }

            BuffEntityBootstrap.EnsurePlaceholderComponents(owner);
            var components = owner.Get<BuffContainerRefComponent, BuffCacheRefComponent, BuffTagSetRefComponent, BuffRuntimeStateComponent, BuffDirtyComponent>();
            runtimeController.EnsureInitialized(
                owner,
                ref components.t0.Value,
                ref components.t1.Value,
                ref components.t2.Value,
                ref components.t3.Value,
                ref components.t4.Value);
            owner.Set(in components.t0.Value, in components.t1.Value, in components.t2.Value, in components.t3.Value, in components.t4.Value);
            return components.t0.Value.ContainerId;
        }

        private int GetTagSetId(Arch.Core.Entity owner)
        {
            if (!owner.isVaild())
            {
                return 0;
            }

            BuffEntityBootstrap.EnsurePlaceholderComponents(owner);
            var components = owner.Get<BuffContainerRefComponent, BuffCacheRefComponent, BuffTagSetRefComponent, BuffRuntimeStateComponent, BuffDirtyComponent>();
            runtimeController.EnsureInitialized(
                owner,
                ref components.t0.Value,
                ref components.t1.Value,
                ref components.t2.Value,
                ref components.t3.Value,
                ref components.t4.Value);
            owner.Set(in components.t0.Value, in components.t1.Value, in components.t2.Value, in components.t3.Value, in components.t4.Value);
            return components.t2.Value.TagSetId;
        }

        private void InitializePendingEntities()
        {
            world.Query(
                in runtimeQuery,
                (Arch.Core.Entity entity,
                    ref BuffContainerRefComponent containerRef,
                    ref BuffCacheRefComponent cacheRef,
                    ref BuffTagSetRefComponent tagRef,
                    ref BuffRuntimeStateComponent runtimeState,
                    ref BuffDirtyComponent dirty) =>
                {
                    if (runtimeState.Initialized)
                    {
                        return;
                    }

                    runtimeController.EnsureInitialized(entity, ref containerRef, ref cacheRef, ref tagRef, ref runtimeState, ref dirty);
                });
        }

        private void TickPeriodicBuffs(float now)
        {
            var commandBuffer = new BuffDeferredCommandBuffer();

            world.Query(
                in runtimeQuery,
                (Arch.Core.Entity entity,
                    ref BuffContainerRefComponent containerRef,
                    ref BuffCacheRefComponent cacheRef,
                    ref BuffTagSetRefComponent tagRef,
                    ref BuffRuntimeStateComponent runtimeState,
                    ref BuffDirtyComponent dirty) =>
                {
                    if (!runtimeState.Initialized)
                    {
                        return;
                    }

                    periodicScheduler.Tick(containerRef.ContainerId, tagRef.TagSetId, now, commandBuffer);
                });

            ProcessDeferredCommands(commandBuffer, 1);
        }

        private void ExpireTimedBuffs(float now)
        {
            expiredRemovedEvents.Clear();

            world.Query(
                in runtimeQuery,
                (Arch.Core.Entity entity,
                    ref BuffContainerRefComponent containerRef,
                    ref BuffCacheRefComponent cacheRef,
                    ref BuffTagSetRefComponent tagRef,
                    ref BuffRuntimeStateComponent runtimeState,
                    ref BuffDirtyComponent dirty) =>
                {
                    if (!runtimeState.Initialized)
                    {
                        return;
                    }

                    int expiredCount = runtimeController.CollectExpiredInstances(containerRef.ContainerId, now, expiredBuffer);
                    for (int i = 0; i < expiredCount; i++)
                    {
                        BuffInstanceId instanceId = expiredBuffer[i];
                        if (!runtimeController.TryRemove(
                                entity,
                                instanceId,
                                ref containerRef,
                                ref cacheRef,
                                ref tagRef,
                                ref runtimeState,
                                ref dirty,
                                out BuffInstanceState removed))
                        {
                            continue;
                        }

                        expiredRemovedEvents.Add(new PendingRemovedEvent(in removed, BuffRemoveReason.Expired));
                    }
                });

            for (int i = 0; i < expiredRemovedEvents.Count; i++)
            {
                PendingRemovedEvent pending = expiredRemovedEvents[i];
                HandleRemoveLifecycle(in pending.Instance, pending.Reason, 0);
            }

            expiredRemovedEvents.Clear();
        }

        private void InitializeFeatureModules()
        {
            BuffFeatureCollector.Register(typeof(BuffBuiltinFeatureModule));

            var attributes = new List<(BuffFeatureAttribute, Type)>();
            Attributes.Collector.CollectAttributes<BuffFeatureAttribute>(attributes);

            for (int i = 0; i < attributes.Count; i++)
            {
                BuffFeatureCollector.Register(attributes[i].Item2);
            }

            IReadOnlyList<Type> registeredTypes = BuffFeatureCollector.RegisteredTypes;
            for (int i = 0; i < registeredTypes.Count; i++)
            {
                Type type = registeredTypes[i];
                BuffFeatureToken token = BuffFeatureCollector.GetToken(type);
                if (!token.IsValid)
                {
                    ArchLog.LogWarning($"Buff feature token is invalid for type: {type.FullName}");
                    continue;
                }

                if (!BuffFeatureCollector.TryGetInstance(token, out IBuffFeatureModule module))
                {
                    ArchLog.LogWarning($"Buff feature module create failed: {type.FullName}");
                    continue;
                }

                module.Register(featureRegistry);
                BuffFeatureCollector.TryReturnInstance(module);
            }
        }
    }
}
