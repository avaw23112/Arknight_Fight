using System;
using Arch;
using Arch.Core;
using Arch.Core.Extensions;
using Arch.Tools;
using Core.Core.Attack;
using UnityEngine;
using Core.Entity;
using Core.Graph.PhysicsWrapper;
using Core.Core.Entity.Boss;
using Core.Core.Entity.Boss.Collector;
using Core.Core.Entity.Boss.Component;
using Core.Core.Entity.Enemy.Collector;
using Core.Core.Entity.Enemy.Component;
using Core.Core.Event;
using Core.Net.NetEvent.ServerMessage;
using Core.Net.NetEvent.ClientEvent;
using Core.Net.NetEventBus;
using Core.Net.Component;
using LayerBase.Async;
using LayerBase.DI;
using System.Collections.Generic;
using Tools.WorldState;
using Core.Net.NetEvent.NetEvent.State;


namespace Core.Core.Entity
{
    /// <summary>
    /// 统一的实体创建/销毁入口，封装 Boss 与 Enemy 的共用流程。
    /// 封装网络上的实体同步流程
    /// </summary>
    public sealed class EntityManager : IWorldState<EntitiesWorldState>
    {
        private readonly World world;
        private readonly ILogicViewPool viewPool;
        private readonly IService service;
        private readonly EntityHandleTable entityHandleTable = new EntityHandleTable();
        private readonly List<NetEntityToken> destroyBuffer = new List<NetEntityToken>(32);
        private static readonly ComponentType[] EnemyCreateSignature =
        {
            typeof(PositionComponent),
            typeof(RotationComponent),
            typeof(EnemyTag),
            typeof(ArchetypeInfoComponent),
            typeof(NetEntityTokenComponent),
            typeof(ViewComponent),
            typeof(EnemyIdentityComponent),
            typeof(EnemyCapabilityMaskComponent),
            typeof(EnemyLodComponent),
            typeof(EnemyBlackboardComponent),
            typeof(EnemyDirtyFlagsComponent),
            typeof(EnemySyncShadowComponent),
            typeof(EnemyCommandMailboxComponent),
            typeof(EnemyTargetRequestComponent),
            typeof(EnemyNavRequestComponent),
            typeof(EnemyHitInboxComponent),
            typeof(EnemyBuffRequestComponent),
            typeof(EnemyProjectileRequestComponent),
            typeof(TargetPolicyComponent),
            typeof(EnemyTargetRuntimeComponent),
            typeof(EnemyPerceptionRuntimeComponent),
            typeof(NavPolicyComponent),
            typeof(NavTuningComponent),
            typeof(EnemyNavRuntimeComponent),
            typeof(EnemyAvoidanceComponent),
            typeof(KinematicVelocityComponent),
            typeof(KinematicDeltaComponent),
            typeof(RigidbodyComponent),
            typeof(CombatBaseStatComponent),
            typeof(EnemyCombatRuntimeComponent),
            typeof(HurtPolicyComponent),
            typeof(EnemyInterruptStateComponent),
            typeof(EnemyHurtStateComponent),
            typeof(EnemyHitResolvedComponent),
            typeof(EnemyBuffContainerComponent),
            typeof(EnemyStatModifierAggregateComponent),
            typeof(BuffResistTagComponent),
            typeof(ProjectileWeaponConfigComponent),
            typeof(EnemyChargeRuntimeComponent)
        };

