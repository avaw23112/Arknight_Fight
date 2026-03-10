using Arch;
using Core.Core.Actor.CommendPipeline.Payload;
using Core.Core.Entity.Enemy.Component;
using Tools.CommendPipeline.CommendPipeline;

namespace Core.Core.Actor
{
    internal sealed class ActorAttackApplyCommendPipeline : CommendPipeline<ActorAttackPayload>
    {
        protected override void Run(ActorAttackPayload value, Arch.Core.Entity entity)
        {
            if (!entity.Has<EnemyHitInboxComponent>())
            {
                return;
            }

            ref EnemyHitInboxComponent inbox = ref entity.Get<EnemyHitInboxComponent>();
            inbox.HasHit = true;
            inbox.Hit = new CmdApplyHit
            {
                Source = value.source,
                Damage = value.hitInfo.Damage,
                PoiseDamage = value.hitInfo.PoiseDamage,
                IsCritical = value.hitInfo.IsCritical,
                InterruptLevel = value.interruptLevel,
                Force = value.force,
                HitPoint = value.hitPoint,
                Flags = value.flags
            };
        }
    }
}
