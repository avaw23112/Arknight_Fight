using Core.Core.Attack.Common;
using Mirror;

namespace Core.Net.Event.NetEvent.ClientMessage
{
    public struct CTS_AttackHitMessage : NetworkMessage
    {
        public AttackHitCommand command;
    }

    public struct CTS_AttackHitBatchMessage : NetworkMessage
    {
        public AttackHitBatchCommand batch;
    }
}
