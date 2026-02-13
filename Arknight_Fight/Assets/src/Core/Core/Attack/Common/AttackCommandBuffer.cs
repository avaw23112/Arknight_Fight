using System;
using System.Collections.Generic;
using Arch.Tools.Pool;
using Core.Core.Attack.Common;

namespace Core.Core.Attack
{
    public struct AttackCommandBufferHandle : IDisposable
    {
        public AttackHitBatchCommand batch;
         
        public List<AttackHitCommand> Commands
        {
            get => batch.Commands;
        }
        public AttackCommandBufferHandle(List<AttackHitCommand> buffer)
        {
            var commands = ListPool<AttackHitCommand>.Get();
            commands.AddRange(buffer);
            batch = new AttackHitBatchCommand { Commands = commands };
        }
        public void Dispose()
        {
            ListPool<AttackHitCommand>.Release(batch.Commands);
        }
    }
    /// <summary>
    /// 简单的命令缓冲：收集命中命令，按需合批。
    /// Flush 由上层决定时机。
    /// </summary>
    public sealed class AttackCommandBuffer
    {
        private readonly List<AttackHitCommand> buffer = new List<AttackHitCommand>(32);

        public void Enqueue(in AttackHitCommand cmd) => buffer.Add(cmd);

        public bool IsEmpty => buffer.Count == 0;

        public AttackCommandBufferHandle Flush()
        {
            AttackCommandBufferHandle handle = new AttackCommandBufferHandle(buffer);
            buffer.Clear();
            return handle;
        }
        public void Clear() => buffer.Clear();
    }
}
