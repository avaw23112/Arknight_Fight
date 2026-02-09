using Core.Core.StateMachine.Collector;

namespace Core.Net.Event.LocalEvent.Server
{
    public struct LocalCRS_ChangeCharacterStateMessage
    {
        public NetworkIdentifyToken Identity;
        public StateMachineToken Token;
    }

    public struct LocalCRS_ChangeEquipStateMessage
    {
        public NetworkIdentifyToken Identity;
        public StateMachineToken Token;
    }
}