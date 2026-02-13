using System;

namespace Core.Core.Collector
{
    /// <summary>角色类型的稳定 Token，基于 FullName 哈希生成。</summary>
    public readonly struct CharacterToken : IEquatable<CharacterToken>
    {
        private readonly ulong id;

        internal CharacterToken(ulong id)
        {
            this.id = id;
        }

        public bool Equals(CharacterToken other) => id == other.id;
        public override bool Equals(object obj) => obj is CharacterToken other && Equals(other);
        public override int GetHashCode() => (int)(id ^ (id >> 32));
        public override string ToString() => $"CharacterToken(0x{id:X16})";

        public static bool operator ==(CharacterToken a, CharacterToken b) => a.id == b.id;
        public static bool operator !=(CharacterToken a, CharacterToken b) => a.id != b.id;

        public bool IsValid => id != 0;
        public static CharacterToken Invalid => default;
    }
}
