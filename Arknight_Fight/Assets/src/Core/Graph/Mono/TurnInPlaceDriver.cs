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
        [Tooltip("角色Animator（用于根运动读取），播放仍走 AnimationRuntime。")]
        public Animator animator;
        [Tooltip("使用 AnimationRuntime 的层索引，默认 0。")]
        public int animationLayerIndex = 0;

        [Header("Clips")]
        public string turnLeftKey = "Sword1h_TurnL_90";
        public string turnRightKey = "Sword1h_TurnR_90";
        [Tooltip("使用带根运动的转身动画（只应用旋转，默认不叠加位移）。")]
        public bool useRootMotionTurn = true;
        [Tooltip("如需叠加动画位移到角色，开启此选项。默认关闭以免影响移动逻辑。")]
        public bool applyRootMotionPosition = false;

        [Header("Angles")]
        public float followReleaseAngle = 5f;

        public float turnMaxStepDeg = 120f;
        public float turnStepDeg = 75f;         // 每次希望覆盖的角度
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
        public void ApplyViewState(in ViewState view, Character character, float deltaTime)
        {
            if (character == null || character.AnimationController == null)
            {
                return;
            }

            float pelvisYaw = GetPelvisYaw();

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
            }

            float delta = ShortestAngle(view.yaw - pelvisYaw);
            float absDelta = Mathf.Abs(delta);
            float deltaSinceLast = ShortestAngle(view.yaw - lastTurnYaw);
            float absDeltaSinceLast = Mathf.Abs(deltaSinceLast);
            float turnStepDegLimited = (turnStepDeg - turnStepTolerance);

            if (absDelta >= -0.1 && absDelta <= 0.1)
            {
                return;
            }
            // 小角度：由 Animation Rig 处理上半身，这里只做微调跟随
            // 这部分的目的是在正常转体前提前转体，减少正常转体需要的旋转量，效果更真实
            if (absDelta <= turnThreshold && absDeltaSinceLast < turnStepDegLimited)
            { 
                Debug.Log($"absDelta : {absDelta}");
                FollowRelease(view.yaw, pelvisYaw, deltaTime);
                return;
            }
            
            // 正常角度：播放转向动画并插值转体
            // 这部分的目的是让角色转体到一定角度就播转体动画
            if (absDeltaSinceLast >= turnStepDegLimited)
            {
                Debug.Log($"ViewState {view.yaw} : pelvisYaw {pelvisYaw}:lastTurnYaw {lastTurnYaw}");
                Debug.Log($"deltaSinceLast {deltaSinceLast} :turnStepDeg {turnStepDeg - turnStepTolerance}");
                
                int stepDir = deltaSinceLast > 0f ? 1 : -1;
                lastTurnYaw = ShortestAngle(lastTurnYaw + stepDir * turnStepDeg);
                
                // 让动画速度跟随输入角速度，减少“拖影/抽搐”
                float clipLen = 1f;
                if (stepDir > 0 && turnRightClip != null) clipLen = turnRightClip.length;
                else if (stepDir < 0 && turnLeftClip != null) clipLen = turnLeftClip.length;
                float clipAngularSpeed = turnStepDeg / Mathf.Max(clipLen, 0.0001f); // 度/秒
                float desiredSpeed = Mathf.Abs(viewYawVel) / Mathf.Max(clipAngularSpeed, 0.0001f);
                animator.speed = Mathf.Clamp(desiredSpeed, 0.5f, 1.5f);
                
                //避免动画在转体时多次重复播放
                if (Time.time - lastTurnTime > turnLimitTime)
                {
                    lastTurnTime = Time.time;
                    string key = stepDir > 0 ? turnRightKey : turnLeftKey;
                    animator.CrossFadeInFixedTime(key, turnBlend, 0);
                }

                // 非 RootMotion：更新平滑时间常数，让对齐速度跟随当前动画节奏
                if (!useRootMotionTurn)
                {
                    nonRootTurnDuration = Mathf.Max((clipLen / animator.speed) * turnDuration, 0.05f);
                }
            }

            // 身体朝向对齐：非 RootMotion 模式才用代码对齐；RootMotion 模式旋转在 OnAnimatorMove 应用
            if (!useRootMotionTurn)
            {
                // 突发大角度：直接进行暴力插值转体转体，减少正常转体需要的转移量，效果更真实
                if (deltaSinceLast >= (turnMaxStepDeg - turnStepTolerance))
                {
                    float yaw = Mathf.Lerp(view.yaw, lastTurnYaw, 0.9f);
                    lastTurnYaw = yaw;
                    SetBodyYaw(yaw);
                    Debug.Log($"TurnMaxStepDeg : {lastTurnYaw}");
                }
                // 正常情况下平滑转体
                else
                {
                    // 持续跟随当前视角，用 SmoothDampAngle 平滑对齐，避免分段滞后
                    float smoothTime = Mathf.Max(nonRootTurnDuration, 0.05f);
                    float yaw = Mathf.SmoothDampAngle(pelvisYaw, lastTurnYaw, ref bodyYawVel, smoothTime, bodyTurnSpeed);
                    SetBodyYaw(yaw);
                    Debug.Log($"Follow : pelvisYaw {pelvisYaw}:lastTurnYaw {lastTurnYaw}");
                }
            }
        }

        private void FollowRelease(float targetYaw, float currentYaw, float deltaTime)
        {
            float delta = ShortestAngle(targetYaw - currentYaw);
            if (Mathf.Abs(delta) < followReleaseAngle)
            {
                float newYaw = Mathf.MoveTowardsAngle(currentYaw, targetYaw, bodyTurnSpeed * 0.5f * deltaTime);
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
