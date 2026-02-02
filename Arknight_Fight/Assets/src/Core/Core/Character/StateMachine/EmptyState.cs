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
        public Action OnLocalEnterAction;
        public Action OnLocalExitAction;
        public Action OnLocalUpdateAction;
        public Action OnNetEnterAction;
        public Action OnNetExitAction;
        public Action OnNetUpdateAction;
        
        public override void OnUpdate_Local()
        {
            OnLocalUpdateAction?.Invoke();
        }

        public override void OnUpdate_Net()
        {
            OnNetUpdateAction?.Invoke();
        }

        public override void OnEnter_Local()
        {
            OnLocalEnterAction?.Invoke();
        }

        public override void OnEnter_Net()
        {
            OnNetEnterAction?.Invoke();
        }

        public override void OnExit_Local()
        {
            OnLocalExitAction?.Invoke();
        }

        public override void OnExit_Net()
        {
            OnNetExitAction?.Invoke();
        }
    }
}