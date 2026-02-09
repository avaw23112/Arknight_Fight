using Core.Core.StateMachine.Collector;
using Core.Entity;

namespace Core.Core.Event
{
    public struct LocalCommend_ChangeCharacterState
    {
        public Character character;
        public StateMachineToken changeToStateToken;
    }

    public struct LocalCommend_ChangeEquipState
    {
        public Character character;
        public StateMachineToken changeToStateToken;
    }
}