using System;
using UnityEngine;

namespace Core.Core.StateMachine
{
    public abstract class CharacterStateMachine:StateMachine,IDisposable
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