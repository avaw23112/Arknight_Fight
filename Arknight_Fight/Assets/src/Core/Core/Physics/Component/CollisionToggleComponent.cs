using Arch;

namespace Core.Graph.PhysicsWrapper
{
    /// <summary>
    /// 控制实体是否参与标签碰撞分离。
    /// </summary>
    public struct CollisionToggleComponent : IComponent
    {
        public bool Enabled;

        public static CollisionToggleComponent On => new CollisionToggleComponent { Enabled = true };
        public static CollisionToggleComponent Off => new CollisionToggleComponent { Enabled = false };
    }
}
