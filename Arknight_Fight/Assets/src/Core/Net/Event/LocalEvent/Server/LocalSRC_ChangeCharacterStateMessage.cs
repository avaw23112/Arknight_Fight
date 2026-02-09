using Core.Core.StateMachine.Collector;

namespace Core.Net.NetEvent.ClientEvent
{
    public struct LocalSRC_ChangeCharacterStateMessage
    {
        public NetworkIdentifyToken identifyToken;
        public StateMachineToken stateMachineToken;
    }

    public struct LocalSRC_ChangeEquipStateMessage
    {
        public NetworkIdentifyToken identifyToken;
        public StateMachineToken stateMachineToken;
    }
}