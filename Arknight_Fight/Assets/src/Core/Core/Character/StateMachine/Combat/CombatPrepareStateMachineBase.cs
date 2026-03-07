using Arch.Tools;
using Core.Core.Equip.Context;
using UnityEngine;

namespace Core.Core.StateMachine.Combat
{
    public abstract class CombatPrepareStateMachineBase : CombatAnimationStateMachineBase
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

        private bool missingConfigReported;
        private bool invalidEndReported;

        protected virtual EquipPrepareWindowKey PrepareWindowKey => EquipPrepareWindowKey.None;
        protected virtual bool AllowStayAfterPrepareEnd => false;

        protected abstract void OnPrepareEnter();
        protected abstract void OnPrepareTick(float normalizedTime, float deltaTime);
        protected abstract void OnPrepareFinished();

        public override void OnEnter_Local()
        {
            ResetRuntimeState();
            base.OnEnter_Local();
            OnPrepareEnter();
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

            ValidatePrepareWindowConfig();
            TrackAnimationProgress(normalizedTime, deltaTime);

            OnPrepareTick(normalized01, deltaTime);
            
            //避免在中间过程切换状态后仍继续进行
            if(Shell == null) return;

            float endNormalized = GetPrepareEndNormalized();
            bool reachEnd = LoopAnimation
                ? normalized01 >= endNormalized
                : normalizedTime >= endNormalized;
            if (reachEnd)
            {
                HandlePrepareEnd(deltaTime, normalizedTime);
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

        protected bool TryGetPrepareTimingWindow(out EquipPrepareTimingWindow window)
        {
            window = default;

            if (PrepareWindowKey == EquipPrepareWindowKey.None)
            {
                return false;
            }

            if (!TryGetCurrentEquipState(out var equipState))
            {
                return false;
            }

            return equipState.TryGetPrepareTimingWindow(PrepareWindowKey, out window);
        }

        private float GetPrepareEndNormalized()
        {
            if (TryGetPrepareTimingWindow(out var window) && window.AnimationEndNormalized > 0f)
            {
                return window.AnimationEndNormalized;
            }

            return DefaultEndNormalized;
        }

        private void HandlePrepareEnd(float deltaTime, float normalizedTime)
        {
            if (!waitingForStateExitAfterEnd)
            {
                waitingForStateExitAfterEnd = true;
                endWaitElapsedSeconds = 0f;
                endStallReported = false;
                OnPrepareFinished();
                return;
            }

            endWaitElapsedSeconds += deltaTime;
            if (AllowStayAfterPrepareEnd || endStallReported || endWaitElapsedSeconds < EndStallReportSeconds)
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

        private void ValidatePrepareWindowConfig()
        {
            if (PrepareWindowKey == EquipPrepareWindowKey.None)
            {
                return;
            }

            if (!TryGetPrepareTimingWindow(out var window))
            {
                if (!missingConfigReported)
                {
                    ReportStateError($"missing prepare window config for key {PrepareWindowKey}.");
                    missingConfigReported = true;
                }

                return;
            }

            if (window.AnimationEndNormalized <= 0f && !invalidEndReported)
            {
                ReportStateError($"prepare window {PrepareWindowKey} has invalid animation end.");
                invalidEndReported = true;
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
            missingConfigReported = false;
            invalidEndReported = false;
        }

        private void ReportStateError(string message)
        {
            ArchLog.LogError($"[CombatPrepareStateMachineBase][{GetType().Name}] {message}");
        }
    }
}
