using UnityEngine;

namespace Core.Graph.PhysicsWrapper
{
    /// <summary>
    /// 探测配置：描述胶囊参数、接地阈值、采样距离和碰撞层。
    /// </summary>
    public struct PhysicsProbeConfig
    {
        /// <summary>胶囊中心（本地空间，相对角色 Position）。</summary>
        public Vector3 CapsuleCenter;

        /// <summary>胶囊半径（米）。</summary>
        public float CapsuleRadius;

        /// <summary>胶囊总高度（米）。</summary>
        public float CapsuleHeight;

        /// <summary>皮肤宽度，避免采样点嵌入几何体。</summary>
        public float SkinWidth;

        /// <summary>地面/天花板采样的额外检测距离。</summary>
        public float VerticalCheckDistance;

        /// <summary>
        /// 接地阈值（米）：仅当 GroundDistance 小于该值时才认为“接地”。
        /// 用于避免“命中在很远距离也算接地”导致重力看起来失效。
        /// </summary>
        public float GroundedDistanceThreshold;

        /// <summary>前向墙体采样的额外检测距离。</summary>
        public float ForwardCheckDistance;

        /// <summary>可允许的最大踏步高度。</summary>
        public float StepOffset;

        /// <summary>最大可站立坡度（角度）。</summary>
        public float SlopeLimit;

        /// <summary>碰撞层过滤。</summary>
        public LayerMask CollisionMask;
        public LayerMask GroundMask;
        public LayerMask CeilingMask;
        public LayerMask WallMask;
        public LayerMask StepMask;

        /// <summary>触发器查询策略。</summary>
        public QueryTriggerInteraction TriggerInteraction;

        /// <summary>
        /// 需要忽略的自身 Collider 实例 ID。
        /// 0 表示不启用忽略。
        /// </summary>
        public int IgnoreColliderInstanceId;

        public static PhysicsProbeConfig Default(LayerMask collisionMask)
        {
            return new PhysicsProbeConfig
            {
                CapsuleCenter = Vector3.zero,
                CapsuleRadius = 0.4f,
                CapsuleHeight = 1.8f,
                SkinWidth = 0.02f,
                VerticalCheckDistance = 0.2f,
                GroundedDistanceThreshold = 0.05f,
                ForwardCheckDistance = 0.2f,
                StepOffset = 0.3f,
                SlopeLimit = 45f,
                CollisionMask = collisionMask,
                GroundMask = collisionMask,
                CeilingMask = collisionMask,
                WallMask = collisionMask,
                StepMask = collisionMask,
                TriggerInteraction = QueryTriggerInteraction.Ignore,
                IgnoreColliderInstanceId = 0
            };
        }
    }
}
