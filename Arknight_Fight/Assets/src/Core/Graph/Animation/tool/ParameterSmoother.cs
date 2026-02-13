using UnityEngine;

namespace Core.Graph.Animation
{
    /// <summary>
    /// 参数平滑器接口，用于混合树输入。
    /// </summary>
    public interface IParameterSmoother
    {
        /// <summary>更新并返回平滑后的参数。</summary>
        Vector2 Update(Vector2 current, Vector2 target, float deltaTime);
    }

    /// <summary>
    /// EMA 指数移动平均平滑器，默认用于混合树参数输入。
    /// </summary>
    public class EmaParameterSmoother : IParameterSmoother
    {
        private readonly float alpha;

        /// <summary>当前 EMA 系数。</summary>
        public float Alpha => alpha;

        public EmaParameterSmoother(float alpha)
        {
            this.alpha = Mathf.Clamp01(alpha);
        }

        public Vector2 Update(Vector2 current, Vector2 target, float deltaTime)
        {
            // 使用 EMA 平滑参数，deltaTime 在此实现中不参与衰减，保持简单稳定。
            return Vector2.Lerp(current, target, alpha);
        }
    }
}
