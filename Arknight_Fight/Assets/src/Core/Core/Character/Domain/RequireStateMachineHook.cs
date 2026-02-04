using System;

namespace Core.Core.StateMachine
{
    public abstract class RequireStateMachineHook
    {
        public StateMachineShell.StateMachineShell StateMachineShell { get; set; }
        protected abstract void OnInit();
        protected abstract void OnDispose();
    }
}