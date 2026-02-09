using Core.Core.StateMachine.Collector;
using Mirror;

namespace Core.Net.Event.NetEvent.ClientMessage
{
    public struct CTS_ChangeCharacterStateMessage : NetworkMessage
    {
        public StateMachineToken token;
    }
    public struct CTS_ChangeEquipStateMessage : NetworkMessage
    { 
        public StateMachineToken token;
    }
}