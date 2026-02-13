using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace Core.Graph.Animation
{
    /// <summary>
    /// BlendTree 句柄，对外暴露参数设置与调试信息。
    /// </summary>
    public struct BlendTreeHandle
    {
        internal int id;
        internal AnimationRuntime runtime;

        public bool IsValid => runtime != null && runtime.IsBlendTreeValid(id);

        /// <summary>设置混合参数（归一化），内部会应用默认或自定义平滑器。</summary>
        public void SetParameter(Vector2 value, float factor = 1f, IParameterSmoother smoother = null)
        {
            if (IsValid)
            {
                runtime.UpdateBlendTreeParameter(id, value * factor, smoother);
            }
        }

        /// <summary>获取当前参数。</summary>
        public Vector2 GetParameter()
        {
            return IsValid ? runtime.GetBlendTreeParameter(id) : Vector2.zero;
        }
    }

    /// <summary>
    /// BlendTree 内部节点数据。
    /// </summary>
    internal class BlendTreeInstance
    {
        public int id;
        public int layerIndex;
        public AnimationMixerPlayable mixer;
        public readonly List<BlendTreeChild> children = new List<BlendTreeChild>();
        public Vector2 current;
        public Vector2 Target;
        public IParameterSmoother smoother;
        public IParameterSmoother CustomSmoother;
        public bool isPolar;
        public bool PendingParameterUpdate;
    }

    /// <summary>
    /// 混合树建造者。提供链式 API 以按层快速构建。
    /// </summary>
    public class BlendTreeBuilder
    {
        private readonly AnimationRuntime runtime;
        private readonly int layerIndex;
        private readonly List<BlendTreeChild> children = new List<BlendTreeChild>();
        private bool isPolar;
        private IParameterSmoother smoother;

        private BlendTreeBuilder(AnimationRuntime runtime, int layerIndex)
        {
            this.runtime = runtime;
            this.layerIndex = layerIndex;
        }

        /// <summary>创建笛卡尔 2D 混合树建造者。</summary>
        public static BlendTreeBuilder Cartesian(AnimationRuntime runtime, int layerIndex)
        {
            return new BlendTreeBuilder(runtime, layerIndex) { isPolar = false };
        }

        /// <summary>创建极坐标 2D 混合树建造者。</summary>
        public static BlendTreeBuilder Polar(AnimationRuntime runtime, int layerIndex)
        {
            return new BlendTreeBuilder(runtime, layerIndex) { isPolar = true };
        }

        /// <summary>添加一个子节点。</summary>
        public BlendTreeBuilder AddChild(ClipHandle clip, Vector2 pos, float weight = 1f)
        {
            children.Add(new BlendTreeChild { clip = clip, position = pos, weight = weight });
            return this;
        }

        /// <summary>设置自定义平滑器；不设置则使用默认 EMA。</summary>
        public BlendTreeBuilder WithSmoother(IParameterSmoother custom)
        {
            smoother = custom;
            return this;
        }

        /// <summary>构建并返回句柄。</summary>
        public BlendTreeHandle Build()
        {
            return runtime.BuildBlendTree(layerIndex, children, isPolar, smoother);
        }
    }
}
