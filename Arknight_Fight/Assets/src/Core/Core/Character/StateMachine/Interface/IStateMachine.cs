namespace Core.Core.StateMachine
{
    public interface IStateMachine
    {
        void OnUpdate();

        void OnEnter();

        void OnExit();

    }
}