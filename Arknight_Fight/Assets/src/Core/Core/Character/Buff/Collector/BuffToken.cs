using System;

namespace Core.Core.StatModifier.Buff.Collector
{
    public struct BuffToken : IEquatable<BuffToken>
    {
        private readonly ulong id;

        internal BuffToken(ulong id)
        {
            this.id = id;
        }

        public bool Equals(BuffToken  other) => id == other.id;
        public override bool Equals(object obj) => obj is BuffToken other && Equals(other);
        public override int GetHashCode() => (int)(id ^ (id >> 32));
        public override string ToString() => $"BuffToken(0x{id:X16})";

        public static bool operator ==(BuffToken a, BuffToken b) => a.id == b.id;
        public static bool operator !=(BuffToken a, BuffToken b) => a.id != b.id;

        public bool IsValid => id != 0;
        public static BuffToken Invalid => default;
    }
}