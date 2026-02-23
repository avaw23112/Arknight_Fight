using System;
using System.Collections.Generic;
using UnityEngine;

namespace Core.Graph.Animation
{
    /// <summary>
    /// 动画层的LOD等级。用于控制更新频率、事件触发以及Crossfade并发上限。
    /// </summary>
    public enum AnimationLODLevel
    {
        LOD0 = 0,
        LOD1 = 1,
        LOD2 = 2,
        LOD3 = 3
    }

    /// <summary>
    /// 当前动画状态信息，用于对外查询与事件回调。
    /// </summary>
    [Serializable]
    public struct AnimationInfo
    {
        public float normalizedTime;
        public float speed;
        public float weight;
        public bool isLooping;
        public AnimationLODLevel lod;
    }

    /// <summary>
    /// Clip 资源句柄，外部仅需提供唯一键，防腐层负责解析。
    /// </summary>
    [Serializable]
    public struct ClipHandle : IEquatable<ClipHandle>
    {
        public string key;

        public bool Equals(ClipHandle other) => key == other.key;
        public override bool Equals(object obj) => obj is ClipHandle other && Equals(other);
        public override int GetHashCode() => key != null ? key.GetHashCode() : 0;
        public override string ToString() => key;

        public static implicit operator ClipHandle(string value) => new ClipHandle { key = value };
    }

    // 已移除：AnimationLayerConfig / AnimationRuntimeConfig / FootContact / BlendTreeChild，统一由 AnimatorController 驱动。
}
