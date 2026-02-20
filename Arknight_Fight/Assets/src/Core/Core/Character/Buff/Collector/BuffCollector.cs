using System;
using Core.Core.Collector;

namespace Core.Core.StatModifier.Buff.Collector
{
    public static class BuffCollector
    {
        private static readonly TypeCollector<BuffToken, BaseBuff> collector =
            new TypeCollector<BuffToken, BaseBuff>(id => new BuffToken(id));

        /// <summary>注册一个角色类型，需在 Build 前调用。</summary>
        public static void Register(Type characterType)
        {
            collector.Register(characterType);
        }

        public static BuffToken GetToken<T>() where T : BaseBuff
        {
            return collector.GetToken<T>();
        }

        public static BuffToken GetToken(Type type)
        {
            return collector.GetToken(type);
        }

        public static bool TryGetInstance(BuffToken token, out BaseBuff instance)
        {
            return collector.TryGetInstance(token, out instance);
        }

        public static bool TryReturnInstance(BaseBuff instance)
        {
            return collector.TryReturnInstance(instance);
        }
    }
}