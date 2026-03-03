using Unity.Mathematics.Geometry;
using UnityEngine;
using UnityEngine.Animations.Rigging;
using UnityEngine.Serialization;

namespace Core.Graph.Animation
{
    /// <summary>
    /// 基于旧 FootLock 判定的动画锁脚解算器，改用 Animation Rigging TwoBoneIK。
    /// 逻辑：沿用原 lockWeight 计算，仅替换为 TwoBoneIK target 的落位插值。
    /// </summary>
    [DefaultExecutionOrder(1000)] // 确保在大部分动画逻辑之后执行
    public class FootLockSolver : MonoBehaviour
    {
        private const string LeftPlantParam = "LeftFoot_Plant";
        private const string RightPlantParam = "RightFoot_Plant";
        private const float ProgressStep = 0.2f;

        [Header("Refs")]
        public Animator animator;
        public FootProbe leftProbe;
        public FootProbe rightProbe;
        [Tooltip("RigBuilder 组件，未赋值则自动在当前物体上查找")]
        public RigBuilder rigBuilder;
        
        
        [Header("Pelvis Compensation")]
        [Tooltip("角色骨盆 Transform（通常是 Hips/Pelvis 骨）")]
        public Transform pelvis;
        [Tooltip("可选：用于 Position Constraint 的目标，脚本会写入其位置")]
        public Transform pelvisTarget;
        [Tooltip("骨盆平滑时间")]
        public float pelvisSmoothTime = 0.05f;
        [Tooltip("骨盆水平方向最大补偿（米）")]
        public float pelvisMaxHorizontal = 0.08f;
        [Tooltip("骨盆竖直方向最大补偿（米）")]
        public float pelvisMaxVertical = 0.04f;
        public MultiPositionConstraint pelvisConstraint;

        [Header("Lock Settings")]
        [Tooltip("finalLock 的平滑时间")]
        public float lockSmoothTime = 0.05f;
        [Tooltip("有 RootMotion 时位置权重上限")]
        public float rootMotionPosWeightCap = 0.5f;
        
        [Tooltip("锁定判定阈值：lockWeight >= 该值时锁定锚点，避免抖动")]
        [Range(0f, 1f)] public float lockAnchorThreshold = 0.8f;
        [Range(0f, 1f)] public float unlockAnchorThreshold = 0.4f;
        [Tooltip("TwoBoneIK 的最小权重，防止权重接近 0 时看不到约束效果")]
        [Range(0f, 1f)] public float minIKWeight = 0.2f;
         public float smoothTime = 0.8f;
        [Tooltip("锁脚时是否将 Target/Hints 脱离角色层级（保持世界系不随身体旋转）")]
        public bool detachTargetsToWorld = true;
        [Tooltip("非锁定脚是否降低骨盆补偿权重")]
        public bool relaxSwingFoot = true;

        public float ankleHeight = 0.05f;

        [Header("Reachability")]
        [Tooltip("超出长度的软阈值比例，0.9 表示 90% 长度以内不衰减")]
        public float reachSoftRatio = 0.9f;
        [Tooltip("超出长度的硬阈值比例，1.1 表示 110% 长度完全失效")]
        public float reachHardRatio = 1.1f;

        [Header("Animation Rigging")]
        [Tooltip("不指定会自动创建一个空节点存放 IK 目标")]
        public Transform rigTargetsRoot;
        [Tooltip("左脚 TwoBoneIK 约束")]
        public TwoBoneIKConstraint leftTwoBoneIK;
        [Tooltip("右脚 TwoBoneIK 约束")]
        public TwoBoneIKConstraint rightTwoBoneIK;
        [Tooltip("勾选则自动创建 target/hint 并绑定到 TwoBoneIK")]
        public bool autoCreateTargets = true;

        [Header("Debug")]
        [Tooltip("进入/退出 IK、锁定进度与探测变化时输出 Debug.Log")]
        public bool debugLogging = false;

        private FootRuntime leftFoot;
        private FootRuntime rightFoot;
        private Vector3 pelvisBaseLocalPos;
        private Vector3 pelvisVel;

