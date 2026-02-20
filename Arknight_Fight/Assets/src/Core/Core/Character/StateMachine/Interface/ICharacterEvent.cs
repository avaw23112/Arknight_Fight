namespace Core.Core.StateMachine
{
    public interface ICharacterEvent :ICharacterAttackEvent,ICharacterMoveEvent,ICharacterSkillEvent,ICharacterInteractiveEvent,ICharacterUIEvent
    {
        
    }
}