        private static readonly ComponentType[] EnemyCreateSignatureWithPhysics =
        {
            typeof(PositionComponent),
            typeof(RotationComponent),
            typeof(EnemyTag),
            typeof(ArchetypeInfoComponent),
            typeof(NetEntityTokenComponent),
            typeof(ViewComponent),
            typeof(EnemyIdentityComponent),
            typeof(EnemyCapabilityMaskComponent),
            typeof(EnemyLodComponent),
            typeof(EnemyBlackboardComponent),
            typeof(EnemyDirtyFlagsComponent),
            typeof(EnemySyncShadowComponent),
            typeof(EnemyCommandMailboxComponent),
            typeof(EnemyTargetRequestComponent),
            typeof(EnemyNavRequestComponent),
            typeof(EnemyHitInboxComponent),
            typeof(EnemyBuffRequestComponent),
            typeof(EnemyProjectileRequestComponent),
            typeof(TargetPolicyComponent),
            typeof(EnemyTargetRuntimeComponent),
            typeof(EnemyPerceptionRuntimeComponent),
            typeof(NavPolicyComponent),
            typeof(NavTuningComponent),
            typeof(EnemyNavRuntimeComponent),
            typeof(EnemyAvoidanceComponent),
            typeof(KinematicVelocityComponent),
            typeof(KinematicDeltaComponent),
            typeof(RigidbodyComponent),
            typeof(CombatBaseStatComponent),
            typeof(EnemyCombatRuntimeComponent),
            typeof(HurtPolicyComponent),
            typeof(EnemyInterruptStateComponent),
            typeof(EnemyHurtStateComponent),
            typeof(EnemyHitResolvedComponent),
            typeof(EnemyBuffContainerComponent),
            typeof(EnemyStatModifierAggregateComponent),
            typeof(BuffResistTagComponent),
            typeof(ProjectileWeaponConfigComponent),
            typeof(EnemyChargeRuntimeComponent),
            typeof(PhysicsProbeComponent),
            typeof(PhysicsContactComponent),
            typeof(CollisionToggleComponent)
        };

        private delegate bool TryGetArchetype<in TToken, TArchetype>(TToken token, out TArchetype archetype)
            where TArchetype : LogicEntityArchetype;

        public EntityManager(World world, ILogicViewPool viewPool = null, IService service = null)
        {
            this.world = world ?? NamedWorld.DefaultWord;
            this.viewPool = viewPool;
            this.service = service;

            service?.SubscribeAsync<LocalCommend_CreateEntity>(OnLocalCreateCommand);
            service?.SubscribeAsync<LocalCommend_DestroyEntity>(OnLocalDestroyCommand);
            service?.SubscribeAsync<LocalCommend_CreateEntities>(OnLocalCreateBatchCommand);
            service?.SubscribeAsync<LocalCommend_DestroyEntities>(OnLocalDestroyBatchCommand);
            service?.SubscribeAsync<LocalCommend_FlushDestroyBuffer>(OnLocalFlushDestroyBuffer);

            service?.SubscribeAsync<LocalCRS_CreateEntityEvent>(OnServerCreateEntityEvent);
            service?.SubscribeAsync<LocalCRS_DestroyEntityEvent>(OnServerDestroyEntityEvent);
            service?.SubscribeAsync<LocalCRS_CreateEntitiesEvent>(OnServerCreateEntitiesEvent);
            service?.SubscribeAsync<LocalCRS_DestroyEntitiesEvent>(OnServerDestroyEntitiesEvent);
            service?.SubscribeAsync<LocalCRS_EntityWorldStateSyncEvent>(OnServerEntityWorldStateSync);
        }
        
        internal Arch.Core.Entity CreateBoss(BossArchetypeToken token, in LogicSpawnParams spawnParams) =>
            CreateInternal<BossArchetypeToken, BossArchetype, BossTag>(
                token, spawnParams, BossArchetypeCollector.TryGetInstance, BossArchetypeCollector.TryReturnInstance);

