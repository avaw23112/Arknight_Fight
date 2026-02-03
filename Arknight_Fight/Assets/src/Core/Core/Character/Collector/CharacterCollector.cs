using System;
using Core.Entity;

namespace Core.Core.Collector
{
    /// <summary>
    /// 角色收集器：注册 Character 派生类型并提供稳定 Token + 对象池租还。
    /// 依赖通用的 TypeCollector，后续同类 Collector 可复用这一模式。
    /// </summary>
    public static class CharacterCollector
    {
        private static readonly TypeCollector<CharacterToken, Character> collector =
            new TypeCollector<CharacterToken, Character>(id => new CharacterToken(id));

        /// <summary>注册一个角色类型，需在 Build 前调用。</summary>
        public static void Register(Type characterType)
        {
            collector.Register(characterType);
        }

        public static CharacterToken GetToken<T>() where T : Character
        {
            return collector.GetToken<T>();
        }

        public static CharacterToken GetToken(Type type)
        {
            return collector.GetToken(type);
        }

        public static bool TryGetInstance(CharacterToken token, out Character instance)
        {
            return collector.TryGetInstance(token, out instance);
        }

        public static bool TryReturnInstance(Character instance)
        {
            return collector.TryReturnInstance(instance);
        }
    }
}
