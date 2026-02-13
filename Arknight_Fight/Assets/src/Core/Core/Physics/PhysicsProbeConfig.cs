using System;
using UnityEngine;

namespace Core.Graph.PhysicsWrapper
{
    /// <summary>
    /// 探测配置：描述胶囊体参数、采样距离与物理层。
    /// 仅做“环境采样”，不依赖刚体。
    /// </summary>
    [Serializable]
    public struct PhysicsProbeConfig
    {
        /// <summary>胶囊半径，单位：米。</summary>
        public float CapsuleRadius;

        /// <summary>胶囊总高度，单位：米。</summary>
        public float CapsuleHeight;

        /// <summary>皮肤厚度，避免采样点嵌入几何体。</summary>
        public float SkinWidth;

        /// <summary>用于地面/天花板检测的额外射线长度。</summary>
        public float VerticalCheckDistance;

        /// <summary>用于前向墙体检测的额外射线长度。</summary>
        public float ForwardCheckDistance;

        /// <summary>可允许的最大踏步高度。</summary>
        public float StepOffset;

        /// <summary>最大可站立坡度（角度）。</summary>
        public float SlopeLimit;

        /// <summary>碰撞层过滤。</summary>
        public LayerMask CollisionMask;

        /// <summary>查询触发器的策略，默认忽略。</summary>
        public QueryTriggerInteraction TriggerInteraction;

        public static PhysicsProbeConfig Default(LayerMask collisionMask)
        {
            return new PhysicsProbeConfig
            {
                CapsuleRadius = 0.4f,
                CapsuleHeight = 1.8f,
                SkinWidth = 0.02f,
                VerticalCheckDistance = 0.2f,
                ForwardCheckDistance = 0.2f,
                StepOffset = 0.3f,
                SlopeLimit = 45f,
                CollisionMask = collisionMask,
                TriggerInteraction = QueryTriggerInteraction.Ignore
            };
        }
    }
}
