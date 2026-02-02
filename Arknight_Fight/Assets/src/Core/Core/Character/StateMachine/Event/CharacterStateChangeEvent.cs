using Core.Core.StateMachine.Collector;
using Core.Net;
using Mirror;

namespace Core.Core.StateMachine.Event
{
    public struct LocalManager_CharacterStateChangeEvent
    {
        public StateMachineToken Token;
        public NetworkIdentifyToken Identity;
    }

    public struct LocalCommend_NetCharacterStateChangeEvent
    {
        public StateMachineToken Token;
        public NetworkIdentifyToken Identity;
    }
}