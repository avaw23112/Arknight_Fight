using Core.Core.Actor.Event;
using Core.Core.Attack;
using Mirror;

namespace Core.Net.NetEvent.ServerMessage
{
    public struct STC_ActorAttackMessage : NetworkMessage
    {
        public ActorSourceRef source;
        public NetEntityToken targetToken;
        public HitInfo hitInfo;
        public byte interruptLevel;
        public UnityEngine.Vector3 force;
        public UnityEngine.Vector3 hitPoint;
        public uint flags;
    }
}
