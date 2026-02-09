using Core.Core.StateMachine.Collector;
using Mirror;

namespace Core.Net.NetEvent.ServerMessage
{
    public struct STC_ChangeCharacterStateMessage : NetworkMessage
    {
        public NetworkIdentifyToken Identity;
        public StateMachineToken Token;
    }
    
    public struct STC_ChangeEquipStateMessage : NetworkMessage
    { 
        public NetworkIdentifyToken Identity;
        public StateMachineToken Token;
    }
}