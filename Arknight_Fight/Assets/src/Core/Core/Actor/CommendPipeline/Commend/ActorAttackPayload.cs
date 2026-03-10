using Core.Core.Actor.Event;

namespace Core.Core.Actor.CommendPipeline.Payload
{
    /// <summary>
    /// 攻击业务命令载荷。
    /// allowNetBroadcast 仅用于 Dispatcher 的网络同步决策。
    /// </summary>
    public struct ActorAttackPayload
    {
        public HitInfo hitInfo;
        public bool allowNetBroadcast;
    }
}
