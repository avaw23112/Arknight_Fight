using Arch;

namespace Core.Graph.PhysicsWrapper
{
    /// <summary>
    /// ECS 组件：挂载探测配置与采样结果。
    /// </summary>
    public struct PhysicsProbeComponent :IComponent
    {
        public PhysicsProbeConfig Config;
    }

    public struct PhysicsContactComponent:IComponent
    {
        public PhysicsContactState State;
    }
}
