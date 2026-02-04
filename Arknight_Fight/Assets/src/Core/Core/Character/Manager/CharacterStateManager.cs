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
            
            //角色状态机同步
            layerContainer.Subscribe<LocalCommend_ChangeCharacterState>(OnLocalCharacterStateChangeEvent);
            layerContainer.Subscribe<LocalSRC_ChangeCharacterStateMessage>(OnSRCCharacterStateChangeMessage);
            layerContainer.Subscribe<LocalCRS_ChangeCharacterStateMessage>(OnCRSCharacterStateChangeMessage);
        }

        private EventHandledState OnCRSCharacterStateChangeMessage(in LocalCRS_ChangeCharacterStateMessage value)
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

        private EventHandledState OnSRCCharacterStateChangeMessage(in LocalSRC_ChangeCharacterStateMessage value)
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
            if (!StateMachineCollector.TryReturnInstance(character.StateMachineShell.CurrentStateMachine))
            {
                throw new Exception($"未注册的状态机类型 {character.StateMachineShell.CurrentStateMachine.GetType().Name}");
            }
            if (character.IsLocalCharacter)
            {
                character.StateMachineShell.CurrentStateMachine.OnExit_Local();
                var stateMachineToken = StateMachineCollector.GetToken(targetState.GetType());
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
                
                character.StateMachineShell.CurrentStateMachine = targetState;
                character.StateMachineShell.Character = character;
                character.StateMachineShell.CurrentStateMachine.OnEnter_Local();
            }
            else
            {
                character.StateMachineShell.CurrentStateMachine.OnEnter_Net();
                character.StateMachineShell.CurrentStateMachine = targetState;
                character.StateMachineShell.Character = character;
                character.StateMachineShell.CurrentStateMachine.OnEnter_Net();
            }
        }

        public void ChangeState(Character character, StateMachineToken token)
        {
            if (!StateMachineCollector.TryGetInstance(token, out var stateMachine))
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
            if (!value.character.IsLocalCharacter)
            {
                ArchLog.LogError("非本地角色不能使用{LocalCommend_ChangeCharacterState}事件执行状态切换！");
                return EventHandledState.Handled;
            }
            ChangeState(value.character, value.changeToStateToken);
            return EventHandledState.Handled;
        }
    }
}