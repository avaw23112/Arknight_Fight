using Arch;
using Core.Core.Actor.CommendPipeline.Payload;
using Core.Core.Actor.Event;
using Core.Core.Actor.Extensions;
using Core.Core.Attack;
using Core.Core.Entity;
using Core.Core.Manager;
using Core.Net.NetEventBus;
using Core.Net.Event.NetEvent.ClientMessage;
using Core.Net.NetEvent.ServerMessage;
using LayerBase.DI;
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
        private EntityManager entityManager;
        private CharacterManager characterManager;

        public override void OnDispatch(in Commend<ActorAttackPayload> commend)
        {
            var channel = GetChannel<PipelineCommend<ActorAttackPayload>>();
            channel.Enqueue(new PipelineCommend<ActorAttackPayload>
            {
                entity = commend.entity,
                payload = commend.payload
            });

            if (!commend.payload.allowNetBroadcast)
            {
                return;
            }

            entityManager ??= service.GetService<EntityManager>();
            characterManager ??= service.GetService<CharacterManager>();
            if (entityManager == null || !entityManager.TryGetToken(commend.entity, out NetEntityToken token))
            {
                return;
            }

            ActorSourceRef sourceRef = BuildSourceRef(commend.payload.source);
            NET_EVENTBUS.SendToServerOrBroadCast(
                new STC_ActorAttackMessage
                {
                    source = sourceRef,
                    targetToken = token,
                    hitInfo = commend.payload.hitInfo,
                    interruptLevel = commend.payload.interruptLevel,
                    force = commend.payload.force,
                    hitPoint = commend.payload.hitPoint,
                    flags = commend.payload.flags
                },
                new CTS_ActorAttackMessage
                {
                    source = sourceRef,
                    targetToken = token,
                    hitInfo = commend.payload.hitInfo,
                    interruptLevel = commend.payload.interruptLevel,
                    force = commend.payload.force,
                    hitPoint = commend.payload.hitPoint,
                    flags = commend.payload.flags
                });
        }

        private ActorSourceRef BuildSourceRef(Arch.Core.Entity source)
        {
            if (!source.isVaild())
            {
                return default;
            }

            if (characterManager != null &&
                characterManager.TryGetIdentifyByEntity(source, out var characterToken))
            {
                return ActorSourceRef.FromCharacter(characterToken);
            }

            if (entityManager != null &&
                entityManager.TryGetToken(source, out NetEntityToken entityToken))
            {
                return ActorSourceRef.FromEntityToken(entityToken);
            }

            return default;
        }
    }
}
