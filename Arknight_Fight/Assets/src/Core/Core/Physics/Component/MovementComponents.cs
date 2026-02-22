using Arch;
using UnityEngine;

namespace Core.Graph.PhysicsWrapper
{
    /// <summary>
    /// 物理层：当前累计的速度（世界坐标），用于积分求位移。
    /// 由物理解算写入，其他系统只读。
    /// </summary>
    public struct KinematicVelocityComponent:IComponent
    {
        public Vector3 Velocity;
    }

    /// <summary>
    /// 物理解算输出的位移量（世界坐标）。写入 Transform/PositionComponent 后可清空。
    /// </summary>
    public struct KinematicDeltaComponent:IComponent
    {
        public Vector3 Delta;
    }
}
