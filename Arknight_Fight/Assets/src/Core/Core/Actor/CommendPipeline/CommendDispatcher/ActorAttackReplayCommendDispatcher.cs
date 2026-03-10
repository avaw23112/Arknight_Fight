using Core.Core.Actor.CommendPipeline.Payload;
using Core.Core.Entity;
using LayerBase.DI;
using Tools.Attributes;
using Tools.CommendPipeline.Commend;
using Tools.CommendPipeline.CommendDispatcher;
using Tools.CommendPipeline.CommendPipeline;

namespace Core.Core.Actor.CommendPipeline.Dispatcher
{
    /// <summary>
    /// 网络回放命令分发器：
    /// 将网络 token 解析为本地实体后，转为本地攻击业务管线命令。
    /// </summary>
    [CommendDispatcher]
    public sealed class ActorAttackReplayCommendDispatcher : CommendDispatcher<ActorAttackReplayPayload>
    {
        private EntityManager entityManager;

        public override void OnDispatch(in Commend<ActorAttackReplayPayload> commend)
        {
            entityManager ??= service.GetService<EntityManager>();
            if (entityManager == null || !commend.payload.targetToken.IsValid)
            {
                return;
            }

            if (!entityManager.TryGetEntity(commend.payload.targetToken, out Arch.Core.Entity target))
            {
                return;
            }

            var channel = GetChannel<PipelineCommend<ActorAttackPayload>>();
            channel.Enqueue(new PipelineCommend<ActorAttackPayload>
            {
                entity = target,
                payload = new ActorAttackPayload
                {
                    source = Arch.Core.Entity.Null,
                    hitInfo = commend.payload.hitInfo,
                    interruptLevel = commend.payload.interruptLevel,
                    force = commend.payload.force,
                    hitPoint = commend.payload.hitPoint,
                    flags = commend.payload.flags,
                    allowNetBroadcast = false
                }
            });
        }
    }
}
