using Core.Core.Attack.Common;
using Mirror;

namespace Core.Net.NetEvent.ServerMessage
{
    public struct STC_AttackHitMessage : NetworkMessage
    {
        public AttackHitCommand command;
    }

    public struct STC_AttackHitBatchMessage : NetworkMessage
    {
        public AttackHitBatchCommand batch;
    }
}
