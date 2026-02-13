using System;
using Core.Core.Collector;

namespace Core.Core.Entity.Boss.Collector
{
    public static class BossArchetypeCollector
    {
        private static readonly TypeCollector<BossArchetypeToken, BossArchetype> collector =
            new TypeCollector<BossArchetypeToken, BossArchetype>(id => new BossArchetypeToken(id));

        public static void Register(Type archetypeType) => collector.Register(archetypeType);

        public static BossArchetypeToken GetToken<T>() where T : BossArchetype => collector.GetToken<T>();
        public static BossArchetypeToken GetToken(Type type) => collector.GetToken(type);

        public static bool TryGetInstance(BossArchetypeToken token, out BossArchetype instance) =>
            collector.TryGetInstance(token, out instance);

        public static bool TryReturnInstance(BossArchetype instance) => collector.TryReturnInstance(instance);
    }
}
