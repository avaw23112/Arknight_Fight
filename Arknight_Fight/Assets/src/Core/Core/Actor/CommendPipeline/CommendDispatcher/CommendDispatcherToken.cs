using System;

namespace Tools.CommendPipeline.CommendDispatcher
{
    public struct CommendDispatcherToken : IEquatable<CommendDispatcherToken>
    {
        private readonly ulong id;

        internal CommendDispatcherToken(ulong id)
        {
            this.id = id;
        }

        public bool Equals(CommendDispatcherToken other) => id == other.id;
        public override bool Equals(object obj) => obj is CommendDispatcherToken other && Equals(other);
        public override int GetHashCode() => (int)(id ^ (id >> 32));
        public override string ToString() => $"CommendDispatcherToken(0x{id:X16})";

        public static bool operator ==(CommendDispatcherToken a, CommendDispatcherToken b) => a.id == b.id;
        public static bool operator !=(CommendDispatcherToken a, CommendDispatcherToken b) => a.id != b.id;

        public bool IsValid => id != 0;
        public static CommendDispatcherToken Invalid => default;
    }
}
