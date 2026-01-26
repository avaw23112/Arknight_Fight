namespace Core.Core.StateMachine
{
    public interface ICharacterEvent :ICharacterAttackEvent,ICharacterInteractiveEvent,ICharacterMoveEvent,ICharacterSkillEvent,ICharacterUIEvent
    {
        
    }
}