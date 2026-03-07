using Arch.Tools;
using Core.Core.Equip.Context;
using UnityEngine;

namespace Core.Core.StateMachine.Combat
{
    public abstract class CombatAttackStateMachineBase : CombatAnimationStateMachineBase
    {
        private const float DefaultEndNormalized = 0.98f;
        private const float StallDetectEpsilon = 0.0001f;
        private const float StallDetectSeconds = 0.5f;
        private const float EndStallReportSeconds = 0.2f;

        private bool hasLastNormalizedTime;
        private float lastNormalizedTime;
        private float stallElapsedSeconds;
        private bool stallReported;

        private bool waitingForStateExitAfterEnd;
        private float endWaitElapsedSeconds;
        private bool endStallReported;

        private bool invalidKeyReported;
        private bool missingConfigReported;
        private bool invalidInputWindowReported;
        private bool invalidHitWindowReported;
        private bool invalidEndReported;

        protected abstract EquipAttackWindowKey AttackWindowKey { get; }
        protected abstract void OnAttackEnter();

        protected abstract void OnStartupInputWindowTick(
            float normalizedTime,
            float deltaTime);
        
        protected abstract void OnRecoveryInputWindowTick(
            float normalizedTime,
            float deltaTime);
        
        protected abstract void OnAttackActiveTick(float normalizedTime, float deltaTime);
        protected abstract void OnAttackFinished();

        protected virtual void OnAttackExit()
        {
            
        }

        protected virtual bool AllowStayAfterAttackEnd => false;

        public override void OnEnter_Local()
        {
            ResetRuntimeState();
            base.OnEnter_Local();
            OnAttackEnter();
        }

        public override void OnEnter_Net()
        {
            ResetRuntimeState();
            base.OnEnter_Net();
        }

        public override void OnUpdate_Local()
        {
            if (!TryGetCurrentNormalizedTime(out float normalizedTime))
            {
                return;
            }

            float normalized01 = normalizedTime - Mathf.Floor(normalizedTime);
            float deltaTime = Time.deltaTime;

            ValidateAttackWindowConfig();
            TrackAnimationProgress(normalizedTime, deltaTime);
            
            if (IsInStartupInputWindow(normalized01))
            {
                OnStartupInputWindowTick(normalized01, deltaTime);
            }
            
            if(Shell == null) return;

            if (IsInRecoveryInputWindow(normalized01))
            {
                OnRecoveryInputWindowTick(normalized01, deltaTime);
            }
            
            //避免在中间过程切换状态后仍继续进行
            if(Shell == null) return;
            
            if (IsInHitActiveWindow(normalized01))
            {
                OnAttackActiveTick(normalized01, deltaTime);
            }

            if (normalizedTime >= GetActionEndNormalized())
            {
                HandleAttackEnd(deltaTime, normalizedTime);
                return;
            }

            waitingForStateExitAfterEnd = false;
            endWaitElapsedSeconds = 0f;
            endStallReported = false;
        }

        public override void OnUpdate_Net()
        {
        }

        public override void OnExit_Local()
        {
            ResetRuntimeState();
            OnAttackExit();
        }

        public override void OnExit_Net()
        {
        }

        protected override float ResolveAnimationSpeed()
        {
            if (TryGetCurrentBaseAttackState(out var attackState))
            {
                return attackState.AttackSpeed;
            }

            return base.ResolveAnimationSpeed();
        }

        protected bool TryGetStartupInputWindow(out NormalizedTimeWindow window)
        {
            window = default;
            if (!TryGetAttackWindow(out var attackWindow))
            {
                return false;
            }

            window = attackWindow.StartupInputWindow;
            return window.IsValid();
        }

        protected bool TryGetRecoveryInputWindow(out NormalizedTimeWindow window)
        {
            window = default;
            if (!TryGetAttackWindow(out var attackWindow))
            {
                return false;
            }

            window = attackWindow.RecoveryInputWindow;
            return window.IsValid();
        }

        protected bool TryGetHitActiveWindow(out NormalizedTimeWindow window)
        {
            window = default;
            if (!TryGetAttackWindow(out var attackWindow))
            {
                return false;
            }

            window = attackWindow.HitActiveWindow;
            return window.IsValid();
        }

        protected bool IsInStartupInputWindow(float normalizedTime)
        {
            return TryGetStartupInputWindow(out var window) &&
                   IsInNormalizedWindow(normalizedTime, window.StartNormalized, window.EndNormalized);
        }

        protected bool IsInRecoveryInputWindow(float normalizedTime)
        {
            return TryGetRecoveryInputWindow(out var window) &&
                   IsInNormalizedWindow(normalizedTime, window.StartNormalized, window.EndNormalized);
        }

