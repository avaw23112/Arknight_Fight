using Core.Core.StateMachine.Equip;
using Core.Core.Equip.Context;
using Core.Core.Context;
using UnityEngine;

namespace Core.Core.StateMachine.Combat
{
    /// <summary>
    /// Reusable combat animation utilities for equip state machines.
    /// Handles cross-fade enter and normalized-time sampling for the current state.
    /// </summary>
    public abstract class CombatAnimationStateMachineBase : EquipStateMachine
    {
        private int cachedStateHash;

        protected virtual int AnimationLayerIndex => 1;
        protected virtual float TransitionDuration => 0.05f;
        protected virtual bool LoopAnimation => false;
        protected abstract string AnimationStateName { get; }
        

        /// <summary>
        /// 可修改当前状态的速度
        /// </summary>
        /// <returns></returns>
        protected virtual float ResolveAnimationSpeed() => 1f;

        public override void OnEnter_Local()
        {
            PlayCombatAnimation();
        }

        public override void OnEnter_Net()
        {
            PlayCombatAnimation();
        }

        protected bool TryGetCurrentNormalizedTime(out float normalizedTime)
        {
            normalizedTime = 0f;

            var runtime = Shell?.Character?.AnimationController;
            if (runtime == null || runtime.animator == null)
            {
                return false;
            }

            var animator = runtime.animator;
            int layer = AnimationLayerIndex;
            if (layer < 0 || layer >= animator.layerCount)
            {
                return false;
            }

            AnimatorStateInfo currentInfo = animator.GetCurrentAnimatorStateInfo(layer);
            if (IsStateMatch(currentInfo))
            {
                normalizedTime = currentInfo.normalizedTime;
                return true;
            }

            if (!animator.IsInTransition(layer))
            {
                return false;
            }

            AnimatorStateInfo nextInfo = animator.GetNextAnimatorStateInfo(layer);
            if (!IsStateMatch(nextInfo))
            {
                return false;
            }

            normalizedTime = nextInfo.normalizedTime;
            return true;
        }

        protected void PlayCombatAnimation()
        {
            cachedStateHash = Animator.StringToHash(AnimationStateName);
            float speed = Mathf.Max(0.01f, ResolveAnimationSpeed());
            Shell.Character.AnimationController.CrossfadeState(
                AnimationLayerIndex,
                AnimationStateName,
                TransitionDuration,
                speed: speed,
                loop:LoopAnimation);
        }

        protected bool TryGetCurrentEquipState(out BaseEquipState equipState)
        {
            equipState = default;

            var equip = Shell?.Character?.EquipController?.CurrentEquip;
            if (equip == null || equip.BaseEquipState == null)
            {
                return false;
            }

            equipState = equip.BaseEquipState.GetFinal();
            return true;
        }

        protected bool TryGetCurrentBaseAttackState(out BaseAttackState attackState)
        {
            attackState = default;

            var attackContext = Shell?.Character?.BaseAttackState;
            if (attackContext == null)
            {
                return false;
            }

            attackState = attackContext.GetFinal();
            return true;
        }

        private bool IsStateMatch(in AnimatorStateInfo info)
        {
            return info.shortNameHash == cachedStateHash || info.fullPathHash == cachedStateHash;
        }
    }
}