        // 内部状态：必须持久化
        private Vector3 _footAnchorPosFollowSpeed;

        private void Reset()
        {
            animator = GetComponent<Animator>();
        }

        private void Awake()
        {
            if (animator == null) animator = GetComponent<Animator>();
            if (rigBuilder == null) rigBuilder = GetComponent<RigBuilder>();
            if (pelvis != null) pelvisBaseLocalPos = pelvis.localPosition;
            PrepareRigEarly();
        }
        private void OnEnable()
        {
            PrepareRigEarly();
        }

        /// <summary>
        /// 在 Awake 里尽早创建 Target/Hints 并绑定约束，避免 RigBuilder 先构建到空引用。
        /// </summary>
        private void PrepareRigEarly()
        {
            if (animator == null || !animator.isHuman) return;

            leftFoot = BuildFootRuntime(AvatarIKGoal.LeftFoot, leftProbe, leftTwoBoneIK, HumanBodyBones.LeftUpperLeg, HumanBodyBones.LeftLowerLeg, HumanBodyBones.LeftFoot, LeftPlantParam);
            rightFoot = BuildFootRuntime(AvatarIKGoal.RightFoot, rightProbe, rightTwoBoneIK, HumanBodyBones.RightUpperLeg, HumanBodyBones.RightLowerLeg, HumanBodyBones.RightFoot, RightPlantParam);
            CachePlantParameters();
            EnsureRigTargets(ref leftFoot, "L");
            EnsureRigTargets(ref rightFoot, "R");
            DetachIfNeeded(leftFoot.footTarget);
            DetachIfNeeded(rightFoot.footTarget);

            // RigBuilder 可能已在 OnEnable 构建过，此处强制重建以保证新 Target 生效
            if (rigBuilder != null)
            {
                rigBuilder.Build();
            }
        }

        private void InitFeet()
        {
            if (animator == null || !animator.isHuman) return;
            if (leftFoot.foot != null && rightFoot.foot != null) return;

            leftFoot = BuildFootRuntime(AvatarIKGoal.LeftFoot, leftProbe, leftTwoBoneIK, HumanBodyBones.LeftUpperLeg, HumanBodyBones.LeftLowerLeg, HumanBodyBones.LeftFoot, LeftPlantParam);
            rightFoot = BuildFootRuntime(AvatarIKGoal.RightFoot, rightProbe, rightTwoBoneIK, HumanBodyBones.RightUpperLeg, HumanBodyBones.RightLowerLeg, HumanBodyBones.RightFoot, RightPlantParam);
            CachePlantParameters();
            EnsureRigTargets(ref leftFoot, "L");
            EnsureRigTargets(ref rightFoot, "R");
            
            if (rigBuilder != null)
            {
                rigBuilder.Build();
            }
        }

        private FootRuntime BuildFootRuntime(AvatarIKGoal goal, FootProbe probe, TwoBoneIKConstraint constraint, HumanBodyBones thigh, HumanBodyBones shin, HumanBodyBones foot, string plantParam)
        {
            var upper = animator.GetBoneTransform(thigh);
            var lower = animator.GetBoneTransform(shin);
            var footTf = animator.GetBoneTransform(foot);

            var runtime = new FootRuntime
            {
                goal = goal,
                probe = probe,
                constraint = constraint,
                thigh = upper,
                shin = lower,
                foot = footTf,
                plantParamName = plantParam,
                plantParamHash = Animator.StringToHash(plantParam),
                footTarget = constraint != null ? constraint.data.target : null,
                currentLockPos = footTf != null ? footTf.position : Vector3.zero,
                currentLockRot = footTf != null ? footTf.rotation : Quaternion.identity
            };

            runtime.upperLen = upper && lower ? Vector3.Distance(upper.position, lower.position) : 0.4f;
            runtime.lowerLen = lower && footTf ? Vector3.Distance(lower.position, footTf.position) : 0.4f;
            runtime.lockWeight = 0f;
            
            return runtime;
        }

