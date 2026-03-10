using Arch.Core;
using Core.Core.Actor.Event;
using UnityEngine;

namespace Core.Core.Actor.CommendPipeline.Payload
{
    /// <summary>
    /// 攻击业务命令载荷。
    /// allowNetBroadcast 仅用于 Dispatcher 的网络同步决策。
    /// </summary>
    public struct ActorAttackPayload
    {
        public Arch.Core.Entity source;
        public HitInfo hitInfo;
        public byte interruptLevel;
        public Vector3 force;
        public Vector3 hitPoint;
        public uint flags;
        public bool allowNetBroadcast;
    }
}
