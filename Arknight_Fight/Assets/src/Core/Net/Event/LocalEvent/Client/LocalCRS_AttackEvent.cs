using Core.Core.Attack.Common;

namespace Core.Net.NetEvent.ClientEvent
{
    /// <summary>
    /// 客户端接收服务器广播的攻击命中确认。
    /// </summary>
    public struct LocalCRS_AttackHitEvent
    {
        public AttackHitCommand command;
    }

    public struct LocalCRS_AttackHitBatchEvent
    {
        public AttackHitBatchCommand batch;
    }
}
