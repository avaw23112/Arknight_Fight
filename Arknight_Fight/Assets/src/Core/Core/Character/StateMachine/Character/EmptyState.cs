using System;
using Arch.Tools;
using Core.Core.Tool;
using UnityEngine.Scripting;

namespace Core.Core.StateMachine
{
    /// <summary>
    /// 空状态的进入事件可被注入，保证灵活性.该状态只在刚初始化完毕的角色上存在
    /// </summary>
    [StateMachine]
    [Preserve]
    public class EmptyCharacterState : CharacterStateMachine
    {
        public override void OnUpdate_Local()
        {
            ArchLog.LogDebug("Current is Empty State");
        }

        public override void OnUpdate_Net()
        {
            ArchLog.LogDebug("Current is Empty State");
        }

        public override void OnEnter_Local()
        {
            ArchLog.LogDebug("Current is Empty State");
        }

        public override void OnEnter_Net()
        {
            ArchLog.LogDebug("Current is Empty State");
        }

        public override void OnExit_Local()
        {
        }

        public override void OnExit_Net()
        {
        }
    }
}