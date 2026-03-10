using Core.Core.Actor.CommendPipeline.Payload;
using Core.Core.Actor.Extensions;
using Core.Core.Attack;
using Core.Core.Entity;
using Core.Net.NetEventBus;
using Core.Net.NetEvent.ServerMessage;
using Mirror;
using Tools.Attributes;
using Tools.CommendPipeline.Commend;
using Tools.CommendPipeline.CommendDispatcher;
using Tools.CommendPipeline.CommendPipeline;

namespace Core.Core.Actor.CommendPipeline.Dispatcher
{
    /// <summary>
    /// 攻击业务命令分发器：
    /// 1) 分发到本地攻击管线频道；
    /// 2) 仅当 allowNetBroadcast=true 且当前是服务器时，广播网络同步命令。
    /// </summary>
    [CommendDispatcher]
    public sealed class ActorAttackCommendDispatcher : CommendDispatcher<ActorAttackPayload>
    {
        public override void OnDispatch(in Commend<ActorAttackPayload> commend)
        {
            var channel = GetChannel<PipelineCommend<ActorAttackPayload>>();
            channel.Enqueue(new PipelineCommend<ActorAttackPayload>
            {
                entity = commend.entity,
                payload = commend.payload
            });

            if (!commend.payload.allowNetBroadcast || !NetworkServer.active)
            {
                return;
            }

            if (!commend.entity.TryGetNetToken(out NetEntityToken token))
            {
                return;
            }

            NET_EVENTBUS.Broadcast(new STC_ActorAttackMessage
            {
                targetToken = token,
                hitInfo = commend.payload.hitInfo
            });
        }
    }
}