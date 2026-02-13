using System;

namespace Core.Core.Attack
{
    /// <summary>
    /// 网络标识的实体，封装索引与版本，用于避免陈旧句柄。
    /// </summary>
    public readonly struct NetEntityToken : IEquatable<NetEntityToken>
    {
        private readonly ulong id;

        internal NetEntityToken(ulong id)
        {
            this.id = id;
        }

        internal NetEntityToken(int index, uint version)
        {
            id = ((ulong)version << 32) | (uint)index;
        }

        internal bool TryDecode(out int index, out uint version)
        {
            if (id == 0)
            {
                index = 0;
                version = 0;
                return false;
            }

            index = (int)(id & 0xFFFFFFFF);
            version = (uint)(id >> 32);
            return index != 0 && version != 0;
        }

        public bool IsValid => id != 0;
        public static NetEntityToken None => default;

        public static bool operator ==(NetEntityToken a, NetEntityToken b) => a.id == b.id;
        public static bool operator !=(NetEntityToken a, NetEntityToken b) => !(a == b);

        public bool Equals(NetEntityToken other) => id == other.id;
        public override bool Equals(object? obj) => obj is NetEntityToken other && Equals(other);
        public override int GetHashCode() => HashCode.Combine(id);
        public override string ToString()
        {
            return TryDecode(out var index, out var version)
                ? $"NetEntityToken(index:{index}, ver:{version})"
                : "None";
        }

        public ulong Value => id;
        public static NetEntityToken FromRaw(ulong raw) => new NetEntityToken(raw);
    }
}
