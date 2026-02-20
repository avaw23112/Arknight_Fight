namespace Core.Core.StateMachine
{
    public interface IStateMachine
    {
        public void OnUpdate_Local();
        public void OnUpdate_Net();

        public void OnEnter_Local();
        public void OnEnter_Net();
        public void OnExit_Local();
        public void OnExit_Net();

    }
}