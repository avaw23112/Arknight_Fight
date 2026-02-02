using System;
using Arch.Tools;
using Core.Core.Event;
using Core.Core.StateMachine;
using Core.Core.StateMachine.Collector;
using Core.Core.StateMachine.Event;
using Core.Entity;
using LayerBase.Core.Event;
using LayerBase.DI;

namespace Core.Core.Manager
{
    public class CharacterStateManager
    {
        CharacterManager characterManager;
        IService layerContainer;
        
        public CharacterStateManager(CharacterManager characterManager, IService layerContainer)
        {
            this.characterManager = characterManager;
            this.layerContainer = layerContainer;
            layerContainer.Subscribe<NetCharacterStateChangeEvent>(OnCharacterStateChangeEvent);
            layerContainer.Subscribe<LocalCommend_ChangeCharacterState>(OnLocalCharacterStateChangeEvent);
        }



        /// <summary>
        /// 状态切换方法
        /// </summary>
        /// <param name="character"></param>
        /// <param name="targetState"></param>
        /// <exception cref="Exception"></exception>
        public void ChangeState(Character character,CharacterStateMachine targetState)
        {
            character.StateMachine.OnExit();
            if (!StateMachineRegistrar.TryReturnInstance(character.StateMachine))
            {
                throw new Exception($"未注册的状态机类型 {character.StateMachine.GetType().Name}");
            }
            
            if (character == characterManager.LocalCharacter)
            {
                layerContainer.PostDrop(new LocalManager_CharacterStateChangeEvent()
                {
                    Token = StateMachineRegistrar.GetTokenByInstance(targetState),
                });
            }
            character.StateMachine = targetState;
            character.StateMachine.Character = character;
            
            character.StateMachine.OnEnter();
        }

        public void ChangeState(Character character, StateMachineToken token)
        {
            character.StateMachine.OnExit();
            
            if (!StateMachineRegistrar.TryReturnInstance(character.StateMachine))
            {
                throw new Exception($"未注册的状态机类型 {character.StateMachine.GetType().Name}");
            }
            
            if (!StateMachineRegistrar.TryGetInstance(token, out var stateMachine))
            {
                throw new Exception($"未注册的状态机类型 {token}");
            }
            
            if (character == characterManager.LocalCharacter)
            {
                layerContainer.PostDrop(new LocalManager_CharacterStateChangeEvent()
                {
                    Token = token,
                });
            }
            
            if (stateMachine is not CharacterStateMachine characterState)
            {
                throw new Exception($"注册了错误的状态机类型 {stateMachine.GetType().Name}");
            }
            character.StateMachine = characterState;
            character.StateMachine.Character = character;
            
            character.StateMachine.OnEnter();
        }
        public void ChangeState<T>(Character character) where T : CharacterStateMachine
        {
            character.StateMachine.OnExit();
            
            if (!StateMachineRegistrar.TryReturnInstance(character.StateMachine))
            {
                throw new Exception($"未注册的状态机类型 {character.StateMachine.GetType().Name}");
            }
            
            var  token = StateMachineRegistrar.GetToken<T>();
            if (!StateMachineRegistrar.TryGetInstance(token, out var stateMachine))
            {
                throw new Exception($"未注册的状态机类型 {typeof(T).Name}");
            }
            
            if (character == characterManager.LocalCharacter)
            {
                layerContainer.PostDrop(new LocalManager_CharacterStateChangeEvent()
                {
                    Token = token,
                });
            }
            
            if (stateMachine is not CharacterStateMachine characterState)
            {
                throw new Exception($"注册了错误的状态机类型 {stateMachine.GetType().Name}");
            }
            character.StateMachine = characterState;
            character.StateMachine.Character = character;
            
            character.StateMachine.OnEnter();
        }
        
        /// <summary>
        /// 来自本地的状态转化命令
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        private EventHandledState OnLocalCharacterStateChangeEvent(in LocalCommend_ChangeCharacterState value)
        {
            ChangeState(value.character, value.changeToStateToken);
            return EventHandledState.Handled;
        }
        
        /// <summary>
        /// 收到来自网络的状态切换请求
        /// </summary>
        /// <param name="eventData"></param>
        /// <returns></returns>
        public EventHandledState OnCharacterStateChangeEvent(in NetCharacterStateChangeEvent eventData)
        {
            //获取对应的状态
            if (!StateMachineRegistrar.TryGetInstance(eventData.Token, out var stateMachine))
            {
                throw new Exception($"未注册的状态机类型 {eventData.Token}");
            }
            if (stateMachine is not CharacterStateMachine characterStateMachine)
            {
                throw new Exception($"注册了错误的状态机类型 {eventData.Token} : {stateMachine.GetType().Name}");
            }
            
            //获取对应的角色
            var character = characterManager.GetOtherCharacter(eventData.Identity);
            if (character == null)
            {
                ArchLog.LogError("无效角色！");
                return EventHandledState.Handled;
            }
            
            //直接切换状态,不校验
            ChangeState(character,characterStateMachine);
            return EventHandledState.Handled;
        }
    }
}