using Core.Entity;
using Core.Entity.State;
using Core.Graph.Camera.Mono;
using UnityEngine;

namespace Core.Graph.Camera
{
    /// <summary>
    /// 纯展示层的原地转身驱动：
    /// - 上半身扭转由 Animation Rig 负责，这里只处理转身动画触发与身体朝向对齐。
    /// - 不反馈任何数据到数据层。
    /// </summary>
    public class TurnInPlaceDriver : MonoBehaviour
    {
        [Header("Refs")]
        public Transform bodyYawRoot;
        public BodyCollector bodyCollectorFallback;
        [Tooltip("角色Animator（用于根运动读取）。")]
        public Animator animator;

        [Header("Clips")]
        public string turnLeftKey = "TurnL_90";
        public string turnRightKey = "TurnR_90";
        [Tooltip("使用带根运动的转身动画（只应用旋转，默认不叠加位移）。")]
        public bool useRootMotionTurn = true;
        [Tooltip("如需叠加动画位移到角色，开启此选项。默认关闭以免影响移动逻辑。")]
        public bool applyRootMotionPosition = false;

        [Header("Angles")]
        public float followReleaseAngle = 5f;

        public float turnMaxStepDeg = 120f;
        public float turnStepDeg = 72.5f;         // 每次希望覆盖的角度
        public float turnThreshold = 25f;

        [Header("Speeds")]
        [Tooltip("非 RootMotion 转身时，代码对齐身体的速度（度/秒）。")]
        public float bodyTurnSpeed = 540f;
        
        [Header("Timing")]
        public float turnBlend = 0.1f;
        public float nonRootTurnDuration = 0.2f; // 平滑时间常数，基于当前动画时长更新
        public float turnDuration = 0.2f;
        public float turnLimitTime = 0.3f;

        private float lastTurnTime = -999f;
        private float lastTurnYaw = float.NaN;   // 记录上次触发转身动画的朝向
        private float lastViewYaw = float.NaN;    // 用于估算角速度
        private float turnStepTolerance = 5f;
        
        private float bodyYawVel;                  // SmoothDamp 角速度缓存
        private float nonRootTurnEndTime = -999f;  // 非 RootMotion 动画结束时间点

        // 缓存动画长度用于计算速度倍率
        private AnimationClip turnLeftClip;
        private AnimationClip turnRightClip;
        
        // 内部状态：必须持久化
        private float _yawUnwrappedDeg; // 展开角（连续）
        private float _yawVelDegPerSec; // SmoothDamp 速度状态（度/秒）
        private int _followYawDir;      // 跟随方向锁定：-1 / +1

        private void Awake()
        {
            if (animator != null)
            {
                // 开启 Animator RootMotion 生成，但由本脚本手动应用
                animator.applyRootMotion = true;

                // 预取转身片段引用
                var clips = animator.runtimeAnimatorController != null
                    ? animator.runtimeAnimatorController.animationClips
                    : null;
                if (clips != null)
                {
                    foreach (var clip in clips)
                    {
                        if (clip == null) continue;
                        if (clip.name == turnLeftKey) turnLeftClip = clip;
                        else if (clip.name == turnRightKey) turnRightClip = clip;
                    }
                }
            }
        }

