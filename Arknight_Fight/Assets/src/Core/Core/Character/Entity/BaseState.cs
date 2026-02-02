namespace Core.Entity
{
    /// <summary>
    /// 相对世界原点的位置
    /// </summary>
    public struct PositionComponent
    {
        public float x, y, z;
    }
    
    /// <summary>
    /// 相对世界原点的旋转   
    /// </summary>
    public struct QuaternionComponent
    {
        public float x, y, z, w;
    }
}