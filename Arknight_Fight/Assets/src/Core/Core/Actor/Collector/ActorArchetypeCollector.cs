using System;
using Core.Core.Collector;
namespace Core.Core.Actor
{
    public class ActorArchetypeCollector
    {
        private static readonly TypeCollector<ActorArchetypeToken,  object> collector =
            new TypeCollector<ActorArchetypeToken,  object>(id => new ActorArchetypeToken(id));

        /// <summary>注册一个角色类型，需在 Build 前调用。</summary>
        public static void Register(Type characterType)
        {
            collector.Register(characterType);
        }

        public static ActorArchetypeToken GetToken<T>() where T : class
        {
            return collector.GetToken<T>();
        }

        public static ActorArchetypeToken GetToken(Type type)
        {
            return collector.GetToken(type);
        }

        public static bool TryGetInstance(ActorArchetypeToken archetypeToken, out  object instance)
        {
            return collector.TryGetInstance(archetypeToken, out instance);
        }

        public static bool TryReturnInstance(object instance)
        {
            return collector.TryReturnInstance(instance);
        }
    }
}
