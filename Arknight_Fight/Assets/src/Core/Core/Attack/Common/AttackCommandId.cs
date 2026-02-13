using System;

namespace Core.Core.Attack
{
    /// <summary>
    /// 唯一标识一条命令：sender + seq + timestamp
    /// </summary>
    public readonly struct AttackCommandId : IEquatable<AttackCommandId>
    {
        public readonly ulong SenderId;
        public readonly uint Sequence;
        public readonly double TimeStamp;

        public AttackCommandId(ulong senderId, uint sequence, double timeStamp)
        {
            SenderId = senderId;
            Sequence = sequence;
            TimeStamp = timeStamp;
        }

        public bool Equals(AttackCommandId other) =>
            SenderId == other.SenderId && Sequence == other.Sequence && Math.Abs(TimeStamp - other.TimeStamp) < 1e-6;

        public override bool Equals(object obj) => obj is AttackCommandId other && Equals(other);
        public override int GetHashCode() => HashCode.Combine(SenderId, Sequence);
        public override string ToString() => $"Cmd(sender={SenderId}, seq={Sequence}, t={TimeStamp:0.000})";
    }
}
