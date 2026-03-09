using Arch.Tools;
using Core.Core.Actor.Event;
using Core.Core.Actor.Manager;
using Core.Core.Attack;
using Core.Core.Entity;
using Core.Net.Event.LocalEvent.Server;
using Core.Net.Event.NetEvent.ClientMessage;
using Core.Net.NetEvent.ClientEvent;
using Core.Net.NetEvent.ServerMessage;
using Core.Net.NetEventBus;
using LayerBase.Core.Event;
using LayerBase.DI;
using LayerBase.DI.Options;
using LayerBase.Layers;
using Layers;
using Mirror;
using Tools.CommendPipeline.CommendDispatcher;

namespace Core.Core.Actor
{
    /// <summary>
    /// Unified entry for local actor commands and network replication.
    /// </summary>
    [OwnerLayer(typeof(CoreLayer))]
    public class ActorService : IService, IUpdate
    {
        private ActorManager actorManager;
        private EntityManager entityManager;
        private CommendDispatcherManager commendDispatcherManager;

        public void ConfigureServices(IServiceCollection services)
        {
            actorManager = new ActorManager();
            commendDispatcherManager = new CommendDispatcherManager(this);

            this.Subscribe<LocalCommend_AttackEvent>(OnLocalAttackCommand);
            this.Subscribe<LocalSRC_ActorAttackMessage>(OnServerReceiveClientAttack);
            this.Subscribe<LocalCRS_ActorAttackMessage>(OnClientReceiveServerAttack);
        }

        public void Update()
        {
            actorManager.Update();
            commendDispatcherManager.Update();
        }

        private void EnsureDependencies()
        {
            entityManager ??= this.GetService<EntityManager>();
        }

        /// <summary>
        /// External systems only post LocalCommend_AttackEvent.
        /// Service decides local execution or network forwarding.
        /// </summary>
        private EventHandledState OnLocalAttackCommand(in LocalCommend_AttackEvent value)
        {
            EnsureDependencies();
            if (entityManager == null)
            {
                ArchLog.LogError("ActorService.OnLocalAttackCommand: EntityManager not ready");
                return EventHandledState.Handled;
            }

            NetEntityToken targetToken = value.Target.EntityToken;
            Arch.Core.Entity localFallbackTarget = Arch.Core.Entity.Null;

            if (!targetToken.IsValid && value.Entity != Arch.Core.Entity.Null)
            {
                if (!entityManager.TryGetToken(value.Entity, out targetToken))
                {
                    localFallbackTarget = value.Entity;
                }
            }

            bool canNetworkDispatch = targetToken.IsValid;

            // Pure client: send request to server and wait for STC replay.
            if (NET_EVENTBUS.IsClient)
            {
                if (canNetworkDispatch)
                {
                    NET_EVENTBUS.SendToServer(new CTS_ActorAttackMessage
                    {
                        targetToken = targetToken,
                        hitInfo = value.HitInfo
                    });
                }
                else
                {
                    ArchLog.LogWarning("ActorService.OnLocalAttackCommand: target is not network-addressable, skip client dispatch.");
                }

                return EventHandledState.Handled;
            }

            // Offline / Host / Dedicated Server: execute locally first.
            if (canNetworkDispatch)
            {
                actorManager.TryApplyNetworkAttack(targetToken, value.HitInfo, entityManager);
            }
            else if (localFallbackTarget != Arch.Core.Entity.Null)
            {
                actorManager.TryApplyAttack(localFallbackTarget, value.HitInfo);
            }
            else
            {
                ArchLog.LogWarning("ActorService.OnLocalAttackCommand: invalid target.");
                return EventHandledState.Handled;
            }

            // Broadcast to clients when acting as server.
            if (NetworkServer.active && canNetworkDispatch)
            {
                NET_EVENTBUS.Broadcast(new STC_ActorAttackMessage
                {
                    targetToken = targetToken,
                    hitInfo = value.HitInfo
                });
            }

            return EventHandledState.Handled;
        }

        /// <summary>
        /// Server receives attack from client.
        /// </summary>
        private EventHandledState OnServerReceiveClientAttack(in LocalSRC_ActorAttackMessage value)
        {
            EnsureDependencies();
            if (entityManager == null || !NetworkServer.active)
            {
                return EventHandledState.Handled;
            }

            if (!actorManager.TryApplyNetworkAttack(value.target.EntityToken, value.hitInfo, entityManager))
            {
                return EventHandledState.Handled;
            }

            NET_EVENTBUS.Broadcast(new STC_ActorAttackMessage
            {
                targetToken = value.target.EntityToken,
                hitInfo = value.hitInfo
            });

            return EventHandledState.Handled;
        }

        /// <summary>
        /// Client receives server replay and applies it.
        /// </summary>
        private EventHandledState OnClientReceiveServerAttack(in LocalCRS_ActorAttackMessage value)
        {
            EnsureDependencies();
            if (entityManager == null)
            {
                return EventHandledState.Handled;
            }

            actorManager.TryApplyNetworkAttack(value.target.EntityToken, value.hitInfo, entityManager);
            return EventHandledState.Handled;
        }
    }
}
