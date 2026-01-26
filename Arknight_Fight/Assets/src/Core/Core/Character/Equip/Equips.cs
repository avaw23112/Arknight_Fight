using System.Collections.Generic;
using InjectPipeline;
using NUnit.Framework;

namespace Core.Equip
{
    public enum EquipType
    {
        /// <summary>
        /// 武器会直接改变攻击模组,其次对角色数值与技能有影响。
        /// </summary>
        Weapon,
        
        /// <summary>
        /// 饰品直接影响角色数值，额外提供Buff
        /// </summary>
        Accessor,
        
        /// <summary>
        /// 模组会对技能本身产生影响
        /// </summary>
        Module,
        
        /// <summary>
        /// 外观装饰品无影响
        /// </summary>
        Appearance
    }

    public struct EquipSlot
    {
        public bool IsEquip;
        public EquipInfo EquipInfo;
    }
    public struct EquipInfo
    {
        public int EquipID;
        public int EquipLevel;
        public int ApprearanceEquipID;
    }
    public class Equips: ICloneable<Equips>
    {
        Dictionary<EquipType,List<EquipSlot>> m_equips = new Dictionary<EquipType, List<EquipSlot>>();
        
        public Equips()
        {
            //提前注册
            m_equips.Add(EquipType.Weapon,new List<EquipSlot>(2));
            m_equips.Add(EquipType.Accessor,new List<EquipSlot>(2));
            m_equips.Add(EquipType.Module,new List<EquipSlot>(2));
            m_equips.Add(EquipType.Appearance,new List<EquipSlot>(4));
        }
        public Equips Clone()
        {
            return new Equips()
            {
                m_equips = this.m_equips
            };
        }
        public void Reset()
        {
            m_equips.Clear();
        }
        public EquipSlot this[EquipType equipType,int slotIndex]
        {
            get
            {
                if(m_equips.TryGetValue(equipType,out List<EquipSlot> list))
                {
                    return list[slotIndex];
                }

                return new EquipSlot()
                {
                    IsEquip = false,
                    EquipInfo = new EquipInfo()
                    {
                        EquipID = 0,
                        EquipLevel = 0
                    }
                };
            }
        }
        public List<EquipSlot> this[EquipType equipType]
        {
            get
            {
                if(m_equips.TryGetValue(equipType,out List<EquipSlot> list))
                {
                    return list;
                }

                return null;
            }
        }

        public void Remove(EquipType equipType, int slotIndex)
        {
            if(m_equips.TryGetValue(equipType,out List<EquipSlot> list))
            {
                list[slotIndex] = new EquipSlot()
                {
                    IsEquip = false,
                    EquipInfo = new EquipInfo()
                    {
                        EquipID = 0,
                        EquipLevel = 0
                    }
                };
            }
        }
        
        public void Add(EquipType equipType,int slotIndex, int equipID, int equipLevel)
        { 
            if(m_equips.TryGetValue(equipType,out List<EquipSlot> list))
            {
                list[slotIndex] = new EquipSlot()
                {
                    IsEquip = true,
                    EquipInfo = new EquipInfo()
                    {
                        EquipID = equipID,
                        EquipLevel = equipLevel
                    }
                };
            }
        }
    }
}