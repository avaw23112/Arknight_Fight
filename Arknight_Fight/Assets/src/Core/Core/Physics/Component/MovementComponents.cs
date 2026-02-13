using Arch;
using UnityEngine;

namespace Core.Graph.PhysicsWrapper
{
    /// <summary>
    /// 输入层：本帧希望的“期望速度”或位移意图（世界坐标）。
    /// 由输入/AI/技能写入，物理解算系统消费后会清空或覆盖。
    /// </summary>
    public struct DesiredMoveComponent:IComponent
    {
        /// <summary>期望的线速度，单位 m/s。</summary>
        public Vector3 DesiredVelocity;
    }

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