        /// <summary>根据视角朝向驱动转身展示（外部每帧调用）。</summary>
        public void ApplyViewState(in ViewState view, Character character, float deltaTime, bool isIdle = false)
        {
            if (character == null || animator == null)
            {
                return;
            }
            
            float pelvisYaw = ShortestAngle(GetPelvisYaw());

            float viewYawVel = 0f;
            if (!float.IsNaN(lastViewYaw))
            {
                viewYawVel = ShortestAngle(view.yaw - lastViewYaw) / Mathf.Max(deltaTime, 0.0001f);
            }
            lastViewYaw = view.yaw;
            
            // 初始化触发参考
            if (float.IsNaN(lastTurnYaw))
            {
                lastTurnYaw = pelvisYaw;
                _yawUnwrappedDeg = pelvisYaw;
                _yawVelDegPerSec = 0f;
                _followYawDir = 0;
            }

            float delta = ShortestAngle(view.yaw - pelvisYaw);
            float absDelta = Mathf.Abs(delta);
            float deltaSinceLast = ShortestAngle(view.yaw - lastTurnYaw);
            float absDeltaSinceLast = Mathf.Abs(deltaSinceLast);
            float turnStepDegLimited = (turnStepDeg - turnStepTolerance);
            
            if (!isIdle)
            {
                lastTurnYaw = view.yaw;
                SetBodyYaw(view.yaw);
                return;
            }
            
            if (absDelta >= -0.1 && absDelta <= 0.1)
            {
                return;
            }
            // 小角度：由 Animation Rig 处理上半身，这里只做微调跟随
            // 这部分的目的是在正常转体前提前转体，减少正常转体需要的旋转量，效果更真实
            if (absDelta <= turnThreshold && absDeltaSinceLast < turnStepDegLimited)
            { 
                //Debug.Log($"absDelta : {absDelta}");
                FollowRelease(in view, pelvisYaw, deltaTime);
                return;
            }
            
            // 正常角度：播放转向动画并插值转体
            // 这部分的目的是让角色转体到一定角度就播转体动画
            if (absDeltaSinceLast >= turnStepDegLimited)
            {
                //Debug.Log($"ViewState {view.yaw} : pelvisYaw {pelvisYaw}:lastTurnYaw {lastTurnYaw}");
                //Debug.Log($"deltaSinceLast {deltaSinceLast} :turnStepDeg {turnStepDeg - turnStepTolerance}");
                
                int stepDir = view.yawDir != 0 ? view.yawDir : (deltaSinceLast >= 0f ? 1 : -1);
                _followYawDir = stepDir;
                if (!Mathf.Approximately(Mathf.Sign(_yawVelDegPerSec), stepDir))
                {
                    _yawVelDegPerSec = 0f;
                }
                lastTurnYaw = ShortestAngle(lastTurnYaw + stepDir * turnStepDeg);
                
                // 让动画速度跟随输入角速度，减少“拖影/抽搐”
                float clipLen = 1f;
                if (stepDir > 0 && turnRightClip != null) clipLen = turnRightClip.length;
                else if (stepDir < 0 && turnLeftClip != null) clipLen = turnLeftClip.length;
                float clipAngularSpeed = turnStepDeg / Mathf.Max(clipLen, 0.0001f); // 度/秒
                float desiredSpeed = Mathf.Abs(viewYawVel) / Mathf.Max(clipAngularSpeed, 0.0001f);
                desiredSpeed = Mathf.Clamp(desiredSpeed, 0.75f, 3f);
                
                //避免动画在转体时多次重复播放
                //只在Idle时才播放转身动画
                if (isIdle && Time.time - lastTurnTime > turnLimitTime)
                {
                    lastTurnTime = Time.time;
                    string key = stepDir > 0 ? turnRightKey : turnLeftKey;
                    character.AnimationController.CrossfadeStateImmediately(0, key, turnBlend, speed: desiredSpeed);
                }

                // 非 RootMotion：更新平滑时间常数，让对齐速度跟随当前动画节奏
                if (!useRootMotionTurn)
                {
                    nonRootTurnDuration = Mathf.Max((clipLen / desiredSpeed) * turnDuration, 0.05f);
                }
            }

            // 身体朝向对齐：非 RootMotion 模式才用代码对齐；RootMotion 模式旋转在 OnAnimatorMove 应用
           if (!useRootMotionTurn)
           {
               // 突发大角度：直接进行暴力插值转体转体，减少正常转体需要的转移量，效果更真实
               if (Mathf.Abs(deltaSinceLast) >= (turnMaxStepDeg - turnStepTolerance))
               {
                   float burstDir = _followYawDir != 0 ? _followYawDir : (view.yawDir != 0 ? view.yawDir : Mathf.Sign(deltaSinceLast));
                   float yaw = LerpAngleDirected(lastTurnYaw,view.yaw,0.9f,burstDir);
                   lastTurnYaw = yaw;
                   SetBodyYaw(yaw);
               }
               // 正常情况下平滑转体
               else
               {
                   SyncUnwrappedToWrapped(
                       pelvisYaw,                   // newWrappedDeg：外部给的当前角（截断语义）
                       ref _yawUnwrappedDeg,       // currentUnwrappedDeg：内部展开角（会被同步）
                       ref _yawVelDegPerSec,       // currentVelocity：速度状态（必要时清零）
                       true // resetVelocity：是否清零速度
                   );
                   
                   // 持续跟随当前视角，用 SmoothDampAngle 平滑对齐，避免分段滞后
                   float smoothTime = Mathf.Max(nonRootTurnDuration, 0.05f);
                   float directedSign = _followYawDir != 0 ? _followYawDir : (view.yawDir != 0 ? view.yawDir : Mathf.Sign(_yawVelDegPerSec));
                   if (Mathf.Approximately(directedSign, 0f))
                   {
                       directedSign = Mathf.Sign(ShortestAngle(lastTurnYaw - pelvisYaw));
                   }

                   float yaw = SmoothDampAngleDirected(
                       ref _yawUnwrappedDeg,
                       lastTurnYaw,
                       ref _yawVelDegPerSec,
                       smoothTime,
                       directedSign,
                       Mathf.Abs(bodyTurnSpeed));
                   //float yaw = Mathf.SmoothDampAngle(pelvisYaw, lastTurnYaw, ref bodyYawVel, smoothTime, bodyTurnSpeed * view.yawDir);
                   SetBodyYaw(yaw);
                   //Debug.Log($"Follow :yaw {yaw} pelvisYaw {pelvisYaw}:lastTurnYaw {lastTurnYaw}");
               }
           }
        }

