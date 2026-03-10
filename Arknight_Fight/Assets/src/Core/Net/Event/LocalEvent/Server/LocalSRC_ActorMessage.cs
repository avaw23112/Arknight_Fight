using UnityEngine;
using Core.Core.Actor.Event;

namespace Core.Net.NetEvent.ClientEvent
{
    public struct LocalSRC_ActorAttackMessage
    {
        public NetworkIdentifyToken identifyToken;
        public ActorSourceRef source;
        public ActorTargetRef target;
        public HitInfo hitInfo;
        public byte interruptLevel;
        public Vector3 force;
        public Vector3 hitPoint;
        public uint flags;
    }
}
