using System;
using System.Collections.Generic;
using Arch.Tools;
using Core.Entity;
using Core.Net;
using Core.Net.Event.LocalEvent.Server;
using Core.Net.NetEvent.ClientEvent;
using Core.Net.NetEvent.NetEvent.CharacterStateEvent;
using Core.Net.NetEvent.ServerMessage;
using Core.Net.NetEventBus;
using LayerBase.Core.Event;
using LayerBase.DI;
using LayerBase.DI.Options;
using Tools.WorldState;

namespace Core.Core.Manager
{
    public class CharacterManager:IUpdate,IWorldState<CharactersCurrentState>
    {
        Dictionary<NetworkIdentifyToken, Character> m_otherCharactersDic = new Dictionary<NetworkIdentifyToken, Character>();
        Character m_playerCharacter;
        IService layerContainer;
        
        public CharacterManager(IService  service)
        {
            layerContainer = service;
            layerContainer.Subscribe<LocalCRS_CharacterPositionSyncMessage>(OnServerPositionSyncMessageEvent);
            layerContainer.Subscribe<LocalCRS_CharacterQuaternionSyncMessage>(
                OnServerQuaternionSyncMessageEvent);
            
            layerContainer.Subscribe<LocalSRC_CharacterPositionSyncMessage>(OnClientPositionSyncMessageEvent);
            layerContainer.Subscribe<LocalSRC_CharacterQuaternionSyncMessage>(OnClientQuaternionSyncMessageEvent);
        }

        private EventHandledState OnClientQuaternionSyncMessageEvent(in LocalSRC_CharacterQuaternionSyncMessage value)
        {
            if (value.identity.IsValid)
            {
                Character character = GetOtherCharacter(value.identity);
                if (character != null)
                {
                    character.SyncQuaternion(value.rotation);
                }
            }

            NET_EVENTBUS.BroadcastExpect(new STC_CharacterQuaternionSyncMessage()
            {
                Identity = value.identity,
                Rotation = value.rotation
            }, value.identity);
            
            return EventHandledState.Handled;
        }

        private EventHandledState OnClientPositionSyncMessageEvent(in LocalSRC_CharacterPositionSyncMessage value)
        {
            if (value.identity.IsValid)
            {
                Character character = GetOtherCharacter(value.identity);
                if (character != null)
                {
                    character.SyncPosition(value.position);
                }
            }
            
            NET_EVENTBUS.BroadcastExpect(new STC_CharacterPositionSyncMessage()
            {
                Identity = value.identity,
                Position = value.position
            }, value.identity);

            return EventHandledState.Handled;
        }

        private EventHandledState OnServerQuaternionSyncMessageEvent(in LocalCRS_CharacterQuaternionSyncMessage value)
        {
            if (value.identifyToken.IsValid)
            {
                Character character = GetOtherCharacter(value.identifyToken);
                if (character != null)
                {
                    character.SyncQuaternion(value.quaternion);
                }
            }

            return EventHandledState.Handled;
        }

        private EventHandledState OnServerPositionSyncMessageEvent(in LocalCRS_CharacterPositionSyncMessage value)
        {
            if (value.identifyToken.IsValid)
            {
                Character character = GetOtherCharacter(value.identifyToken);
                if (character != null)
                {
                    character.SyncPosition(value.position);
                }
            }
            return EventHandledState.Handled;
        }

        public IEnumerable<Character> OtherCharacters => m_otherCharactersDic.Values;
        public bool IsMarkedLocalCharacter { get; set; } = false;
        public Character LocalCharacter
        {
            get
            {
                if (m_playerCharacter == null)
                {
                    throw new NullReferenceException("本地角色为空，无法使用.");
                }
                return m_playerCharacter;
            }
        }
        
        public Character GetOtherCharacter(NetworkIdentifyToken  token)
        {
            if (token.IsValid)
            {
                throw new Exception("无效的网络角色！");
            }

            if (token == LocalCharacter.Identify)
            {
                ArchLog.LogError("存在循环消息体！");
                return null;
            }

            return m_otherCharactersDic.GetValueOrDefault(token);
        }
        public void ExportState(ref CharactersCurrentState stateSyncEvent)
        {
        }

        public void ImportState(in CharactersCurrentState stateSyncEvent)
        {
        }
        
        public void Update()
        {
            if (IsMarkedLocalCharacter)
            {
                m_playerCharacter.StateMachine.OnUpdate_Local();
                m_playerCharacter.UploadingCharacterState();
            }

            foreach (var m_otherCharacter in m_otherCharactersDic.Values)
            {
                m_otherCharacter.StateMachine.OnUpdate_Net();
            }
        }

        public Character CreateCharacter<T>(bool isLocalCharacter,NetworkIdentifyToken identify) where T : Character, new()
        {   
            Character character = new T();
            if (isLocalCharacter)
            {
                MarkLocalCharacter(character);
            }
            else
            {
                AddOtherCharacter(character);
            }
            character.Identify = identify;
            character.Init();
            return character;
        }
        
        public void AddOtherCharacter(Character character)
        {
            if (character == null)
            {
                throw new NullReferenceException("添加角色失败，角色为空！");
            }

            if (!character.Identify.IsValid)
            {
                throw new NullReferenceException("无效网络角色！");
            }
            
            if (!m_otherCharactersDic.TryAdd(character.Identify, character))
            {
                throw new Exception("添加角色失败，角色已存在！");
            }
        }
        
        public void RemoveOtherCharacter(Character character)
        {
            if (m_otherCharactersDic.Remove(character.Identify))
            {
                ArchLog.LogDebug($"角色移除成功 : {character}");
            }
            else
            {
                ArchLog.LogDebug($"角色{character}不存在于管理器");
            }
        }
        
        public void RemoveOtherCharacter(NetworkIdentifyToken token)
        {
            if (m_otherCharactersDic.Remove(token))
            {
                ArchLog.LogDebug($"角色移除成功 : {token}");
            }
            else
            {
                ArchLog.LogDebug($"角色 {token} 不存在于管理器");
            }
        }

        public void MarkLocalCharacter(Character LocalCharacter)
        {
            if (LocalCharacter == null)
            {
                throw new Exception("标记本地角色失败，检查角色是否有效！");
            }
            if (IsMarkedLocalCharacter)
            {
                throw new Exception("本地角色已存在！");
            }

            IsMarkedLocalCharacter = true;
            m_playerCharacter = LocalCharacter;
            m_playerCharacter.IsLocalCharacter = true;
        }
        
        public void RemoveLocalCharacter()
        {
            m_playerCharacter.Dispose();
            IsMarkedLocalCharacter = false;
            m_playerCharacter = null;
        }
    }
}