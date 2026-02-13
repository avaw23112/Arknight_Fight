using Arch.Core;
using UnityEngine;
using Core.Graph.PhysicsWrapper;

namespace Core.Entity
{
    /// <summary>
    /// 逻辑实体原型基类：子类实现配置填充（从 Excel 读取数据后写入组件），并提供默认物理/视图参数。
    /// </summary>
    public abstract class LogicEntityArchetype
    {
        /// <summary>默认是否启用物理。</summary>
        public virtual bool EnablePhysics => true;

        /// <summary>默认是否开启碰撞。</summary>
        public virtual bool EnableCollision => true;

        /// <summary>提供物理探针配置（半径/高度/坡度/层等）。</summary>
        public virtual PhysicsProbeConfig GetPhysicsProbeConfig() => PhysicsProbeConfig.Default(default);

        /// <summary>提供视图池关键字（如 prefab 路径 / 资源 ID）。</summary>
        public virtual object GetViewKey() => null;

        /// <summary>将配置写入 ECS 组件（静态数据与初始状态）。资源引用、音效、数值等在此挂载。</summary>
        public abstract void Configure(in LogicEntityBuildContext context);
    }

    /// <summary>
    /// 构建参数，由上层 Manager/网络命令提供（只包含运行时动态位置/姿态与是否覆盖物理开关）。
    /// </summary>
    public readonly struct LogicSpawnParams
    {
        public readonly Vector3 Position;
        public readonly Quaternion Rotation;
        public readonly bool EnablePhysics; // 与原型 EnablePhysics 共同决定，二者都 true 才启用

        public LogicSpawnParams(Vector3 position, Quaternion rotation, bool enablePhysics = true)
        {
            Position = position;
            Rotation = rotation;
            EnablePhysics = enablePhysics;
        }
    }

    public readonly struct LogicEntityBuildContext
    {
        public readonly World World;
        public readonly Arch.Core.Entity Entity;
        public readonly LogicSpawnParams Spawn;

        public LogicEntityBuildContext(World world, Arch.Core.Entity entity, in LogicSpawnParams spawn)
        {
            World = world;
            Entity = entity;
            Spawn = spawn;
        }
    }
}
