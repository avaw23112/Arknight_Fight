using UnityEngine;
using Core.Core.Actor.Event;

namespace Core.Net.Event.LocalEvent.Server
{
    public struct LocalCRS_ActorAttackMessage
    {
        public ActorSourceRef source;
        public ActorTargetRef target;
        public HitInfo hitInfo;
        public byte interruptLevel;
        public Vector3 force;
        public Vector3 hitPoint;
        public uint flags;
    }
}
