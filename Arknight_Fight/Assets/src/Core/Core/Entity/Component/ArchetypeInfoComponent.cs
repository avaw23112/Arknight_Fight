using Arch;

namespace Core.Core.Entity
{
    /// <summary>
    /// 记录实体的原型与初始物理开关，用于快照/重放。
    /// </summary>
    public struct ArchetypeInfoComponent : IComponent
    {
        public bool IsBoss;
        public ulong ArchetypeTokenId;
        public ulong ActorArchetypeTokenId;
        public bool EnablePhysicsAtSpawn;
    }
}