        internal Arch.Core.Entity CreateEnemy(EnemyArchetypeToken token, in LogicSpawnParams spawnParams)
        {
            if (!EnemyArchetypeCollector.TryGetInstance(token, out var archetype))
            {
                ArchLog.LogError($"{nameof(EnemyArchetypeToken)} 不存在此token");
                return Arch.Core.Entity.Null;
            }

            bool enablePhysics = spawnParams.EnablePhysics && archetype.EnablePhysics;
            PhysicsProbeConfig probeConfig = archetype.GetPhysicsProbeConfig();
            var entity = CreateEnemyEntity(enablePhysics);
            var ctx = new LogicEntityBuildContext(world, entity, spawnParams);
            archetype.InitializeEntity(in ctx, token, enablePhysics, archetype.EnableCollision, probeConfig);

            object viewKey = archetype.GetViewKey();
            GameObject view = viewPool?.Rent(viewKey, spawnParams);
            if (view != null)
            {
                entity.Set(new ViewComponent { gameObject = view });
                view.transform.SetPositionAndRotation(spawnParams.Position, spawnParams.Rotation);
            }

            archetype.Configure(in ctx);

            entityHandleTable.Allocate(entity);
            EnemyArchetypeCollector.TryReturnInstance(archetype);
            return entity;
        }

        internal void Destroy(Arch.Core.Entity entity)
        {
            if (entity == Arch.Core.Entity.Null || !world.IsAlive(entity))
                return;

            if (entity.Has<ViewComponent>())
            {
                var view = entity.Get<ViewComponent>().gameObject;
                viewPool?.Return(view);
            }
            
            entityHandleTable.Release(entity);
            
            world.Destroy(entity);
        }

        internal void DestroyBuffer(NetEntityToken token)
        {
            if (!entityHandleTable.TryGetEntity(token, out var entity))
                return;
            destroyBuffer.Add(token);
        }

        private Arch.Core.Entity CreateInternal<TToken, TArchetype, TTag>(
            TToken token,
            in LogicSpawnParams spawnParams,
            TryGetArchetype<TToken, TArchetype> tryGet,
            Func<TArchetype, bool> tryReturn)
            where TArchetype : LogicEntityArchetype
            where TTag : struct, IComponent
        {
            if (!tryGet(token, out var archetype))
            {
                ArchLog.LogError($"{typeof(TToken).Name} 无效：{token}");
                return Arch.Core.Entity.Null;
            }

            var entity = world.Create(new PositionComponent { Value = spawnParams.Position },
                                      new RotationComponent { Value = spawnParams.Rotation },
                                      default(TTag),
                                      default(NetEntityTokenComponent));

            bool enablePhysics = spawnParams.EnablePhysics && archetype.EnablePhysics;
            if (enablePhysics)
            {
                var probe = archetype.GetPhysicsProbeConfig();
                PhysicsEntityBootstrap.EnsurePhysicsComponents(entity, probe, enableCollision: archetype.EnableCollision);
            }

            object viewKey = archetype.GetViewKey();
            GameObject view = viewPool?.Rent(viewKey, spawnParams);
            if (view != null)
            {
                entity.Set(new ViewComponent { gameObject = view });
                view.transform.SetPositionAndRotation(spawnParams.Position, spawnParams.Rotation);
            }

            var ctx = new LogicEntityBuildContext(world, entity, spawnParams);
            archetype.Configure(in ctx);

            entityHandleTable.Allocate(entity);

            tryReturn(archetype);
            return entity;
        }

        private Arch.Core.Entity CreateEnemyEntity(bool enablePhysics)
        {
            var signature = enablePhysics ? EnemyCreateSignatureWithPhysics : EnemyCreateSignature;
            return world.Create(signature);
        }

        #region 网络消息流：服务器创建 & 客户端同步

        private async LBTask OnLocalCreateCommand(LocalCommend_CreateEntity value)
        {
            if (!NET_EVENTBUS.IsServer)
            {
                ArchLog.LogWarning("仅服务器可创建实体并广播。请求已忽略。");
                return;
            }

            if (!TryResolveToken(value.isBoss, value.bossToken, value.enemyToken, out var tokenId))
            {
                ArchLog.LogError($"CreateEntity 请求缺少有效 Token，原因：{value.reason}");
                return;
            }

            var spawn = new LogicSpawnParams(value.position, value.rotation, value.enablePhysics);
            CreateByTokenId(value.isBoss, tokenId, spawn, broadcast: true, NetEntityToken.None, out _);
        }

