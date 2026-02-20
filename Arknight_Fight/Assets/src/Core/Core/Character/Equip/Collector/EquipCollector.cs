using System;
using Core.Core.Collector;
using Core.Core.Equip;

namespace Core.Core.StatModifier.Equip.Collector
{
    public static class EquipCollector
    {
        private static readonly TypeCollector<EquipToken,  Core.Equip.BaseEquip> collector =
            new TypeCollector<EquipToken,  Core.Equip.BaseEquip>(id => new EquipToken(id));

        /// <summary>注册一个角色类型，需在 Build 前调用。</summary>
        public static void Register(Type characterType)
        {
            collector.Register(characterType);
        }

        public static EquipToken GetToken<T>() where T : Core.Equip.BaseEquip
        {
            return collector.GetToken<T>();
        }

        public static EquipToken GetToken(Type type)
        {
            return collector.GetToken(type);
        }

        public static bool TryGetInstance(EquipToken token, out  Core.Equip.BaseEquip instance)
        {
            return collector.TryGetInstance(token, out instance);
        }

        public static bool TryReturnInstance( Core.Equip.BaseEquip instance)
        {
            return collector.TryReturnInstance(instance);
        }
    }
}