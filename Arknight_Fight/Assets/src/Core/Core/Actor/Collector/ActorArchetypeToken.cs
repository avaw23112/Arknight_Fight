using System;

namespace Core.Core.Actor
{
    public struct ActorArchetypeToken : IEquatable<ActorArchetypeToken>
    {
        private readonly ulong id;

        internal ActorArchetypeToken(ulong id)
        {
            this.id = id;
        }

        public bool Equals(ActorArchetypeToken      other) => id == other.id;
        public override bool Equals(object obj) => obj is ActorArchetypeToken other && Equals(other);
        public override int GetHashCode() => (int)(id ^ (id >> 32));
        public override string ToString() => $"EnemyArchetypeToken(0x{id:X16})";

        public static bool operator ==(ActorArchetypeToken a, ActorArchetypeToken b) => a.id == b.id;
        public static bool operator !=(ActorArchetypeToken a, ActorArchetypeToken b) => a.id != b.id;

        public ulong Value => id;
        public bool IsValid => id != 0;
        public static ActorArchetypeToken Invalid => default;
    }
}