        private async LBTask OnLocalCreateBatchCommand(LocalCommend_CreateEntities value)
        {
            if (!NET_EVENTBUS.IsServer)
            {
                ArchLog.LogWarning("仅服务器可创建实体并广播。请求已忽略。");
                return;
            }

            if (value.items == null || value.items.Length == 0) return;

            var created = new List<STC_CreateEntityMessage>(value.items.Length);
            foreach (var item in value.items)
            {
                if (!TryResolveToken(item.isBoss, item.bossToken, item.enemyToken, out var tokenId))
                {
                    ArchLog.LogWarning($"批量创建跳过无效项，原因：{item.reason}");
                    continue;
                }

                var spawn = new LogicSpawnParams(item.position, item.rotation, item.enablePhysics);
                var entity = CreateByTokenId(item.isBoss, tokenId, spawn, broadcast: false, NetEntityToken.None, out var token);
                if (entity != Arch.Core.Entity.Null)
                {
                    created.Add(new STC_CreateEntityMessage
                    {
                        isBoss = item.isBoss,
                        tokenId = tokenId,
                        position = spawn.Position,
                        rotation = spawn.Rotation,
                        enablePhysics = spawn.EnablePhysics,
                        netToken = token
                    });
                }
            }

            if (created.Count > 0 && NET_EVENTBUS.IsServer)
            {
                NET_EVENTBUS.Broadcast(new STC_CreateEntitiesMessage { items = created.ToArray() });
            }
        }

        private async LBTask OnLocalDestroyCommand(LocalCommend_DestroyEntity value)
        {
            if (!NET_EVENTBUS.IsServer)
            {
                ArchLog.LogWarning("仅服务器可销毁实体并广播。请求已忽略。");
                return;
            }

            if (value.entity == Arch.Core.Entity.Null || !world.IsAlive(value.entity))
                return;

            if (entityHandleTable.TryGetToken(value.entity, out var token))
            {
                destroyBuffer.Add(token);
            }

            Destroy(value.entity);
        }

        private async LBTask OnLocalDestroyBatchCommand(LocalCommend_DestroyEntities value)
        {
            if (!NET_EVENTBUS.IsServer)
            {
                ArchLog.LogWarning("仅服务器可销毁实体并广播。请求已忽略。");
                return;
            }

            if (value.entities == null || value.entities.Length == 0) return;

            foreach (var e in value.entities)
            {
                if (e == Arch.Core.Entity.Null || !world.IsAlive(e)) continue;

                if (entityHandleTable.TryGetToken(e, out var t))
                {
                    destroyBuffer.Add(t);
                }

                Destroy(e);
            }
        }

        private async LBTask OnLocalFlushDestroyBuffer(LocalCommend_FlushDestroyBuffer value)
        {
            FlushDestroyBuffer();
        }

        private async LBTask OnServerCreateEntityEvent(LocalCRS_CreateEntityEvent value)
        {
            // 客户端接收服务器广播，直接本地创建，不再转发
            var spawn = new LogicSpawnParams(value.position, value.rotation, value.enablePhysics);
            CreateByTokenId(value.isBoss, value.tokenId, spawn, broadcast: false, value.netToken, out _);
        }

        private async LBTask OnServerCreateEntitiesEvent(LocalCRS_CreateEntitiesEvent value)
        {
            if (value.items == null) return;
            foreach (var item in value.items)
            {
                var spawn = new LogicSpawnParams(item.position, item.rotation, item.enablePhysics);
                CreateByTokenId(item.isBoss, item.tokenId, spawn, broadcast: false, item.netToken, out _);
            }
        }

        private async LBTask OnServerDestroyEntityEvent(LocalCRS_DestroyEntityEvent value)
        {
            if (entityHandleTable.TryGetEntity(value.netToken, out var entity))
            {
                Destroy(entity);
            }
        }

