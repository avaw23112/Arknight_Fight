using System;
using System.Collections.Generic;
using Core.Core.Collector;

namespace Core.Core.BuffV2.Feature
{
    public readonly struct BuffFeatureToken : IEquatable<BuffFeatureToken>
    {
        public readonly ulong Value;

        public BuffFeatureToken(ulong value)
        {
            Value = value;
        }

        public bool IsValid => Value != 0;

        public bool Equals(BuffFeatureToken other)
        {
            return Value == other.Value;
        }

        public override bool Equals(object obj)
        {
            return obj is BuffFeatureToken other && Equals(other);
        }

        public override int GetHashCode()
        {
            return Value.GetHashCode();
        }
    }

    public static class BuffFeatureCollector
    {
        private static readonly TypeCollector<BuffFeatureToken, IBuffFeatureModule> collector =
            new TypeCollector<BuffFeatureToken, IBuffFeatureModule>(id => new BuffFeatureToken(id));

        private static readonly List<Type> registeredTypes = new List<Type>(16);
        private static readonly HashSet<string> registeredKeys = new HashSet<string>(StringComparer.Ordinal);

        public static IReadOnlyList<Type> RegisteredTypes => registeredTypes;

        public static void Register(Type type)
        {
            if (type == null)
            {
                return;
            }

            string key = !string.IsNullOrEmpty(type.FullName) ? type.FullName : type.Name;
            if (!registeredKeys.Add(key))
            {
                return;
            }

            collector.Register(type);
            registeredTypes.Add(type);
        }

        public static BuffFeatureToken GetToken(Type type)
        {
            return collector.GetToken(type);
        }

        public static bool TryGetInstance(BuffFeatureToken token, out IBuffFeatureModule module)
        {
            return collector.TryGetInstance(token, out module);
        }

        public static bool TryReturnInstance(IBuffFeatureModule module)
        {
            return collector.TryReturnInstance(module);
        }
    }
}
