using UnityEngine;

namespace Core.Graph.Animation
{
    /// <summary>
    /// 每只脚挂载的地形探测组件：按 LOD 频率射线检测，缓存命中点与法线并提供 GroundValidity / Stability。
    /// </summary>
    public class FootProbe : MonoBehaviour
    {
        private static readonly RaycastHit[] rayHitBuffer = new RaycastHit[8];

        [Header("Refs")]
        [Tooltip("角色根（用于 LOD 距离判断）；默认为 Animator.transform。")]
        public Transform characterRoot;
        [Tooltip("检测起点（通常是脚踝）；为空则用当前 Transform。")]
        public Transform rayOrigin;

        [Header("Raycast")]
        public LayerMask groundMask = ~0;
        [Tooltip("射线向上偏移量。")]
        public float originOffset = 0.2f;
        [Tooltip("射线长度。")]
        public float rayLength = 0.6f;

        [Header("LOD 距离")]
        public float lod0Distance = 15f;
        public float lod1Distance = 30f;

        [Header("Ground Validity")]
        [Tooltip("脚底到命中点小于该值视为完全有效。")]
        public float closeDistance = 0.02f;
        [Tooltip("脚底到命中点大于该值视为无效。")]
        public float farDistance = 0.15f;
        [Tooltip("地面丢失时衰减速度。")]
        public float loseGroundDamp = 20f;

        [Header("Stability")]
        [Tooltip("坡度小于该角度视为稳定。")]
        public float stableSlopeDeg = 20f;
        [Tooltip("坡度大于该角度视为不稳定。")]
        public float maxSlopeDeg = 45f;
        [Tooltip("法线抖动允许角度，超过开始衰减。")]
        public float normalJitterDeg = 6f;
        [Tooltip("法线抖动影响权重。")]
        public float jitterWeight = 0.5f;
        [Tooltip("平滑时间常数。")]
        public float smoothTime = 0.08f;

        // 缓存输出
        public bool HasValidHit { get; private set; }
        public Vector3 HitPoint { get; private set; }
        public Vector3 HitNormal { get; private set; }
        public float GroundValidity { get; private set; }
        public float Stability { get; private set; }

        private Vector3 lastNormal = Vector3.up;
        private float targetGroundValidity;
        private float targetStability;
        private float gvVel;
        private float stVel;
        private int frameCounter;

        private Transform Root => characterRoot != null ? characterRoot : transform.root;
        private Transform Origin => rayOrigin != null ? rayOrigin : transform;

        private void Reset()
        {
            rayOrigin = transform;
            characterRoot = transform.root;
        }

        private void LateUpdate()
        {
            SampleGround();
            SmoothValues();
        }
 
        private void SampleGround()
        {
            Vector3 start = Origin.position + Vector3.up * originOffset;
            int hitCount = Physics.RaycastNonAlloc(
                start,
                Vector3.down,
                rayHitBuffer,
                rayLength,
                groundMask,
                QueryTriggerInteraction.Ignore);

            if (TryGetClosestGroundHit(hitCount, out var hit))
            {
                HasValidHit = true;
                HitPoint = hit.point;
                HitNormal = hit.normal.sqrMagnitude > 0.0001f ? hit.normal.normalized : Vector3.up;

                float dist = Mathf.Max(hit.distance - originOffset, 0f);
                targetGroundValidity = Mathf.InverseLerp(farDistance, closeDistance, dist);

                float slope = Vector3.Angle(HitNormal, Vector3.up);
                float slopeWeight = Mathf.InverseLerp(maxSlopeDeg, stableSlopeDeg, slope);

                float jitter = Vector3.Angle(HitNormal, lastNormal);
                float jitterFactor = Mathf.InverseLerp(normalJitterDeg * 2f, normalJitterDeg, jitter);

                targetStability = Mathf.Clamp01(Mathf.Lerp(slopeWeight, slopeWeight * jitterFactor, jitterWeight));
                lastNormal = HitNormal;
            }
            else
            {
                HasValidHit = false;
                targetGroundValidity = Mathf.MoveTowards(targetGroundValidity, 0f, Time.fixedDeltaTime * loseGroundDamp);
                targetStability = Mathf.MoveTowards(targetStability, 0f, Time.fixedDeltaTime * loseGroundDamp);
                HitPoint = Origin.position;
                HitNormal = Vector3.up;
            }
        }

        /// <summary>
        /// 过滤角色自身层级的碰撞体，返回最近地面命中。
        /// </summary>
        private bool TryGetClosestGroundHit(int hitCount, out RaycastHit closestHit)
        {
            closestHit = default;
            float closestDistance = float.MaxValue;
            bool found = false;
            Transform root = Root;

            for (int i = 0; i < hitCount; i++)
            {
                RaycastHit hit = rayHitBuffer[i];
                if (hit.collider == null)
                {
                    continue;
                }

                // 避免脚底射线命中角色自身 Collider。
                if (hit.collider.transform.IsChildOf(root))
                {
                    continue;
                }

                if (hit.distance >= closestDistance)
                {
                    continue;
                }

                closestDistance = hit.distance;
                closestHit = hit;
                found = true;
            }

            return found;
        }

        private void SmoothValues()
        {
            GroundValidity = Mathf.SmoothDamp(GroundValidity, targetGroundValidity, ref gvVel, smoothTime);
            Stability = Mathf.SmoothDamp(Stability, targetStability, ref stVel, smoothTime);
        }
    }
}
