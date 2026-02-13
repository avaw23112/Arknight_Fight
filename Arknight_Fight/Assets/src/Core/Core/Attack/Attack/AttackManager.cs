using Core.Core.Attack.Common;
using Core.Core.Attack.Event;
using LayerBase.Core.Event;
using LayerBase.DI;

namespace Core.Core.Attack.Attack
{
    /// <summary>
    /// 攻击管理器：负责对动态数值进行读写、通知视觉接口调用、对网络进行广播。
    /// 不负责命中判定。
    /// </summary>
    public class AttackManager
    {
        private readonly IService layerContainer;
        private readonly AttackCommandBuffer buffer = new AttackCommandBuffer();
        private readonly EntityHandleTable entityHandleTable = new EntityHandleTable();
    
        public AttackManager(IService layerContainer)
        {
            this.layerContainer = layerContainer;
            layerContainer.Subscribe<LocalCommend_AttackHit>(OnCommendAttackHit);
            layerContainer.Subscribe<LocalCommend_AttackHitBatch>(OnCommendAttackBatch);
        }

        private EventHandledState OnCommendAttackHit(in LocalCommend_AttackHit value)
        {
            buffer.Enqueue(value.Command);
            return EventHandledState.Handled;
        }

        private EventHandledState OnCommendAttackBatch(in LocalCommend_AttackHitBatch value)
        {
            if (value.Batch.Commands == null) return EventHandledState.HandledAndContinue;
            foreach (var cmd in value.Batch.Commands)
            {
                buffer.Enqueue(cmd);
            }
            return EventHandledState.Handled;
        }

        /// <summary>
        /// 由外部在合适时机调用，用于处理/转发当前缓冲的命令。
        /// 可在帧末或网络包拼装时调用。
        /// </summary>
        public AttackHitBatchCommand FlushBatch()
        {
            return buffer.Flush();
        }

        public bool HasPending => !buffer.IsEmpty;
    }
}
