using Core.Core.Actor.Event;

namespace Core.Net.NetEvent.ClientEvent
{
    public struct LocalSRC_ActorAttackMessage
    {
        public NetworkIdentifyToken identifyToken;
        public ActorTargetRef target;
        public HitInfo hitInfo;
    }
}