        private void EnsureRigTargets(ref FootRuntime foot, string suffix)
        {
            if (!autoCreateTargets || foot.foot == null || foot.constraint == null) return;

            if (rigTargetsRoot == null)
            {
                var rootGo = new GameObject("RigTargets");
                rigTargetsRoot = rootGo.transform;
            }

            if (foot.footTarget == null)
            {
                var targetGo = new GameObject($"Foot_IK_Target_{suffix}");
                foot.footTarget = targetGo.transform;
                foot.footTarget.SetParent(rigTargetsRoot, false);
            }


            // 初始落位：当前脚位置/旋转
            foot.currentLockPos = foot.foot.position;
            foot.currentLockRot = foot.foot.rotation;
            foot.footTarget.position = foot.currentLockPos;
            foot.footTarget.rotation = foot.currentLockRot;

            DetachIfNeeded(foot.footTarget);

            var data = foot.constraint.data;
            data.target = foot.footTarget;
            data.targetPositionWeight = 1f;
            data.targetRotationWeight = 1f;
            foot.constraint.data = data;
            foot.constraint.weight = Mathf.Max(foot.lockWeight, minIKWeight);
            //Debug.Log($"foot.constraint.weight :{foot.constraint.weight}");
        }

        private void DetachIfNeeded(Transform t)
        {
            if (t == null || !detachTargetsToWorld) return;
            bool isUnderAnimator = animator != null && t.IsChildOf(animator.transform);
            if (!isUnderAnimator) return;

            var pos = t.position;
            var rot = t.rotation;
            t.SetParent(rigTargetsRoot != null ? rigTargetsRoot : null, true);
            t.position = pos;
            t.rotation = rot;
        }

        private void CachePlantParameters()
        {
            CacheParamExistence(ref leftFoot);
            CacheParamExistence(ref rightFoot);
        }

        private void OnAnimatorIK(int layerIndex)
        {
            if (animator == null || !animator.isHuman) return;

            if (leftFoot.foot == null || rightFoot.foot == null) InitFeet();

            SolveFoot(ref leftFoot);
            SolveFoot(ref rightFoot);

            UpdatePelvisTarget();
        }

        private void CacheParamExistence(ref FootRuntime foot)
        {
            foot.hasPlantParam = false;
            if (animator == null) return;
            foreach (var p in animator.parameters)
            {
                if (p.nameHash == foot.plantParamHash)
                {
                    foot.hasPlantParam = true;
                    Debug.Log($"{foot.foot.gameObject.name} : has plantParamHash {foot.plantParamName}");
                    return;
                }
            }
            Debug.Log($"{foot.foot.gameObject.name} : no has plantParamHash {foot.plantParamName}");
        }
        private void SolveFoot(ref FootRuntime foot)
        {
            if (foot.foot == null || foot.probe == null) return;

            float plant = foot.hasPlantParam ? Mathf.Clamp01(animator.GetFloat(foot.plantParamHash)) : 1f;
            //Debug.Log($"{foot.foot.gameObject.name} : plant {plant}");
            float ground = foot.probe.GroundValidity;
            //Debug.Log($"{foot.foot.gameObject.name} : ground {ground}");
            float stability = foot.probe.Stability;
            //Debug.Log($"{foot.foot.gameObject.name} : stability {stability}");
            float reach = 1f;//ComputeReachability(foot);
            //Debug.Log($"{foot.foot.gameObject.name} : reach {reach}");
            
            float targetLock = Mathf.Clamp01(((reach + stability)*0.5f) * ground * plant);
            foot.lockWeight = Mathf.SmoothDamp(foot.lockWeight, targetLock, ref foot.lockVel, lockSmoothTime);
            //Debug.Log($"{foot.foot.gameObject.name} : targetLock {targetLock}");

            // RootMotion 位置上限（在锁定后再叠加位置回传）
            bool limitPos = animator.hasRootMotion && animator.applyRootMotion;
            float posWeight = limitPos ? Mathf.Min(foot.lockWeight, rootMotionPosWeightCap) : foot.lockWeight;

            // 基础动画落点
            Vector3 animatedPos = foot.foot.position;
            Quaternion animatedRot = foot.foot.rotation;

            Vector3 targetPos = animatedPos;
            Quaternion targetRot = animatedRot;

            if (foot.probe.HasValidHit)
            {
                targetPos = Vector3.Lerp(animatedPos, foot.probe.HitPoint, posWeight);
                var align = Quaternion.FromToRotation(Vector3.up, foot.probe.HitNormal);
                targetRot = Quaternion.Slerp(animatedRot, align * animatedRot, posWeight);
            }

            if (foot.constraint != null)
            {
                // TwoBoneIK：未锁定时跟随脚骨，锁定时固定锚点
                UpdateRigTarget(ref foot, foot.foot.position, foot.foot.rotation, targetPos, targetRot);
            }

            if (debugLogging)
            {
                LogFootState(ref foot, targetLock, plant, ground, reach, stability, limitPos, posWeight, targetPos);
            }
        }

