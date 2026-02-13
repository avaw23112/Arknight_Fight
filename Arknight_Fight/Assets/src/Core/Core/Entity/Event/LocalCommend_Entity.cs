using Arch.Core;
using Core.Core.Entity.Boss.Collector;
using Core.Core.Entity.Enemy.Collector;
using UnityEngine;

namespace Core.Core.Event
{
    /// <summary>
    /// 服务端发起的本地指令：创建逻辑实体（Boss/Enemy），并广播给远端。
    /// </summary>
    public struct LocalCommend_CreateEntity
    {
        /// <summary>为 true 使用 Boss 原型，否则使用 Enemy 原型。</summary>
        public bool isBoss;
        public BossArchetypeToken bossToken;
        public EnemyArchetypeToken enemyToken;

        public Vector3 position;
        public Quaternion rotation;
        public bool enablePhysics;

        public string reason;
    }

    public struct LocalCommend_DestroyEntity
    {
        public Arch.Core.Entity entity;
        public string reason;
    }

    public struct LocalCommend_CreateEntities
    {
        public LocalCommend_CreateEntity[] items;
        public string reason;
    }

    public struct LocalCommend_DestroyEntities
    {
        public Arch.Core.Entity[] entities;
        public string reason;
    }

    /// <summary>触发销毁缓冲的合批发送。</summary>
    public struct LocalCommend_FlushDestroyBuffer
    {
    }
}
