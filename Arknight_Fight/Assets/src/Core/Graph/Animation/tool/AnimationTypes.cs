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
    /// 动画层初始化配置。
    /// </summary>
    [Serializable]
    public class AnimationLayerConfig
    {
        /// <summary>层名称，仅用于调试和日志。</summary>
        public string layerName = "Layer";
        /// <summary>初始权重。</summary>
        public float weight = 1f;
        /// <summary>该层是否启用 AvatarMask。</summary>
        public bool maskEnabled = false;
        /// <summary>初始 AvatarMask 资源。</summary>
        public AvatarMask avatarMask;
        /// <summary>是否使用 AnimatorControllerPlayable 兼容已有状态机。</summary>
        public bool useAnimatorController = false;
        /// <summary>可选的 AnimatorController 资源句柄。</summary>
        public RuntimeAnimatorController animatorController;
        /// <summary>初始 LOD 等级。</summary>
        public AnimationLODLevel lod = AnimationLODLevel.LOD0;
    }

    /// <summary>
    /// 动画系统整体初始化配置。
    /// </summary>
    [Serializable]
    public class AnimationRuntimeConfig
    {
        /// <summary>是否手动驱动 Graph.Evaluate，默认关闭使用 Unity 的自动更新。</summary>
        public bool manualEvaluate = false;
        /// <summary>层配置集合。</summary>
        public List<AnimationLayerConfig> layers = new List<AnimationLayerConfig>();
    }

    /// <summary>
    /// 当前动画状态信息，用于对外查询与事件回调。
    /// </summary>
    [Serializable]
    public struct AnimationInfo
    {
        public ClipHandle clip;
        public float normalizedTime;
        public float speed;
        public float weight;
        public bool isLooping;
        public AnimationLODLevel lod;
    }

    /// <summary>
    /// 脚部（Foot）标识。
    /// </summary>
    public enum FootSide
    {
        Left,
        Right
    }

    /// <summary>
    /// 脚落地事件信息。
    /// </summary>
    [Serializable]
    public struct FootContactInfo
    {
        public FootSide side;
        public float normalizedTime;
        public Vector3 contactPoint;
        public Vector3 contactNormal;
        public AnimationInfo animation;
        /// <summary>是否包含有效的接触信息。</summary>
        public bool hasContact;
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

    /// <summary>
    /// BlendTree 资源子节点配置。
    /// </summary>
    [Serializable]
    public class BlendTreeChild
    {
        /// <summary>关联的动画片段句柄。</summary>
        public ClipHandle clip;
        /// <summary>在 2D 空间中的位置，极坐标树会将角度/半径转换到此字段。</summary>
        public Vector2 position;
        /// <summary>权重基准，可选。</summary>
        public float weight = 1f;
    }
}
