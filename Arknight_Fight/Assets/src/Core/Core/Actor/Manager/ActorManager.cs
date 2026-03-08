using System.Collections.Concurrent;
using Arch.Core.Extensions;
using Arch.Tools;
using Core.Core.Actor.Event;
using Core.Core.Actor.Manager.Cache;
using Core.Core.Attack;
using Core.Core.Entity;
using LayerBase.DI.Options;

namespace Core.Core.Actor.Manager
{
    /// <summary>
    /// 只管理Actor命令的分类，以及对外提供命令消费入口
    /// </summary>
    public class ActorManager : IUpdate
    {
        private readonly ConcurrentDictionary<ActorArchetypeToken, Actor> actors = new ConcurrentDictionary<ActorArchetypeToken, Actor>();

        public bool TryApplyAttack(Arch.Core.Entity target, HitInfo hitInfo)
        {
            if (!TryResolveActorToken(target, out var token))
            {
                return false;
            }

            if (!actors.TryGetValue(token, out var actor))
            {
                if (ActorArchetypeCollector.TryGetInstance(token, out var instance))
                {
                    actor = new Actor(instance);
                    actors.TryAdd(token, actor);
                }
                else
                {
                    ArchLog.LogError("ActorManager.ApplyAttack: Actor not found");
                    return false;
                }
            }

            actor.Receive(new AttackCommend
            {
                HitInfo = hitInfo,
                Target = target
            });

            return true;
        }

        public bool TryApplyNetworkAttack(
            NetEntityToken targetToken,
            HitInfo hitInfo,
            EntityManager entityManager)
        {
            if (entityManager == null)
            {
                ArchLog.LogError("ActorManager.TryApplyNetworkAttack: EntityManager is null");
                return false;
            }

            if (!targetToken.IsValid)
            {
                return false;
            }

            if (!entityManager.TryGetEntity(targetToken, out var target))
            {
                ArchLog.LogWarning($"ActorManager.TryApplyNetworkAttack: target entity not found for token {targetToken}");
                return false;
            }

            return TryApplyAttack(target, hitInfo);
        }

        private bool TryResolveActorToken(Arch.Core.Entity target, out ActorArchetypeToken token)
        {
            token = ActorArchetypeToken.Invalid;
            if (target == Arch.Core.Entity.Null)
            {
                return false;
            }

            if (!target.Has<ArchetypeInfoComponent>())
            {
                ArchLog.LogWarning("ActorManager.TryResolveActorToken: target has no ArchetypeInfoComponent");
                return false;
            }

            var info = target.Get<ArchetypeInfoComponent>();
            if (info.ActorArchetypeTokenId == 0)
            {
                ArchLog.LogWarning("ActorManager.TryResolveActorToken: ActorArchetypeTokenId is invalid");
                return false;
            }

            token = new ActorArchetypeToken(info.ActorArchetypeTokenId);
            return true;
        }

        public void Update()
        {
            foreach (var actor in actors.Values)
            {
                actor.Update();
            }
        }
    }
}
