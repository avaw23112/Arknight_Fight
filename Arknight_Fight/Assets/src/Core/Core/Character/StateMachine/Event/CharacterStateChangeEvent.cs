using Core.Core.StateMachine.Collector;
using Mirror;

namespace Core.Core.StateMachine.Event
{
    public struct LocalCharacterStateChangeEvent
    {
        public StateMachineToken Token;
        //public NetworkIdentity Identity;
    }

    public struct NetCharacterStateChangeEvent
    {
        public StateMachineToken Token;
        //public NetworkIdentity Identity;
    }
}