        /// <param name="followPos">未锁定时跟随的脚骨位置</param>
        /// <param name="followRot">未锁定时跟随的脚骨旋转</param>
        /// <param name="desiredPos">进入锁定时记录的落点（探测/根运动混合）</param>
        /// <param name="desiredRot">进入锁定时记录的朝向</param>
        private void UpdateRigTarget(ref FootRuntime foot, Vector3 followPos, Quaternion followRot, Vector3 desiredPos, Quaternion desiredRot)
        {
            bool enteringLock = !foot.anchorLocked && foot.lockWeight >= lockAnchorThreshold;
            bool leavingLock = foot.anchorLocked && foot.lockWeight <= unlockAnchorThreshold;

            if (enteringLock)
            {
                foot.anchorLocked = true;
                foot.anchorPos = desiredPos;
                foot.anchorRot = desiredRot;
            }
            else if (leavingLock)
            {
                foot.anchorLocked = false;
            }

            if (foot.anchorLocked)
            {
                foot.currentLockPos = foot.anchorPos + new Vector3(0,ankleHeight,0);
                foot.currentLockRot = foot.anchorRot;
            }
            else
            {
                foot.currentLockPos = followPos;
                foot.currentLockRot = followRot;
            }
            
            foot.footTarget.position = Vector3.Lerp(foot.footTarget.position,foot.currentLockPos,smoothTime);
            foot.footTarget.rotation = Quaternion.Lerp(foot.footTarget.rotation, foot.currentLockRot, smoothTime) ;
        }

        private void UpdatePelvisTarget()
        {
            if (pelvis == null && pelvisTarget == null) return;

            // 计算权重：锁定脚取 lockWeight，未锁定或摆动时可降权
            float wL = (leftFoot.anchorLocked ? leftFoot.lockWeight : 0f);
            float wR = (rightFoot.anchorLocked ? rightFoot.lockWeight : 0f);

            if (relaxSwingFoot)
            {
                if (!leftFoot.anchorLocked) wL = 0f;
                if (!rightFoot.anchorLocked) wR = 0f;
            }

            if (wL <= 0f && wR <= 0f)
            {
                // 回到基准位置
                Vector3 basePos = pelvis.transform.position;
                MovePelvisTo(basePos);
                return;
            }
            
            Vector3 current = pelvis != null ? pelvis.position : pelvisTarget.position;
            
            //让胯骨移动到更有支持力的部分，模拟物理支撑
            float w_diff = wL - wR;
            float lerp_factor = w_diff > 0 ? w_diff : 1 - Mathf.Abs(w_diff) ;
            Vector3 targetPos = Vector3.Lerp(leftFoot.anchorPos, rightFoot.anchorPos, lerp_factor * 0.5f);
            targetPos = new Vector3(targetPos.x,current.y, targetPos.z);
            
            // 限制位移
            Vector3 delta = targetPos - current;
            Vector3 horiz = Vector3.ProjectOnPlane(delta, Vector3.up);
            float horizMag = horiz.magnitude;
            if (horizMag > pelvisMaxHorizontal)
                horiz = horiz.normalized * pelvisMaxHorizontal;

            float vert = Mathf.Clamp(delta.y, -pelvisMaxVertical, pelvisMaxVertical);
            Vector3 clamped = horiz + Vector3.up * vert;
            Vector3 clampedTarget = current + clamped;
            
            MovePelvisTo(clampedTarget);
        }

