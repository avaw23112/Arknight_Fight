using System.Collections.Generic;
using Core.Core.Attack.Common;

namespace Core.Core.Attack
{
    /// <summary>
    /// 简单的命令缓冲：收集命中命令，按需合批。
    /// Flush 由上层决定时机。
    /// </summary>
    public sealed class AttackCommandBuffer
    {
        private readonly List<AttackHitCommand> buffer = new List<AttackHitCommand>(32);

        public void Enqueue(in AttackHitCommand cmd) => buffer.Add(cmd);

        public bool IsEmpty => buffer.Count == 0;

        public AttackHitBatchCommand Flush()
        {
            var batch = new AttackHitBatchCommand { Commands = new List<AttackHitCommand>(buffer) };
            buffer.Clear();
            return batch;
        }

        public void Clear() => buffer.Clear();
    }
}
