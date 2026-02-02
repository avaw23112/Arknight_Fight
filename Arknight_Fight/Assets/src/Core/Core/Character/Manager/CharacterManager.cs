using System;
using System.Collections.Generic;
using Arch.Tools;
using Core.Entity;
using Core.Net;
using Core.Net.NetEvent.NetEvent.CharacterStateEvent;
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
        }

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
                m_playerCharacter.StateMachine.OnUpdate();
            }

            foreach (var m_otherCharacter in m_otherCharactersDic.Values)
            {
                m_otherCharacter.StateMachine.OnUpdate();
            }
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

            IsMarkedLocalCharacter = true;
            m_playerCharacter = LocalCharacter;
        }
        
        public void RemoveLocalCharacter()
        {
            m_playerCharacter.Dispose();
            m_playerCharacter = null;
        }

      
    }
}