        private async LBTask OnServerDestroyEntitiesEvent(LocalCRS_DestroyEntitiesEvent value)
        {
            if (value.tokens == null) return;
            foreach (var token in value.tokens)
            {
                if (entityHandleTable.TryGetEntity(token, out var entity))
                {
                    Destroy(entity);
                }
            }
        }

        private async LBTask OnServerEntityWorldStateSync(LocalCRS_EntityWorldStateSyncEvent value)
        {
            ImportState(in value.state);
        }

        /// <summary>
        /// 由外部调用以发送当前已缓存的销毁命令（仅服务器有效）。
        /// </summary>
        public void FlushDestroyBuffer()
        {
            if (!NET_EVENTBUS.IsServer) return;
            if (destroyBuffer.Count == 0) return;

            NET_EVENTBUS.Broadcast(new STC_DestroyEntitiesMessage
            {
                tokens = destroyBuffer.ToArray()
            });

            destroyBuffer.Clear();
        }

        public bool TryGetEntity(NetEntityToken token, out Arch.Core.Entity entity)
        {
           return  entityHandleTable.TryGetEntity(token, out entity);
        }

        public bool TryGetToken(Arch.Core.Entity entity, out NetEntityToken token)
        {
            if (entity != Arch.Core.Entity.Null && entity.Has<NetEntityTokenComponent>())
            {
                token = entity.Get<NetEntityTokenComponent>().Token;
                if (token.IsValid)
                {
                    return true;
                }
            }

            return entityHandleTable.TryGetToken(entity, out token);
        }

        public bool HasPendingDestroy => destroyBuffer.Count > 0;

        /// <summary>导出当前世界快照。</summary>
        public EntitiesWorldState BuildWorldStateSnapshot()
        {
            var state = new EntitiesWorldState();
            ExportState(ref state);
            return state;
        }

        /// <summary>服务器广播一次全量实体快照。</summary>
        public void BroadcastWorldStateSnapshot()
        {
            if (!NET_EVENTBUS.IsServer) return;
            var state = BuildWorldStateSnapshot();
            NET_EVENTBUS.Broadcast(new STC_EntityWorldStateSyncMessage
            {
                schemaVersion = state.SchemaVersion,
                payload = state.Payload
            });
        }

        private Arch.Core.Entity CreateByTokenId(
            bool isBoss,
            ulong tokenId,
            in LogicSpawnParams spawn,
            bool broadcast,
            NetEntityToken providedNetToken,
            out NetEntityToken resolvedToken)
        {
            resolvedToken = NetEntityToken.None;
            if (tokenId == 0)
            {
                ArchLog.LogError("NetEntityToken 无效，无法创建实体。");
                return Arch.Core.Entity.Null;
            }

            Arch.Core.Entity entity = isBoss
                ? CreateBoss(new BossArchetypeToken(tokenId), spawn)
                : CreateEnemy(new EnemyArchetypeToken(tokenId), spawn);

            if (entity != Arch.Core.Entity.Null)
            {
                ulong actorArchetypeTokenId = tokenId;
                if (entity.Has<ArchetypeInfoComponent>())
                {
                    var existingInfo = entity.Get<ArchetypeInfoComponent>();
                    if (existingInfo.ActorArchetypeTokenId != 0)
                    {
                        actorArchetypeTokenId = existingInfo.ActorArchetypeTokenId;
                    }
                }

                var archetypeInfo = new ArchetypeInfoComponent
                {
                    IsBoss = isBoss,
                    ArchetypeTokenId = tokenId,
                    ActorArchetypeTokenId = actorArchetypeTokenId,
                    EnablePhysicsAtSpawn = spawn.EnablePhysics
                };
                entity.Set(archetypeInfo);
            }

            if (broadcast && NET_EVENTBUS.IsServer && entity != Arch.Core.Entity.Null)
            {
                resolvedToken = entityHandleTable.Allocate(entity);
                NET_EVENTBUS.Broadcast(new STC_CreateEntityMessage
                {
                    isBoss = isBoss,
                    tokenId = tokenId,
                    position = spawn.Position,
                    rotation = spawn.Rotation,
                    enablePhysics = spawn.EnablePhysics,
                    netToken = resolvedToken
                });
            }

            if (!broadcast && providedNetToken.IsValid && entity != Arch.Core.Entity.Null)
            {
                entityHandleTable.Register(providedNetToken, entity);
                resolvedToken = providedNetToken;
            }
            else if (resolvedToken == NetEntityToken.None && entity != Arch.Core.Entity.Null)
            {
                resolvedToken = entityHandleTable.Allocate(entity);
            }

            if (entity != Arch.Core.Entity.Null && resolvedToken.IsValid)
            {
                WriteNetTokenComponent(entity, resolvedToken);
            }

            return entity;
        }

