using System;

namespace Core.Core.StatModifier.Skill.Collector
{
    public struct SkillToken : IEquatable<SkillToken>
    {
        private readonly ulong id;

        internal SkillToken(ulong id)
        {
            this.id = id;
        }

        public bool Equals(SkillToken  other) => id == other.id;
        public override bool Equals(object obj) => obj is SkillToken other && Equals(other);
        public override int GetHashCode() => (int)(id ^ (id >> 32));
        public override string ToString() => $"SkillToken(0x{id:X16})";

        public static bool operator ==(SkillToken a, SkillToken b) => a.id == b.id;
        public static bool operator !=(SkillToken a, SkillToken b) => a.id != b.id;

        public bool IsValid => id != 0;
        public static SkillToken Invalid => default;
    }
}