using UnityEngine;

namespace Core.Graph.Camera
{
    /// <summary>
    /// 数据载体：提供相机 Rig 的 yawRoot/pitchRoot/pivot 引用。
    /// 不包含任何逻辑，更新由 ViewStateManager 统一驱动。
    /// </summary>
    public class ViewRigDriver : MonoBehaviour
    {
        public Transform yawRoot;
        public Transform pitchRoot;
        public Transform pivot;
    }
}