        private static void WriteNetTokenComponent(Arch.Core.Entity entity, NetEntityToken token)
        {
            var component = new NetEntityTokenComponent
            {
                Token = token
            };

            if (entity.Has<NetEntityTokenComponent>())
            {
                entity.Set(component);
            }
            else
            {
                entity.Add(component);
            }
        }

        private static bool TryResolveToken(bool isBoss, BossArchetypeToken bossToken, EnemyArchetypeToken enemyToken, out ulong tokenId)
        {
            if (isBoss && bossToken.IsValid)
            {
                tokenId = bossToken.Value;
                return true;
            }

            if (!isBoss && enemyToken.IsValid)
            {
                tokenId = enemyToken.Value;
                return true;
            }

            tokenId = 0;
            return false;
        }

        #endregion

        #region IWorldState

        public void ExportState(ref EntitiesWorldState stateSyncEvent)
        {
            var snapshots = new List<EntitySnapshot>();
            foreach (var pair in entityHandleTable.Enumerate())
            {
                var token = pair.token;
                var entity = pair.entity;
                if (entity == Arch.Core.Entity.Null || !world.IsAlive(entity))
                    continue;
                if (!entity.Has<ArchetypeInfoComponent>())
                    continue;

                var info = entity.Get<ArchetypeInfoComponent>();
                var snap = new EntitySnapshot
                {
                    IsBoss = info.IsBoss,
                    ArchetypeTokenId = info.ArchetypeTokenId,
                    EnablePhysics = info.EnablePhysicsAtSpawn,
                    Position = entity.Has<PositionComponent>() ? entity.Get<PositionComponent>().Value : UnityEngine.Vector3.zero,
                    Rotation = entity.Has<RotationComponent>() ? entity.Get<RotationComponent>().Value : UnityEngine.Quaternion.identity,
                    NetToken = token,
                    Components = new List<ComponentSnapshotRegistry.ComponentSnapshot>()
                };

                ComponentSnapshotRegistry.Collect(entity, snap.Components);
                snapshots.Add(snap);
            }

            stateSyncEvent.SchemaVersion = EntitySnapshotSerializer.SchemaVersion;
            stateSyncEvent.Payload = EntitySnapshotSerializer.Serialize(snapshots);
        }

        public void ImportState(in EntitiesWorldState stateSyncEvent)
        {
            if (stateSyncEvent.Payload == null || stateSyncEvent.Payload.Length == 0)
                return;

            var snapshots = EntitySnapshotSerializer.Deserialize(stateSyncEvent.Payload);
            foreach (var snap in snapshots)
            {
                var spawn = new LogicSpawnParams(snap.Position, snap.Rotation, snap.EnablePhysics);
                var entity = CreateByTokenId(snap.IsBoss, snap.ArchetypeTokenId, spawn, broadcast: false, snap.NetToken, out _);
                if (entity == Arch.Core.Entity.Null) continue;

                ComponentSnapshotRegistry.Apply(entity, snap.Components);
            }
        }

        #endregion

    }
}
