using System;
using Arch.Tools;
using Core.Core.Event;
using Core.Core.Entity.Component;
using Core.Core.StateMachine;
using Core.Core.StateMachine.BaseMotion;
using Core.Core.StateMachine.Collector;
using Core.Core.StateMachine.Combat;
using Core.Core.StateMachine.Equip;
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
using Arch.Core.Extensions;
using UnityEngine;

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
            
            layerContainer.Subscribe<LocalCommend_ChangeEquipState>(OnLocalEquipStateChangeEvent);
            layerContainer.Subscribe<LocalSRC_ChangeEquipStateMessage>(OnSRCChangeEquipStateMessage);
            layerContainer.Subscribe<LocalCRS_ChangeEquipStateMessage>(OnCRSChangeEquipStateMessage);
        }

        private static void OverwriteStateMachineComponent(Character character, StateMachine.StateMachine stateMachine)
        {
            ref var stateMachineComponent = ref character.Entity.Get<StateMachineComponent>();

            if (stateMachine.MotionState != MotionState.None)
            {
                stateMachineComponent.motionState = stateMachine.MotionState;
            }

            if (stateMachine.CombatState != CombatState.None)
            {
                stateMachineComponent.combatState = stateMachine.CombatState;
            }
        }

        private EventHandledState OnCRSChangeEquipStateMessage(in LocalCRS_ChangeEquipStateMessage value)
        {
            var character = characterManager.GetOtherCharacter(value.Identity);
            if (character == null)
            {
                ArchLog.LogError("无效角色！");
                return EventHandledState.Handled;
            }
            ChangeEquipState(character, value.Token);
            return EventHandledState.Handled;
        }

        private EventHandledState OnSRCChangeEquipStateMessage(in LocalSRC_ChangeEquipStateMessage value)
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
            ChangeEquipState(character, value.stateMachineToken);
            
            //对外广播该角色的状态变化
            NET_EVENTBUS.BroadcastExpect(new STC_ChangeEquipStateMessage()
            {
                Identity = value.identifyToken,
                Token = value.stateMachineToken
            }, value.identifyToken);
            
            return EventHandledState.Handled;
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
            try
            {
               if (!StateMachineCollector.TryReturnInstance(character.StateMachineShell.CurrentCharacterStateMachine))
               {
                   throw new Exception($"未注册的状态机类型 {character.StateMachineShell.CurrentCharacterStateMachine.GetType().Name}");
               }
               ArchLog.LogDebug($"Change motion SM {character.StateMachineShell.CurrentCharacterStateMachine.GetType().Name} to {targetState.GetType().Name}");
               if (character.IsLocalCharacter)
               {
                   character.StateMachineShell.CurrentCharacterStateMachine.Shell = character.StateMachineShell;
                   character.StateMachineShell.CurrentCharacterStateMachine.OnExit_Local();
                   character.StateMachineShell.CurrentCharacterStateMachine.Dispose();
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
                   targetState.Shell = character.StateMachineShell;
                   character.StateMachineShell.CurrentCharacterStateMachine = targetState;
                   character.StateMachineShell.Character = character;
                   OverwriteStateMachineComponent(character, character.StateMachineShell.CurrentCharacterStateMachine);
                   character.StateMachineShell.CurrentCharacterStateMachine.OnEnter_Local();
               }
               else
               {
                   targetState.Shell = character.StateMachineShell;
                   character.StateMachineShell.CurrentCharacterStateMachine.OnExit_Net();
                   character.StateMachineShell.CurrentCharacterStateMachine.Dispose();
                   character.StateMachineShell.CurrentCharacterStateMachine = targetState;
                   character.StateMachineShell.Character = character;
                   OverwriteStateMachineComponent(character, character.StateMachineShell.CurrentCharacterStateMachine);
                   character.StateMachineShell.CurrentCharacterStateMachine.OnEnter_Net();
               }
    
            }
            catch (Exception e)
            {
                ArchLog.LogError(e);
                throw;
            }
        }

        public void ChangeEquipState(Character character, EquipStateMachine targetState)
        {
            try
            {
                if (!StateMachineCollector.TryReturnInstance(character.StateMachineShell.CurrentEquipStateMachine))
                {
                    throw new Exception($"未注册的状态机类型 {character.StateMachineShell.CurrentEquipStateMachine.GetType().Name}");
                }
                ArchLog.LogDebug($"Change equip SM {character.StateMachineShell.CurrentEquipStateMachine.GetType().Name} to {targetState.GetType().Name}");
                if (character.IsLocalCharacter)
                {
                    character.StateMachineShell.CurrentEquipStateMachine.Shell = character.StateMachineShell;
                    character.StateMachineShell.CurrentEquipStateMachine.OnExit_Local();
                    character.StateMachineShell.CurrentEquipStateMachine.Dispose();
                    var stateMachineToken = StateMachineCollector.GetToken(targetState.GetType());
                    //发送本地状态切换消息
                    layerContainer.PostDrop(new LocalManager_EquipStateChangeEvent()
                    {
                        Token=stateMachineToken,
                        Identity = character.Identify
                    });
                    //如果是Host就直接广播状态切换消息
                    //如果是Client就只广播给Server
                    NET_EVENTBUS.SendToServerOrBroadCast(new STC_ChangeEquipStateMessage()
                    {
                        Identity = character.Identify,
                        Token = stateMachineToken
                    },new CTS_ChangeEquipStateMessage()
                    {
                        token = stateMachineToken
                    });
                    targetState.Shell = character.StateMachineShell;
                    character.StateMachineShell.CurrentEquipStateMachine = targetState;
                    character.StateMachineShell.Character = character;
                    OverwriteStateMachineComponent(character, character.StateMachineShell.CurrentEquipStateMachine);
                    character.StateMachineShell.CurrentEquipStateMachine.OnEnter_Local();
                }
                else
                {
                    targetState.Shell = character.StateMachineShell;
                    character.StateMachineShell.CurrentEquipStateMachine.OnExit_Net();
                    character.StateMachineShell.CurrentEquipStateMachine.Dispose();
                    character.StateMachineShell.CurrentEquipStateMachine = targetState;
                    character.StateMachineShell.Character = character;
                    OverwriteStateMachineComponent(character, character.StateMachineShell.CurrentEquipStateMachine);
                    character.StateMachineShell.CurrentEquipStateMachine.OnEnter_Net();
                }
            }
            catch (Exception e)
            {
                ArchLog.LogError(e);
                throw;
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

        public void ChangeEquipState(Character character, StateMachineToken token)
        {
            if (!StateMachineCollector.TryGetInstance(token, out var stateMachine))
            {
                throw new Exception($"未注册的状态机类型 {token}");
            }
            if (stateMachine is not EquipStateMachine equipStateMachine)
            {
                throw new Exception($"注册了错误的状态机类型 {token} : {stateMachine.GetType().Name}");
            }
            ChangeEquipState(character, equipStateMachine);
        }
        
        public void ChangeState<T, TInfo>(
            Character         character,
            StateMachineToken token,
            TInfo             info,
            Action<T, TInfo>  applyInfo)
            where T : CharacterStateMachine
            where TInfo : struct
        {
            if (!StateMachineCollector.TryGetInstance(token, out var stateMachine))
                throw new Exception($"未注册的状态机类型 {token}");

            if (stateMachine is not T typed)
            {
                throw new Exception($"注册了错误的状态机类型 {token} :{stateMachine.GetType().Name}");
            }
            applyInfo?.Invoke(typed, info);
            ChangeState(character, typed); // 调用下方非泛型重载
        }     
        
        public void ChangeEquipState<T, TInfo>(
            Character         character,
            StateMachineToken token,
            TInfo             info,
            Action<T, TInfo>  applyInfo)
            where T : EquipStateMachine
            where TInfo : struct
        {
            if (!StateMachineCollector.TryGetInstance(token, out var stateMachine))
                throw new Exception($"未注册的状态机类型 {token}");

            if (stateMachine is not T typed)
            {
                throw new Exception($"注册了错误的状态机类型 {token} :{stateMachine.GetType().Name}");
            }
            applyInfo?.Invoke(typed, info);
            ChangeEquipState(character, typed); // 调用下方非泛型重载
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
        
        private EventHandledState OnLocalEquipStateChangeEvent(in LocalCommend_ChangeEquipState value)
        {
            if (!value.character.IsLocalCharacter)
            {
                ArchLog.LogError("非本地角色不能使用{LocalCommend_ChangeEquipState}事件执行状态切换！");
                return EventHandledState.Handled;
            }
            ChangeEquipState(value.character, value.changeToStateToken);
            return EventHandledState.Handled;
        }
    }
}
