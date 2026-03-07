namespace Core.Core.StateMachine.Combat
{
    public abstract class CombatPrepareIdleStateMachineBase : CombatPrepareStateMachineBase
    {
        protected override bool LoopAnimation => true;
        protected override bool AllowStayAfterPrepareEnd => true;
    }
}
