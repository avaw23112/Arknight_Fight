using Core.Core.Actor.Event;

namespace Core.Net.Event.LocalEvent.Server
{
    public struct LocalCRS_ActorAttackMessage
    {
        public ActorTargetRef target;
        public HitInfo hitInfo;
    }
}