        private void FollowRelease(in ViewState view, float currentYaw, float deltaTime)
        {
            float delta = ShortestAngle(view.yaw - currentYaw);
            if (Mathf.Abs(delta) < followReleaseAngle)
            {
                float newYaw = Mathf.MoveTowardsAngle(currentYaw, view.yaw , bodyTurnSpeed * 0.5f * deltaTime * view.yawDir);
                SetBodyYaw(newYaw);
            }
        }

        private float GetPelvisYaw()
        {
            Transform t = bodyCollectorFallback != null && bodyCollectorFallback.Pelvis != null
                ? bodyCollectorFallback.Pelvis
                : (bodyYawRoot != null ? bodyYawRoot : transform);
            return t.eulerAngles.y;
        }

        private void SetBodyYaw(float yawDeg)
        {
            var target = bodyYawRoot != null ? bodyYawRoot : transform;
            var e = target.eulerAngles;
            e.y = yawDeg;
            target.rotation = Quaternion.Euler(e);
        }

        private static float ShortestAngle(float deg)
        {
            while (deg > 180f) deg -= 360f;
            while (deg < -180f) deg += 360f;
            return deg;
        }
        
        /// <summary>
        /// 按指定方向对角度做插值，并把结果保持在 [-180, 180]。
        ///
        /// 参数说明：
        /// - fromDeg：起始角（单位：度），可为任意值，会自动归一化到 [-180,180]
        /// - toDeg：目标角（单位：度），可为任意值，会自动归一化到 [-180,180]
        /// - t：插值系数（0~1）；0=返回起始角，1=返回目标角
        /// - dirSign：插值方向：
        ///     +1：正向（你定义的顺时针）
        ///     -1：反向（你定义的逆时针）
        ///      0：不指定方向，走最短路
        ///
        /// 逻辑说明（必要逻辑）：
        /// - 先算“最短路径”的角度差 deltaShort（范围 [-180,180]）
        /// - 再构造“另一条路径”（长路径）deltaLong：方向与 deltaShort 相反，长度为 360 - |deltaShort|
        /// - 根据 dirSign 选择 deltaShort 或 deltaLong 来插值
        /// </summary>
        public static float LerpAngleDirected(float fromDeg, float toDeg, float t, float dirSign)
        {
            // 1) 归一化输入角度，确保逻辑一致（避免输入是 540° 这类情况导致差值判断混乱）
            fromDeg = ShortestAngle(fromDeg);
            toDeg   = ShortestAngle(toDeg);

            // 2) 限制 t 到 [0,1]，避免外插导致角度跳跃不可控
            t = Mathf.Clamp01(t);

            // 3) 将方向压缩到 {-1,0,+1}
            // dirSign：允许传入任意正负数，这里只取符号；0 表示“不指定方向”
            dirSign = Mathf.Sign(dirSign);

            // 4) 计算最短路径差值（范围 [-180,180]）
            // deltaShort：从 from 到 to 的“最短旋转差”（带方向，正/负表示旋转方向）
            float deltaShort = ShortestAngle(toDeg - fromDeg);

            // 如果不指定方向（dirSign=0），或两角几乎相等（deltaShort≈0），直接走最短路即可
            if (dirSign == 0f || Mathf.Approximately(deltaShort, 0f))
            {
                float result = fromDeg + deltaShort * t;
                return ShortestAngle(result);
            }

            // 5) 构造“另一条路”（长路径），其方向与 deltaShort 相反
            // 例如：deltaShort = -20，则 deltaLong = 340；deltaShort = 160，则 deltaLong = -200
            float deltaLong = deltaShort - 360f * Mathf.Sign(deltaShort);

            // 6) 根据 dirSign 选择路径：
            // - 如果你指定的方向与 deltaShort 同号，就选最短路
            // - 否则选长路径（跨越 360-|deltaShort| 的那条）
            float chosenDelta = (Mathf.Sign(deltaShort) == dirSign) ? deltaShort : deltaLong;

            // 7) 插值并归一化输出，保证最终角度始终在 [-180,180]
            float outDeg = fromDeg + chosenDelta * t;
            return ShortestAngle(outDeg);
        }
        
