using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;

namespace Core.Graph.Animation
{
    /// <summary>
    /// 动画事件 Hook 结构体，外界持有此对象即可控制播放、查询进度、设置 LOD 等。
    /// </summary>
    public struct AnimationHook
    {
        internal int id;
        internal AnimationRuntime runtime;

        public bool IsValid => runtime != null && runtime.IsHookValid(id);

        /// <summary>注册在指定归一化时间触发的事件。</summary>
        public AnimationHook On(float normalizedTime, Action<AnimationInfo> callback)
        {
            if (IsValid)
            {
                runtime.RegisterHookEvent(id, normalizedTime, callback);
            }
            return this;
        }

        /// <summary>设置当前动画速度。</summary>
        public void SetSpeed(float speed)
        {
            if (IsValid)
            {
                runtime.SetHookSpeed(id, speed);
            }
        }

        /// <summary>停止当前动画并回收资源。</summary>
        public void Stop()
        {
            if (IsValid)
            {
                runtime.StopHook(id);
            }
        }

        /// <summary>获取当前播放进度（0-1）。</summary>
        public float GetProgress()
        {
            return IsValid ? runtime.GetHookProgress(id) : 0f;
        }

        /// <summary>设置该动画实例的 LOD 等级。</summary>
        public void SetLOD(AnimationLODLevel level)
        {
            if (IsValid)
            {
                runtime.SetHookLOD(id, level);
            }
        }

        /// <summary>查询当前 LOD 等级。</summary>
        public AnimationLODLevel GetLOD()
        {
            return IsValid ? runtime.GetHookLOD(id) : AnimationLODLevel.LOD0;
        }

        /// <summary>注册脚落地事件（仅 LOD0 生效）。</summary>
        public AnimationHook OnFootContact(FootSide side, float normalizedTime, Action<FootContactInfo> callback)
        {
            if (IsValid)
            {
                runtime.RegisterHookFootEvent(id, side, normalizedTime, callback);
            }
            return this;
        }
    }

    /// <summary>
    /// Hook 内部状态数据，供 AnimationRuntime 管理。
    /// </summary>
    internal class AnimationHookState
    {
        public int id;
        public int layerIndex;
        public Playable playable;
        public ClipHandle clip;
        public bool looping;
        public float speed = 1f;
        public AnimationLODLevel lod;
        public bool active = true;
        public readonly List<HookEventNode> events = new List<HookEventNode>(8);
    }

    /// <summary>
    /// 单个事件节点，记录触发时间与回调。
    /// </summary>
    internal class HookEventNode
    {
        public float normalizedTime;
        public Action<AnimationInfo> callback;
        public Action<FootContactInfo> footCallback;
        public FootSide footSide;
        public bool isFoot;
        public bool triggered;

        public void Reset(float time, Action<AnimationInfo> cb)
        {
            normalizedTime = Mathf.Clamp01(time);
            callback = cb;
            footCallback = null;
            isFoot = false;
            triggered = false;
        }

        public void ResetFoot(float time, FootSide side, Action<FootContactInfo> cb)
        {
            normalizedTime = Mathf.Clamp01(time);
            footSide = side;
            footCallback = cb;
            isFoot = true;
            triggered = false;
        }
    }

    /// <summary>
    /// 托管事件引用，用于 Job 结果回传后定位并执行回调。
    /// </summary>
    internal struct ManagedEventRef
    {
        public AnimationHookState State;
        public HookEventNode Event;
        public float Normalized;
        public bool IsFoot;
    }

    /// <summary>
    /// 对外可选的脚步接触信息生成回调。
    /// </summary>
    public delegate bool FootContactResolver(GameObject gameObject,float normalizedTime, out FootContactInfo info);
}
