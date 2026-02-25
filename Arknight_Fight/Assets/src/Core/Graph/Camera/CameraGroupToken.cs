using System;

namespace Core.Graph.Camera
{
    public readonly struct CameraGroupToken : IEquatable<CameraGroupToken>
    {
        private readonly int id;

        public CameraGroupToken(int id)
        {
            this.id = id;
        }

        internal int Id => id;
        public bool IsValid => id > 0;

        public bool Equals(CameraGroupToken other) => id == other.id;
        public override bool Equals(object obj) => obj is CameraGroupToken other && Equals(other);
        public override int GetHashCode() => id;

        public static bool operator ==(CameraGroupToken left, CameraGroupToken right) => left.Equals(right);
        public static bool operator !=(CameraGroupToken left, CameraGroupToken right) => !left.Equals(right);

        public static CameraGroupToken Invalid => new CameraGroupToken(0);
    }
}