        /// <summary>
        /// 将“外部提供的截断角”（wrapped，范围通常为 [-180,180]）同步到展开角（unwrapped）上。
        ///
        /// 参数说明：
        /// - newWrappedDeg：外部系统给出的当前角度（建议是 [-180,180] 语义；若不是也没关系，会归一化）
        /// - currentUnwrappedDeg：你内部维护的展开角（会被本函数修改，使其表示同一朝向且尽量连续）
        /// - currentVelocity：SmoothDamp 的速度状态（度/秒）；当发生“强制同步”时通常要清零
        /// - resetVelocity：是否重置速度。true 适合“瞬移/硬设角度”；false 适合“外部只是正常推进了一点点”
        ///
        /// 必要逻辑说明：
        /// - 同一个朝向在展开角上有无限种表示：170、530、-190 都可能对应同一方向（差 360 的倍数）
        /// - 我们选“离当前 currentUnwrappedDeg 最近”的那一个表示，保证连续性（避免突然跳 360）
        /// </summary>
        public static void SyncUnwrappedToWrapped(
            float     newWrappedDeg,
            ref float currentUnwrappedDeg,
            ref float currentVelocity,
            bool      resetVelocity)
        {
            // 1) 把外部角度归一化到 [-180,180] 的语义，避免输入 540 这类数导致选择错误
            newWrappedDeg = ShortestAngle(newWrappedDeg);

            // 2) 当前展开角对应的“截断语义角”
            float currentWrappedDeg = ShortestAngle(currentUnwrappedDeg);

            // 3) 计算从 currentWrappedDeg 到 newWrappedDeg 的最短差值（范围 [-180,180]）
            // Mathf.DeltaAngle(a,b)：返回从 a 旋到 b 的最短角差（单位：度，范围 [-180,180]）
            float delta = Mathf.DeltaAngle(currentWrappedDeg, newWrappedDeg);

            // 4) 用这个最短差值去推进展开角，从而得到“最接近当前展开角”的新表示
            // 这样就算外部给的是 -179 和 179 来回跳，我们的展开角也会连续变化，而不是跳 360。
            currentUnwrappedDeg += delta;

            // 5) 若这次同步代表“外部硬改/瞬移”，就清掉速度状态，避免 SmoothDamp 带着旧速度继续冲
            if (resetVelocity)
                currentVelocity = 0f;
        }
        
        /// <summary>
        /// 根据方向选择“从 current 到 target”的角度差。
        ///
        /// 参数说明：
        /// - currentDeg：当前角（已按 [-180,180] 语义处理更稳定）
        /// - targetDeg：目标角（同上）
        /// - dirSign：方向：
        ///     +1：正向（你定义的顺时针；实现上等价于“角度增大方向”）
        ///     -1：反向（你定义的逆时针；实现上等价于“角度减小方向”）
        ///      0：不指定方向，走最短路（等价于 Unity 的 DeltaAngle 语义）
        ///
        /// 返回值：
        /// - chosenDelta：选择后的角度差（单位：度），可能是短路（[-180,180]）或长路（幅度接近 360-|短路|）。
        /// </summary>
        private static float ChooseDirectedDelta(float currentDeg, float targetDeg, float dirSign)
        {
            // 归一化：避免输入超大角度导致差值判断不一致
            currentDeg = ShortestAngle(currentDeg);
            targetDeg  = ShortestAngle(targetDeg);

            // dirSign 压缩到 {-1,0,+1}
            dirSign = Mathf.Sign(dirSign);

            // deltaShort：最短路差值（范围 [-180,180]，带正负方向）
            float deltaShort = ShortestAngle(targetDeg - currentDeg);

            // 不指定方向或差值几乎为 0：直接走最短路即可
            if (dirSign == 0f || Mathf.Approximately(deltaShort, 0f))
                return deltaShort;

            // deltaLong：长路差值（方向与 deltaShort 相反，长度为 360 - |deltaShort|）
            // 例：deltaShort=-20  => deltaLong=340
            //     deltaShort=160  => deltaLong=-200
            float deltaLong = deltaShort - 360f * Mathf.Sign(deltaShort);

            // 如果你指定的方向与最短路方向一致 -> 走最短路
            // 否则 -> 走长路（跨越 360-|deltaShort| 的那条）
            return (Mathf.Sign(deltaShort) == dirSign) ? deltaShort : deltaLong;
        }