        protected bool IsInHitActiveWindow(float normalizedTime)
        {
            return TryGetHitActiveWindow(out var window) &&
                   IsInNormalizedWindow(normalizedTime, window.StartNormalized, window.EndNormalized);
        }

        private static bool IsInNormalizedWindow(float normalizedTime, float start, float end)
        {
            float clampedStart = Mathf.Clamp01(start);
            float clampedEnd = Mathf.Clamp01(end);
            
            return (clampedEnd > clampedStart && normalizedTime >= clampedStart && normalizedTime <= clampedEnd);
        }

        private float GetActionEndNormalized()
        {
            if (TryGetAttackWindow(out var window) && window.AnimationEndNormalized > 0f)
            {
                return window.AnimationEndNormalized;
            }

            return DefaultEndNormalized;
        }

        private bool TryGetAttackWindow(out EquipAttackTimingWindow window)
        {
            window = default;

            if (AttackWindowKey == EquipAttackWindowKey.None)
            {
                return false;
            }

            if (!TryGetCurrentEquipState(out var equipState))
            {
                return false;
            }

            return equipState.TryGetAttackWindow(AttackWindowKey, out window);
        }

        private void HandleAttackEnd(float deltaTime, float normalizedTime)
        {
            if (!waitingForStateExitAfterEnd)
            {
                waitingForStateExitAfterEnd = true;
                endWaitElapsedSeconds = 0f;
                endStallReported = false;
                OnAttackFinished();
                return;
            }

            endWaitElapsedSeconds += deltaTime;
            if (AllowStayAfterAttackEnd || endStallReported || endWaitElapsedSeconds < EndStallReportSeconds)
            {
                return;
            }

            ReportStateError($"state remains active after end time. normalized={normalizedTime:0.###}");
            endStallReported = true;
        }

        private void TrackAnimationProgress(float normalizedTime, float deltaTime)
        {
            if (!hasLastNormalizedTime)
            {
                hasLastNormalizedTime = true;
                lastNormalizedTime = normalizedTime;
                return;
            }

            if (Mathf.Abs(normalizedTime - lastNormalizedTime) <= StallDetectEpsilon)
            {
                stallElapsedSeconds += deltaTime;
                if (!stallReported && stallElapsedSeconds >= StallDetectSeconds)
                {
                    ReportStateError($"animation normalized time stalled at {normalizedTime:0.###}");
                    stallReported = true;
                }

                return;
            }

            lastNormalizedTime = normalizedTime;
            stallElapsedSeconds = 0f;
            stallReported = false;
        }

        private void ValidateAttackWindowConfig()
        {
            if (AttackWindowKey == EquipAttackWindowKey.None)
            {
                if (!invalidKeyReported)
                {
                    ReportStateError("AttackWindowKey is None.");
                    invalidKeyReported = true;
                }
                return;
            }

            if (!TryGetAttackWindow(out var window))
            {
                if (!missingConfigReported)
                {
                    ReportStateError($"missing attack window config for key {AttackWindowKey}.");
                    missingConfigReported = true;
                }
                return;
            }

            bool hasAnyInputWindow = window.StartupInputWindow.IsValid() || window.RecoveryInputWindow.IsValid();
            if (!hasAnyInputWindow)
            {
                if (!invalidInputWindowReported)
                {
                    ReportStateError($"attack window {AttackWindowKey} has no valid startup/recovery input window.");
                    invalidInputWindowReported = true;
                }
            }

            if (!window.HitActiveWindow.IsValid())
            {
                if (!invalidHitWindowReported)
                {
                    ReportStateError($"attack window {AttackWindowKey} has invalid hit active window.");
                    invalidHitWindowReported = true;
                }
            }

            if (window.AnimationEndNormalized <= 0f)
            {
                if (!invalidEndReported)
                {
                    ReportStateError($"attack window {AttackWindowKey} has invalid animation end.");
                    invalidEndReported = true;
                }
            }
        }

        private void ResetRuntimeState()
        {
            hasLastNormalizedTime = false;
            lastNormalizedTime = 0f;
            stallElapsedSeconds = 0f;
            stallReported = false;
            waitingForStateExitAfterEnd = false;
            endWaitElapsedSeconds = 0f;
            endStallReported = false;
            invalidKeyReported = false;
            missingConfigReported = false;
            invalidInputWindowReported = false;
            invalidHitWindowReported = false;
            invalidEndReported = false;
        }

        private void ReportStateError(string message)
        {
            ArchLog.LogError($"[CombatAttackStateMachineBase][{GetType().Name}] {message}");
        }
    }
}
