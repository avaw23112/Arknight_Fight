using System;
using Arch.Tools;
using Core.Core.Event;
using Core.Core.StateMachine;
using Core.Core.StateMachine.Collector;
using Core.Core.StateMachine.Event;
using Core.Entity;
using Core.Net.Event.LocalEvent.Server;
using Core.Net.Event.NetEvent.ClientMessage;
using Core.Net.NetEvent.ClientEvent;
using Core.Net.NetEvent.ServerMessage;
using Core.Net.NetEventBus;
using LayerBase.Core.Event;
using LayerBase.DI;
using Mirror;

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
            layerContainer.Subscribe<LocalCommend_NetCharacterStateChangeEvent>(OnNetCharacterStateChangeEvent);
            layerContainer.Subscribe<LocalCommend_ChangeCharacterState>(OnLocalCharacterStateChangeEvent);
            layerContainer.Subscribe<LocalCTS_ChangeCharacterStateMessage>(OnSRCCharacterStateChangeMessage);
            layerContainer.Subscribe<LocalSTC_ChangeCharacterStateMessage>(OnCRSCharacterStateChangeMessage);
        }

        private EventHandledState OnCRSCharacterStateChangeMessage(in LocalSTC_ChangeCharacterStateMessage value)
        {
            var character = characterManager.GetOtherCharacter(value.Identity);
            if (character == null)
            {
                ArchLog.LogError("无效角色！");
                return EventHandledState.Handled;
            }
            ChangeState(character, value.Token);
            return EventHandledState.Handled;
        }

        private EventHandledState OnSRCCharacterStateChangeMessage(in LocalCTS_ChangeCharacterStateMessage value)
        {
            if (!NetworkServer.active)
            {
                return EventHandledState.Handled;
            }
            
            //改变本地角色的状态
            var character = characterManager.GetOtherCharacter(value.identifyToken);
            if (character == null)
            {
                ArchLog.LogError("无效角色！");
                return EventHandledState.Handled;
            }
            ChangeState(character, value.stateMachineToken);
            
            //对外广播该角色的状态变化
            NET_EVENTBUS.BroadcastExpect(new STC_ChangeCharacterStateMessage()
            {
                Identity = value.identifyToken,
                Token = value.stateMachineToken
            }, value.identifyToken);
            
            return EventHandledState.Handled;
        }

        /// <summary>
        /// 状态切换方法
        /// </summary>
        /// <param name="character"></param>
        /// <param name="targetState"></param>
        /// <exception cref="Exception"></exception>
        public void ChangeState(Character character,CharacterStateMachine targetState)
        {
            if (!StateMachineRegistrar.TryReturnInstance(character.StateMachine))
            {
                throw new Exception($"未注册的状态机类型 {character.StateMachine.GetType().Name}");
            }
            if (character.IsLocalCharacter)
            {
                character.StateMachine.OnExit_Local();
                var stateMachineToken = StateMachineRegistrar.GetTokenByInstance(targetState);
                //发送本地状态切换消息
                layerContainer.PostDrop(new LocalManager_CharacterStateChangeEvent()
                {
                    Token=stateMachineToken
                });
                
                //如果是Host就直接广播状态切换消息
                //如果是Client就只广播给Server
                NET_EVENTBUS.SendToServerOrBroadCast(new STC_ChangeCharacterStateMessage()
                {
                    Identity = character.Identify,
                    Token = stateMachineToken
                },new CTS_ChangeCharacterStateMessage()
                {
                    token = stateMachineToken
                });
                
                character.StateMachine = targetState;
                character.StateMachine.Character = character;
                character.StateMachine.OnEnter_Local();
            }
            else
            {
                character.StateMachine.OnEnter_Net();
                character.StateMachine = targetState;
                character.StateMachine.Character = character;
                character.StateMachine.OnEnter_Net();
            }
        }

        public void ChangeState(Character character, StateMachineToken token)
        {
            if (!StateMachineRegistrar.TryGetInstance(token, out var stateMachine))
            {
                throw new Exception($"未注册的状态机类型 {token}");
            }
            if (stateMachine is not CharacterStateMachine characterStateMachine)
            {
                throw new Exception($"注册了错误的状态机类型 {token} : {stateMachine.GetType().Name}");
            }
            ChangeState(character, characterStateMachine);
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
        public EventHandledState OnNetCharacterStateChangeEvent(in LocalCommend_NetCharacterStateChangeEvent eventData)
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