        /// <summary>
        /// ✅ 推荐版：带“展开角度（unwrapped angle）状态”的 SmoothDampAngle（带方向）。
        ///
        /// 新名词解释：
        /// - 展开角度（unwrapped angle）：不做 [-180,180] 截断的连续角度，例如 190、550、-725 都允许。
        ///   这样跨越 ±180 时不会发生数值跳变，SmoothDamp 的速度状态才能连续稳定。
        ///
        /// 参数说明：
        /// - currentUnwrappedDeg：当前角（展开角度，连续值），必须由调用方保存并每帧传回（状态量）
        /// - targetDeg：目标角（任意角度都行，内部会归一化到 [-180,180] 来判定差值）
        /// - currentVelocity：SmoothDamp 的速度状态（单位：度/秒；必须由调用方保存并每帧传回）
        /// - smoothTime：平滑时间（秒）。越小越“跟手”，越大越“拖尾”。不能为负。
        /// - dirSign：方向（-1 反向 / 0 最短路 / +1 正向）
        /// - maxSpeed：最大角速度（度/秒），用于限速；Infinity 表示不限制
        /// - deltaTime：帧间隔（秒）。传 -1 表示使用 Time.deltaTime
        ///
        /// 返回值：
        /// - 返回归一化后的角度（[-180,180]），适合直接喂给 Quaternion.Euler 等
        /// </summary>
        public static float SmoothDampAngleDirected(
            ref float currentUnwrappedDeg,
            float targetDeg,
            ref float currentVelocity,
            float smoothTime,
            float dirSign,
            float maxSpeed = Mathf.Infinity,
            float deltaTime = -1f)
        {
            // deltaTime：允许调用方显式传入（例如用 unscaledDeltaTime），否则默认 Time.deltaTime
            if (deltaTime < 0f) deltaTime = Time.deltaTime;
            float currentWrapped;
            float chosenDelta;
            // smoothTime：避免传入 0 或负数导致不稳定（0 时等价于“立刻到目标”）
            if (smoothTime <= 0f)
            {
                // 仍然按方向选择目标（避免你想走长路但直接跳到短路）
                 currentWrapped = ShortestAngle(currentUnwrappedDeg);
                 chosenDelta = ChooseDirectedDelta(currentWrapped, targetDeg, dirSign);

                currentUnwrappedDeg = currentUnwrappedDeg + chosenDelta; // 直接跳到“方向指定”的目标
                currentVelocity = 0f;                                    // 清空速度状态，避免下一帧带着旧速度冲出去
                return ShortestAngle(currentUnwrappedDeg);
            }

            // currentWrapped：把当前展开角度映射到 [-180,180] 语义，用来“判定应该走哪条路”
            currentWrapped = ShortestAngle(currentUnwrappedDeg);

            // chosenDelta：根据 dirSign 选出的角度差（短路/长路）
            chosenDelta = ChooseDirectedDelta(currentWrapped, targetDeg, dirSign);

            // targetUnwrapped：把“方向选好的差值”加到展开角度上，得到连续目标
            // 关键点：SmoothDamp 在连续数轴上工作，不能直接在 [-180,180] 的回绕空间里工作
            float targetUnwrapped = currentUnwrappedDeg + chosenDelta;

            // SmoothDamp：对连续角度做平滑（不会被 180/-180 的回绕干扰）
            currentUnwrappedDeg = Mathf.SmoothDamp(
                currentUnwrappedDeg,  // current：当前展开角度
                targetUnwrapped,      // target：连续目标角度（带方向）
                ref currentVelocity,  // currentVelocity：速度状态（必须持久化）
                smoothTime,           // smoothTime：平滑时间（秒）
                maxSpeed,             // maxSpeed：最大速度（度/秒）
                deltaTime             // deltaTime：帧间隔（秒）
            );

            // 返回归一化角度，方便直接用在 Transform / Quaternion 上
            return ShortestAngle(currentUnwrappedDeg);
        }

        private void OnAnimatorMove()
        {
            if (!useRootMotionTurn || animator == null)
            {
                return;
            }

            var target = bodyYawRoot != null ? bodyYawRoot : transform;

            // 只取 Yaw 分量的根运动旋转
            var yawDelta = animator.deltaRotation.eulerAngles.y;
            target.rotation = Quaternion.Euler(0f, yawDelta, 0f) * target.rotation;

            // 可选：位移只投影到平面，避免上浮
            if (applyRootMotionPosition)
            {
                var delta = animator.deltaPosition;
                delta.y = 0f;
                target.position += delta;
            }
        }
    }
}
