using Core.Core.Attack.Common;
using Core.Net.Event.NetEvent.ClientMessage;
using Core.Net;

namespace Core.Net.Event.LocalEvent.Server
{
    /// <summary>
    /// 服务器收到客户端攻击命中请求后转成本地事件。
    /// </summary>
    public struct LocalSRC_AttackHitEvent
    {
        public AttackHitCommand command;
        public NetworkIdentifyToken identifyToken;
    }

    public struct LocalSRC_AttackHitBatchEvent
    {
        public AttackHitBatchCommand batch;
        public NetworkIdentifyToken identifyToken;
    }
}
