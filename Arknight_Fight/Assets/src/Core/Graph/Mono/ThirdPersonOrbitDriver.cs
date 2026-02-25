using Cinemachine;
using UnityEngine;

namespace Core.Graph.Camera
{
    /// <summary>
    /// 数据容器：第三人称轨道相机的枢轴与参数。
    /// 建议虚机 Follow/LookAt 都指向 pivot。
    /// </summary>
    public class ThirdPersonOrbitDriver : MonoBehaviour
    {
        public CinemachineVirtualCamera virtualCam;
        public Transform pivot;
        public float radius = 3.5f;
        public float heightOffset = 0.0f;
        /// <summary>位置平滑系数（0 为立即）。</summary>
        public float positionLerpSpeed = 12f;
    }
}
