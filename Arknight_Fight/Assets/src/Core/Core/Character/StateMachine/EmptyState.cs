using System;
using Core.Core.Tool;

namespace Core.Core.StateMachine
{
    /// <summary>
    /// 空状态的进入事件可被注入，保证灵活性.该状态只在刚初始化完毕的角色上存在
    /// </summary>
    [StateMachine]
    public class EmptyCharacterState : CharacterStateMachine
    {
        public Action OnEnterAction;
        public Action OnExitAction;
        public Action OnUpdateAction;
        
        public override void OnUpdate()
        {
            OnUpdateAction?.Invoke();
        }

        public override void OnEnter()
        {
            OnEnterAction?.Invoke();
        }

        public override void OnExit()
        {
            OnExitAction?.Invoke();
        }
    }
}