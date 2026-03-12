using Core.Core.Entity.Component;
using UnityEngine;

namespace Core.Core.StateMachine
{
    public abstract class StateMachine : IStateMachine
    {
        public virtual CombatState CombatState => CombatState.None;
        public virtual MotionState MotionState => MotionState.None;
        
        public abstract void OnEnter_Local();
        public abstract void OnUpdate_Local();
        public abstract void OnExit_Local();
        public abstract void OnEnter_Net();
        public abstract void OnUpdate_Net();
        public abstract void OnExit_Net();
    }
}
