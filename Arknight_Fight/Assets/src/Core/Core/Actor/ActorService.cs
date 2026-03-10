using Core.Core.Actor.CommendPipeline.Payload;
using Core.Core.Actor.Event;
using Core.Core.Entity;
using Core.Core.Manager;
using Core.Net;
using Core.Net.Event.LocalEvent.Server;
using Core.Net.NetEvent.ClientEvent;
using LayerBase.Core.Event;
using LayerBase.DI;
using LayerBase.DI.Options;
using LayerBase.Layers;
using Layers;
using Tools.CommendPipeline.Commend;
using Tools.CommendPipeline.CommendDispatcher;

namespace Core.Core.Actor
{
    /// <summary>
    /// Actor 业务统一入口：
    /// - 本地业务事件只负责转成业务命令；
    /// - 网络回放事件只负责转成网络回放命令；
    /// - 具体“本地分发/网络广播”交给 CommendDispatcher。
    /// </summary>
    [OwnerLayer(typeof(CoreLayer))]
    public class ActorService : IService, IUpdate
    {
        private EntityManager entityManager;
        private CharacterManager characterManager;
        private CommendDispatcherManager commendDispatcherManager;

        public void ConfigureServices(IServiceCollection services)
        {
            commendDispatcherManager = new CommendDispatcherManager(this);

            this.Subscribe<LocalCommend_AttackEvent>(OnLocalAttack);
            this.Subscribe<LocalSRC_ActorAttackMessage>(OnClientAttackMessage);
            this.Subscribe<LocalCRS_ActorAttackMessage>(OnServerAttackMessage);
        }

        public void Update()
        {
            EnsureDependencies();
            commendDispatcherManager.Update();
        }

        private void EnsureDependencies()
        {
            entityManager ??= this.GetService<EntityManager>();
            characterManager ??= this.GetService<CharacterManager>();
        }

        private EventHandledState OnLocalAttack(in LocalCommend_AttackEvent value)
        {
            EnsureDependencies();
            if (!TryResolveTarget(value.Target, value.Entity, out Arch.Core.Entity target))
            {
                return EventHandledState.Handled;
            }

            Arch.Core.Entity source = ResolveSourceEntity(value.SourceEntity, value.Source, NetworkIdentifyToken.None);
            this.PostDrop(new Commend<ActorAttackPayload>
            {
                entity = target,
                payload = new ActorAttackPayload
                {
                    source = source,
                    hitInfo = value.HitInfo,
                    interruptLevel = value.InterruptLevel,
                    force = value.Force,
                    hitPoint = value.HitPoint,
                    flags = value.Flags,
                    allowNetBroadcast = !value.SuppressNetBroadcast
                }
            });
            return EventHandledState.Handled;
        }

        private EventHandledState OnClientAttackMessage(in LocalSRC_ActorAttackMessage value)
        {
            EnsureDependencies();
            if (!TryResolveTarget(value.target, Arch.Core.Entity.Null, out Arch.Core.Entity target))
            {
                return EventHandledState.Handled;
            }

            Arch.Core.Entity source = ResolveSourceEntity(Arch.Core.Entity.Null, value.source, value.identifyToken);
            this.PostDrop(new Commend<ActorAttackPayload>
            {
                entity = target,
                payload = new ActorAttackPayload
                {
                    source = source,
                    hitInfo = value.hitInfo,
                    interruptLevel = value.interruptLevel,
                    force = value.force,
                    hitPoint = value.hitPoint,
                    flags = value.flags,
                    allowNetBroadcast = false
                }
            });
            return EventHandledState.Handled;
        }

        private EventHandledState OnServerAttackMessage(in LocalCRS_ActorAttackMessage value)
        {
            EnsureDependencies();
            if (!TryResolveTarget(value.target, Arch.Core.Entity.Null, out Arch.Core.Entity target))
            {
                return EventHandledState.Handled;
            }

            Arch.Core.Entity source = ResolveSourceEntity(Arch.Core.Entity.Null, value.source, NetworkIdentifyToken.None);
            this.PostDrop(new Commend<ActorAttackPayload>
            {
                entity = target,
                payload = new ActorAttackPayload
                {
                    source = source,
                    hitInfo = value.hitInfo,
                    interruptLevel = value.interruptLevel,
                    force = value.force,
                    hitPoint = value.hitPoint,
                    flags = value.flags,
                    allowNetBroadcast = false
                }
            });
            return EventHandledState.Handled;
        }

        private bool TryResolveTarget(in ActorTargetRef targetRef, Arch.Core.Entity directTarget, out Arch.Core.Entity target)
        {
            if (directTarget != Arch.Core.Entity.Null)
            {
                target = directTarget;
                return true;
            }

            if (entityManager != null &&
                targetRef.IsValid &&
                entityManager.TryGetEntity(targetRef.EntityToken, out target))
            {
                return true;
            }

            target = Arch.Core.Entity.Null;
            return false;
        }

        private Arch.Core.Entity ResolveSourceEntity(
            Arch.Core.Entity directSource,
            in ActorSourceRef sourceRef,
            NetworkIdentifyToken authoritativeCharacterToken)
        {
            if (directSource!= Arch.Core.Entity.Null)
            {
                return directSource;
            }

            if (characterManager != null &&
                authoritativeCharacterToken.IsValid &&
                characterManager.TryGetCharacterEntity(authoritativeCharacterToken, out Arch.Core.Entity authoritativeCharacter))
            {
                return authoritativeCharacter;
            }

            if (characterManager != null &&
                sourceRef.CharacterToken.IsValid &&
                characterManager.TryGetCharacterEntity(sourceRef.CharacterToken, out Arch.Core.Entity sourceCharacter))
            {
                return sourceCharacter;
            }

            if (entityManager != null &&
                sourceRef.EntityToken.IsValid &&
                entityManager.TryGetEntity(sourceRef.EntityToken, out Arch.Core.Entity sourceEntity))
            {
                return sourceEntity;
            }

            return Arch.Core.Entity.Null;
        }
    }
}
