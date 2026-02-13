using Arch;
using UnityEngine;

namespace Core.Entity
{
    /// <summary>
    /// 相对世界原点的位置
    /// </summary>
    public struct PositionComponent : IComponent
    {
        public Vector3 Value;
    }
    
    /// <summary>
    /// 相对世界原点的旋转   
    /// </summary>
    public struct RotationComponent : IComponent
    {
        public Quaternion Value;
    }
}
