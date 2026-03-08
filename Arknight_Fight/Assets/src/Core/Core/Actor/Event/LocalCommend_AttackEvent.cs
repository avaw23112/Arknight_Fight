using System;

namespace Core.Core.Actor.Event
{
    public struct LocalCommend_AttackEvent
    {
        public ActorTargetRef Target;

        [Obsolete("Use Target(EntityToken) instead of direct Entity.")]
        public Arch.Core.Entity Entity;

        public HitInfo HitInfo;
    }
}
