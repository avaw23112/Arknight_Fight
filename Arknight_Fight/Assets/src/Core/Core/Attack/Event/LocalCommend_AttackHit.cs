using Core.Core.Affect.Impact;
using Core.Core.Attack.Attack;
using Core.Core.Attack.Common;

namespace Core.Core.Attack.Event
{
    /// <summary>本地生成的单条命中命令。</summary>
    public struct LocalCommend_AttackHit
    {
        public AttackHitCommand Command;
        public LocalCommend_AttackHit(in AttackHitCommand command)
        {
            Command = command;
        }
    }

    public struct LocalCommend_AttackHitBatch
    {
        public AttackHitBatchCommand Batch;
        public LocalCommend_AttackHitBatch(in AttackHitBatchCommand batch)
        {
            Batch = batch;
        }
    }

    public struct LocalCommend_AttackHitBufferFlush
    {
        
    }
}
