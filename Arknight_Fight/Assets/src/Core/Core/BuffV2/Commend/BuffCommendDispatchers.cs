using Tools.Attributes;
using Tools.CommendPipeline.Commend;
using Tools.CommendPipeline.CommendDispatcher;
using Tools.CommendPipeline.CommendPipeline;

namespace Core.Core.BuffV2.Commend
{
    [CommendDispatcher]
    public sealed class BuffApplyCommendDispatcher : CommendDispatcher<BuffApplyPayload>
    {
        public override void OnDispatch(in Commend<BuffApplyPayload> commend)
        {
            var channel = GetChannel<PipelineCommend<BuffApplyPayload>>();
            channel.Enqueue(new PipelineCommend<BuffApplyPayload>
            {
                entity = commend.entity,
                payload = commend.payload
            });
        }
    }

    [CommendDispatcher]
    public sealed class BuffRemoveCommendDispatcher : CommendDispatcher<BuffRemovePayload>
    {
        public override void OnDispatch(in Commend<BuffRemovePayload> commend)
        {
            var channel = GetChannel<PipelineCommend<BuffRemovePayload>>();
            channel.Enqueue(new PipelineCommend<BuffRemovePayload>
            {
                entity = commend.entity,
                payload = commend.payload
            });
        }
    }

    [CommendDispatcher]
    public sealed class BuffEventCommendDispatcher : CommendDispatcher<BuffEventPayload>
    {
        public override void OnDispatch(in Commend<BuffEventPayload> commend)
        {
            var channel = GetChannel<PipelineCommend<BuffEventPayload>>();
            channel.Enqueue(new PipelineCommend<BuffEventPayload>
            {
                entity = commend.entity,
                payload = commend.payload
            });
        }
    }
}
