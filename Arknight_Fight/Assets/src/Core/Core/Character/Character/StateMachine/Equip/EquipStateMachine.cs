using System;

namespace Core.Core.StateMachine.Equip
{
    public abstract class EquipStateMachine:StateMachine,IDisposable
    {
        public StateMachineShell.StateMachineShell Shell { get; set; }
        
        /// <summary>
        /// 控制GC
        /// </summary>
        public void Dispose()
        {
            Shell = null;
        }
    }
}