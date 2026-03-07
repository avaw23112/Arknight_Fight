using System;
using Core.Core.Collector;
using Core.Core.Entity.Enemy.Buff;
using Core.Core.StatModifier.Buff.Collector;

namespace Core.Core.Entity.Enemy.Collector
{
    public static class StatBuffEffectCollector
    {
        private static readonly TypeCollector<BuffToken, IStatBuffEffect> collector =
            new TypeCollector<BuffToken, IStatBuffEffect>(id => new BuffToken(id));

        public static void Register(Type effectType)
        {
            collector.Register(effectType);
        }

        public static BuffToken GetToken(Type effectType)
        {
            return collector.GetToken(effectType);
        }

        public static BuffToken GetToken<T>() where T : IStatBuffEffect
        {
            return collector.GetToken<T>();
        }

        public static bool TryGet(BuffToken token, out IStatBuffEffect effect)
        {
            return collector.TryGetInstance(token, out effect);
        }

        public static bool TryReturn(IStatBuffEffect effect)
        {
            return collector.TryReturnInstance(effect);
        }
    }
}
