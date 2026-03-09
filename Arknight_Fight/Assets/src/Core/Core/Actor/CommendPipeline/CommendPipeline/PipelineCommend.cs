using Arch.Core;
using Tools.CommendPipeline.CommendChannel;

namespace Tools.CommendPipeline.CommendPipeline
{
    public struct PipelineCommend<T> : IEntityTargetCommend where T : struct
    {
        public Entity entity;
        public T payload;

        public readonly Entity TargetEntity => entity;
    }
}
