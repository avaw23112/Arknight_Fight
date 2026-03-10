using Core.Core.Actor.Event;
using Core.Core.Attack;
using Mirror;

namespace Core.Net.Event.NetEvent.ClientMessage
{
    public struct CTS_ActorAttackMessage : NetworkMessage
    {
        public NetEntityToken targetToken;
        public HitInfo hitInfo;
    }
}
