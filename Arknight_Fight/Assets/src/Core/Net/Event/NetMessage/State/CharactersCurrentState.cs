using System.Collections.Generic;
using Core.Core.StatModifier.Buff.Collector;
using Core.Core.StatModifier.Equip.Collector;
using Core.Core.StatModifier.Skill.Collector;

namespace Core.Net.NetEvent.NetEvent.CharacterStateEvent
{
    public struct CharactersCurrentState
    {
        public List<BuffState> buffs;
        public List<EquipState> equips;
        public List<SkillState> skills;
    }

    public struct SkillState
    {
        public SkillToken token;
        
        //Custom Data
        
    }
    public struct EquipState
    {
        public EquipToken token;
        
        //Custom Data
        
    }
    
    public struct BuffState
    {
        public BuffToken token;
        public float tickedTime;
        
        //Custom Data
    }
}