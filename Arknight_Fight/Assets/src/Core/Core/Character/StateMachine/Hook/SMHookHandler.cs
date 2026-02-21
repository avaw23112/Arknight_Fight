using Core.Core.StateMachine.StateMachineShell;

namespace Core.Core.StateMachine.Hook
{
    public interface ISMHookHandler
    {
        
    }

    public class CharacterSMHookHandler : ISMHookHandler
    {
        public StateMachineHook<float, float> OnMove;
    }

    public class EquipSMHookHandler : ISMHookHandler
    {
        
    }
}