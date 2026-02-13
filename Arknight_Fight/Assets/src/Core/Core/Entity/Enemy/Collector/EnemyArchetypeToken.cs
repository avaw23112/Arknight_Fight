using System;

namespace Core.Core.Entity.Enemy.Collector
{
    public struct EnemyArchetypeToken : IEquatable<EnemyArchetypeToken>
    {
        private readonly ulong id;

        internal EnemyArchetypeToken(ulong id)
        {
            this.id = id;
        }

        public bool Equals(EnemyArchetypeToken other) => id == other.id;
        public override bool Equals(object obj) => obj is EnemyArchetypeToken other && Equals(other);
        public override int GetHashCode() => (int)(id ^ (id >> 32));
        public override string ToString() => $"EnemyArchetypeToken(0x{id:X16})";

        public static bool operator ==(EnemyArchetypeToken a, EnemyArchetypeToken b) => a.id == b.id;
        public static bool operator !=(EnemyArchetypeToken a, EnemyArchetypeToken b) => a.id != b.id;

        public ulong Value => id;
        public bool IsValid => id != 0;
        public static EnemyArchetypeToken Invalid => default;
    }
}
