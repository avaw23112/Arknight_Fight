using System;
using Core.Core.Collector;

namespace Core.Core.Entity.Enemy.Collector
{
    public static class EnemyArchetypeCollector
    {
        private static readonly TypeCollector<EnemyArchetypeToken, EnemyArchetype> collector =
            new TypeCollector<EnemyArchetypeToken, EnemyArchetype>(id => new EnemyArchetypeToken(id));

        public static void Register(Type archetypeType) => collector.Register(archetypeType);

        public static EnemyArchetypeToken GetToken<T>() where T : EnemyArchetype => collector.GetToken<T>();
        public static EnemyArchetypeToken GetToken(Type type) => collector.GetToken(type);

        public static bool TryGetInstance(EnemyArchetypeToken token, out EnemyArchetype instance) =>
            collector.TryGetInstance(token, out instance);

        public static bool TryReturnInstance(EnemyArchetype instance) => collector.TryReturnInstance(instance);
    }
}
