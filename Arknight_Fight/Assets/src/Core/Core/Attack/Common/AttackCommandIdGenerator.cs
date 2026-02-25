using System.Collections.Generic;

namespace Core.Core.Attack.Common
{
    /// <summary>
    /// Generates unique AttackCommandId per sender with a per-sender sequence counter.
    /// </summary>
    internal static class AttackCommandIdGenerator
    {
        private static readonly Dictionary<ulong, uint> sequences = new Dictionary<ulong, uint>();

        public static AttackCommandId Next(ulong senderId, double timeStamp)
        {
            if (!sequences.TryGetValue(senderId, out var seq))
            {
                seq = 0;
            }
            seq++;
            sequences[senderId] = seq;

            return new AttackCommandId(senderId, seq, timeStamp);
        }

        public static void Reset(ulong senderId)
        {
            sequences.Remove(senderId);
        }
    }
}
