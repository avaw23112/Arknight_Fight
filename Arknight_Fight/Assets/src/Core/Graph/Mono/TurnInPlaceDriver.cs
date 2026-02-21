using Core.Graph.Camera.Mono;
using UnityEngine;

namespace Core.Graph.Camera
{
    /// <summary>
    /// Turn-in-place & 上半身扭转的数据容器，不含更新逻辑。
    /// 由 ViewStateManager 读取并驱动。
    /// </summary>
    public class TurnInPlaceDriver : MonoBehaviour
    {
        [Header("Refs")]
        public Transform bodyYawRoot;
        public Transform[] spineChain;
        public BodyCollector bodyCollectorFallback;

        [Header("Angles")]
        public float spineMaxTwist = 35f;
        public float turnThreshold = 70f;
        public float followReleaseAngle = 5f;

        [Header("Speeds")]
        public float turnSpeedIdle = 360f;
        public float turnSpeedMove = 540f;

        [Header("Detection")]
        public float moveSpeedThreshold = 0.1f;
    }
}
