using Arch;
using UnityEngine;

namespace Core.Graph.PhysicsWrapper
{
    /// <summary>
    /// 简易刚体组件：累积外力，由受力系统在每帧消费并转化为速度。
    /// </summary>
    public struct RigidbodyComponent : IComponent
    {
        /// <summary>质量，单位：kg。质量<=0 时视为静态，不积分。</summary>
        public float Mass;

        /// <summary>待消费的合力，外部系统可以直接写入或累加。</summary>
        public Vector3 AccumulatedForce;

        /// <summary>是否在消费后自动清零 AccumulatedForce，默认开启。</summary>
        public bool AutoClearForces;

        public static RigidbodyComponent Default => new RigidbodyComponent
        {
            Mass = 1f,
            AccumulatedForce = Vector3.zero,
            AutoClearForces = true
        };
    }
}
