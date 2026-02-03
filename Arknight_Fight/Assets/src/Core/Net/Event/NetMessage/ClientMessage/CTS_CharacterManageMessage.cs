using System.Collections.Generic;
using Core.Core.Collector;
using Core.Core.StatModifier.Equip.Collector;
using Core.Core.StatModifier.Skill.Collector;
using Mirror;
using UnityEngine;

namespace Core.Net.Event.NetEvent.ClientMessage
{
    public struct CTS_CreateCharacterMessage : NetworkMessage
    {
        //角色
        public CharacterToken characterToken;
        
        //装备位置+装备
        public List<EquipToken> equipTokens;
        public List<int> equipTokensSlotIndex;
        
        //技能
        public List<SkillToken> skillTokens;
        
        //位置,旋转
        public Vector3 position;
        public Quaternion rotation;
    }
    
    public struct CTS_DestroyCharacterMessage : NetworkMessage 
    {
        public NetworkIdentifyToken identifyToken;
        
    }
}