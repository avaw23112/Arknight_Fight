using Core.Core.Actor.Event;
using Core.Core.Attack;
using Mirror;

namespace Core.Net.NetEvent.ServerMessage
{
    public struct STC_ActorAttackMessage : NetworkMessage
    {
        public NetEntityToken targetToken;
        public HitInfo hitInfo;
    }
}
