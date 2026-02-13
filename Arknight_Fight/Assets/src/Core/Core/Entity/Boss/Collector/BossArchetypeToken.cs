using System;

namespace Core.Core.Entity.Boss.Collector
{
    public struct BossArchetypeToken : IEquatable<BossArchetypeToken>
    {
        private readonly ulong id;

        internal BossArchetypeToken(ulong id)
        {
            this.id = id;
        }

        public bool Equals(BossArchetypeToken other) => id == other.id;
        public override bool Equals(object obj) => obj is BossArchetypeToken other && Equals(other);
        public override int GetHashCode() => (int)(id ^ (id >> 32));
        public override string ToString() => $"BossArchetypeToken(0x{id:X16})";

        public static bool operator ==(BossArchetypeToken a, BossArchetypeToken b) => a.id == b.id;
        public static bool operator !=(BossArchetypeToken a, BossArchetypeToken b) => a.id != b.id;

        public ulong Value => id;
        public bool IsValid => id != 0;
        public static BossArchetypeToken Invalid => default;
    }
}
