using System;
using Core.Core.Collector;

namespace Core.Core.StateMachine.Collector
{
    public static class StateMachineRegistrar
    {
        private static readonly TypeCollector<StateMachineToken, StateMachine> collector =
            new TypeCollector<StateMachineToken, StateMachine>(id => new StateMachineToken(id));

        /// <summary>注册一个角色类型，需在 Build 前调用。</summary>
        public static void Register(Type characterType)
        {
            collector.Register(characterType);
        }

        public static StateMachineToken GetToken<T>() where T : StateMachine
        {
            return collector.GetToken<T>();
        }

        public static StateMachineToken GetToken(Type type)
        {
            return collector.GetToken(type);
        }

        public static bool TryGetInstance(StateMachineToken token, out StateMachine instance)
        {
            return collector.TryGetInstance(token, out instance);
        }

        public static bool TryReturnInstance(StateMachine instance)
        {
            return collector.TryReturnInstance(instance);
        }
    }
}
