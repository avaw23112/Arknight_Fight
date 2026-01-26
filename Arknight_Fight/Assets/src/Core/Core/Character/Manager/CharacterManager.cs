using System;
using System.Collections.Generic;
using Core.Entity;
using LayerBase.DI;
using LayerBase.DI.Options;

namespace Core.Core.Manager
{
    public class CharacterManager:IUpdate
    {
        List<Character> m_otherCharacters = new List<Character>();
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
        
        //TODO:对接网络端
        public Character GetOtherCharacter()
        {
            return null;
        }

        public void Update()
        {
            if (IsMarkedLocalCharacter)
            {
                m_playerCharacter.StateMachine.OnUpdate();
            }
            int count = m_otherCharacters.Count;
            for (int i = 0; i<count; i++)
            {
                m_otherCharacters[i].StateMachine.OnUpdate();
            }
        }
        
        public void AddOtherCharacter(Character character)
        {
            if (character == null)
            {
                throw new NullReferenceException("添加角色失败，角色为空！");
            }
            if (m_otherCharacters.Contains(character))
            {
                throw new Exception("添加角色失败，角色已存在！");
            }
            m_otherCharacters.Add(character);
        }
        public void RemoveOtherCharacter(Character character)
        {
            if (character == null)
            {
                throw new NullReferenceException("移除角色失败，角色为空！");
            }
            if (!m_otherCharacters.Contains(character))
            {
                throw new Exception("移除角色失败，角色不存在！");
            }
            character.Dispose();
            m_otherCharacters.Remove(character);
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