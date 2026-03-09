using Arch.Core;
using Tools.CommendPipeline.CommendChannel;

namespace Tools.CommendPipeline.Commend
{
    public struct Commend<T> : IEntityTargetCommend where T : struct
    {
        public Entity entity;
        public ulong frame;
        public T payload;

        public readonly Entity TargetEntity => entity;
    }
}
