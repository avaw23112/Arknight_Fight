using System;

namespace Core.Core.StatModifier.Equip.Collector
{
    public struct EquipToken : IEquatable<EquipToken>
    {
        private readonly ulong id;

        internal EquipToken(ulong id)
        {
            this.id = id;
        }

        public bool Equals(EquipToken  other) => id == other.id;
        public override bool Equals(object obj) => obj is EquipToken other && Equals(other);
        public override int GetHashCode() => (int)(id ^ (id >> 32));
        public override string ToString() => $"EquipToken(0x{id:X16})";

        public static bool operator ==(EquipToken a, EquipToken b) => a.id == b.id;
        public static bool operator !=(EquipToken a, EquipToken b) => a.id != b.id;

        public bool IsValid => id != 0;
        public static EquipToken Invalid => default;
    }
}