        private void MovePelvisTo(Vector3 worldPos)
        {
            if (pelvisTarget != null)
            {
                pelvisTarget.position =  Vector3.Lerp(pelvisTarget.position ,worldPos,smoothTime) ;;
            }
        }

        private void RotaPelvisTo(Quaternion worldRot)
        {
            if (pelvisTarget != null) pelvisTarget.rotation = worldRot;
        }

        private float ComputeReachability(in FootRuntime foot)
        {
            if (foot.thigh == null || foot.foot == null) return 1f;

            Vector3 hip = foot.thigh.position;
            Vector3 target = foot.probe.HasValidHit ? foot.probe.HitPoint : foot.foot.position;

            float d = Vector3.Distance(hip, target);
            float max = foot.upperLen + foot.lowerLen;
            float soft = max * reachSoftRatio;
            float hard = max * reachHardRatio;

            if (d <= soft) return 1f;
            if (d >= hard) return 0f;
            return Mathf.InverseLerp(hard, soft, d);
        }

        private void LogFootState(ref FootRuntime foot, float targetLock, float plant, float ground, float reach, float stability, bool limitPos, float posWeight, Vector3 targetPos)
        {
            bool hasHit = foot.probe != null && foot.probe.HasValidHit;
            if (hasHit != foot.lastHasValidHit)
            {
                Debug.Log($"{FootName(foot.goal)} ProbeHit -> {hasHit} pos={targetPos:F3} normal={foot.probe?.HitNormal}");
                foot.lastHasValidHit = hasHit;
            }

            bool nowLocked = foot.lockWeight >= lockAnchorThreshold;
            bool nowReleased = foot.lockWeight <= unlockAnchorThreshold && targetLock <= lockAnchorThreshold;

            if (nowLocked && !foot.isLocked)
            {
                foot.isLocked = true;
                foot.lastLoggedLockPoint = targetPos;
                Debug.Log($"{FootName(foot.goal)} FootLock ENGAGED w={foot.lockWeight:F2} posWeight={posWeight:F2} plant={plant:F2} ground={ground:F2} reach={reach:F2} stability={stability:F2} limitPos={limitPos} at {targetPos}");
            }
            else if (nowReleased && foot.isLocked)
            {
                foot.isLocked = false;
                Debug.Log($"{FootName(foot.goal)} FootLock RELEASE w={foot.lockWeight:F2} targetLock={targetLock:F2} lastPos={foot.lastLoggedLockPoint}");
            }
            else if (!foot.isLocked && foot.lockWeight > 0f)
            {
                int bucket = Mathf.FloorToInt(foot.lockWeight / ProgressStep);
                if (bucket > foot.lastProgressBucket)
                {
                    foot.lastProgressBucket = bucket;
                    Debug.Log($"{FootName(foot.goal)} FootLock LOCKING w={foot.lockWeight:F2} plant={plant:F2} ground={ground:F2} reach={reach:F2} stability={stability:F2}");
                }
            }
        }

        private static string FootName(AvatarIKGoal goal)
        {
            return goal == AvatarIKGoal.LeftFoot ? "LeftFoot" : "RightFoot";
        }

        private class FootRuntime
        {
            public AvatarIKGoal goal;
            public FootProbe probe;
            public TwoBoneIKConstraint constraint;
            public Transform footTarget;
            public Transform thigh;
            public Transform shin;
            public Transform foot;
            public float upperLen;
            public float lowerLen;
            public float lockWeight;
            public float lockVel;
            public string plantParamName;
            public int plantParamHash;
            public bool hasPlantParam;
            public bool isLocked;
            public bool lastHasValidHit;
            public Vector3 lastLoggedLockPoint;
            public int lastProgressBucket;
            public Vector3 currentLockPos;
            public Quaternion currentLockRot;
            public bool anchorLocked;
            public Vector3 anchorPos;
            public Quaternion anchorRot;
        }
    }
}
