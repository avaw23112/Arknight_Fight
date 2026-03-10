using Arch;
using Core.Core.BuffV2.Event;
using Core.Core.BuffV2.Service;
using Tools.CommendPipeline.CommendPipeline;
using UnityEngine.Scripting;

namespace Core.Core.BuffV2.Commend
{
    internal sealed class BuffApplyCommendPipeline : CommendPipeline<BuffApplyPayload>
    {
        private readonly IBuffFacade facade;

        public BuffApplyCommendPipeline(IBuffFacade facade)
        {
            this.facade = facade;
        }

        protected override void Run(BuffApplyPayload value, Arch.Core.Entity entity)
        {
            facade.TryApply(
                new LocalBuffApplyRequest(
                    entity,
                    value.source,
                    value.templateId,
                    value.stackDelta,
                    value.durationOverride),
                out _);
        }
    }
    

    internal sealed class BuffRemoveCommendPipeline : CommendPipeline<BuffRemovePayload>
    {
        private readonly IBuffFacade facade;

        public BuffRemoveCommendPipeline(IBuffFacade facade)
        {
            this.facade = facade;
        }

        protected override void Run(BuffRemovePayload value, Arch.Core.Entity entity)
        {
            facade.TryRemove(new LocalBuffRemoveRequest(entity, value.instanceId, value.reason));
        }
    }
    

    internal sealed class BuffEventCommendPipeline : CommendPipeline<BuffEventPayload>
    {
        private readonly IBuffFacade facade;

        public BuffEventCommendPipeline(IBuffFacade facade)
        {
            this.facade = facade;
        }

        protected override void Run(BuffEventPayload value, Arch.Core.Entity entity)
        {
            var context = value.ToContext(entity);
            facade.RaiseEvent(in context);
        }
    }
}
