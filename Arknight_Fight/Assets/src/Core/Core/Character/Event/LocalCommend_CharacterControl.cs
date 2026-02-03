using System.Collections.Generic;
using Core.Core.Collector;
using Core.Core.StatModifier.Equip.Collector;
using Core.Core.StatModifier.Skill.Collector;
using Core.Net;
using UnityEngine;

namespace Core.Core.Event
{
    public struct LocalCommend_CreateCharacter
    {
        //角色
        public CharacterToken characterToken;
        
        //装备位置+装备
        public List<EquipToken> equipTokens;

        public List<int> equipSlots;
        //技能
        public List<SkillToken> skillTokens;
        
        //位置,旋转
        public Vector3 position;
        public Quaternion rotation;
        
        //是否是本地角色
        public bool isLocalCharacter;
        
        //连接辨识Token
        public NetworkIdentifyToken identifyToken;

        public string reason;
    }
    
    public struct LocalCommend_DestroyCharacter
    {
        public NetworkIdentifyToken identifyToken;
        public string reason;
    }
}