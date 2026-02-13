using Arch;
using UnityEngine;

namespace Core.Graph.PhysicsWrapper
{
    /// <summary>
    /// 重力配置组件。写在需要受重力影响的实体上。
    /// </summary>
    public struct GravityComponent:IComponent
    {
        /// <summary>重力方向与强度（默认 Unity 物理同款）。</summary>
        public Vector3 Gravity;

        /// <summary>全局缩放，便于不同角色差异化。</summary>
        public float GravityScale;

        /// <summary>贴地时保留的微小下压，避免离地抖动。</summary>
        public float GroundedGravity;

        /// <summary>是否启用。</summary>
        public bool Enabled;

        public static GravityComponent Default => new GravityComponent
        {
            Gravity = Physics.gravity, // 默认 (0,-9.81,0)
            GravityScale = 1f,
            GroundedGravity = -2f,
            Enabled = true
        };
    }
}
