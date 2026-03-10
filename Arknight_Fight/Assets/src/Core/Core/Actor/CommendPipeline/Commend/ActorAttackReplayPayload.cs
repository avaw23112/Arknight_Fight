using Core.Core.Actor.Event;
using Core.Core.Attack;

namespace Core.Core.Actor.CommendPipeline.Payload
{
    /// <summary>
    /// 网络回放命令载荷。
    /// 客户端收到服务器广播后，先转为该命令，再由 Dispatcher 转成本地业务命令。
    /// </summary>
    public struct ActorAttackReplayPayload
    {
        public ActorSourceRef source;
        public NetEntityToken targetToken;
        public HitInfo hitInfo;
        public byte interruptLevel;
        public UnityEngine.Vector3 force;
        public UnityEngine.Vector3 hitPoint;
        public uint flags;
    }
}
