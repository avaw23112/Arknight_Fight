namespace Core.Core.StateMachine
{
    public abstract class StateMachine : IStateMachine
    {
        public abstract void OnUpdate();

        public abstract void OnEnter();

        public abstract void OnExit();
    }
}