using System;
using LayerBase.Core.EventStateTrace;
using Mirror;

namespace Core.Net
{
    public struct NetworkIdentifyToken : IEquatable<NetworkIdentifyToken>
    {
        internal readonly long Id;

        internal NetworkIdentifyToken(long Id)
        {
            this.Id = Id;
        }
        internal NetworkIdentifyToken(NetworkConnectionToClient obj)
        {
            this.Id = obj.connectionId;
        }
        
        public bool IsValid => Id >= 0;
        public static NetworkIdentifyToken None => default;
        public static bool operator ==(NetworkIdentifyToken a, NetworkIdentifyToken b) => a.Id == b.Id;
        public static bool operator !=(NetworkIdentifyToken a, NetworkIdentifyToken b) => !(a == b);
        public bool Equals(NetworkIdentifyToken             other) => Id == other.Id ;
        public override bool Equals(object?                 obj) => obj is NetworkIdentifyToken other && Equals(other);
        public override int GetHashCode() => HashCode.Combine(Id);
        public override string ToString() => IsValid ? $"{Id}" : "None";
    }
}