using Arch;
using Arch.Core;
using Arch.Core.Extensions;
using Attributes;
using Core.Core.Entity.Boss.Component;
using Core.Core.Entity.Enemy.Component;
using Core.Entity;
using UnityEngine;
using UnityEngine.Scripting;

namespace Core.Core.Entity.Enemy.System
{
    /// <summary>
    /// 命令分发系统（总入口）。
    /// 组件作用：
    /// - EnemyCommandMailboxComponent：存放来自业务层/网络层的一次性命令。
    /// - EnemyCapabilityMaskComponent：控制实体是否启用锁敌/导航/受击/Buff能力。
    /// - EnemyTargetRequestComponent / EnemyNavRequestComponent / EnemyHitInboxComponent / EnemyBuffRequestComponent：
    ///   各子系统的输入缓冲组件。
    /// </summary>
    [System]
    
    [Preserve]
    public class EnemyCommandDispatchSystem : UpdateSystem<EnemyCapabilityMaskComponent, EnemyCommandMailboxComponent, EnemyTargetRequestComponent, EnemyNavRequestComponent, EnemyHitInboxComponent, EnemyBuffRequestComponent>
    {
        protected override void Run(Arch.Core.Entity entity, ref EnemyCapabilityMaskComponent capability, ref EnemyCommandMailboxComponent mailbox, ref EnemyTargetRequestComponent targetRequest, ref EnemyNavRequestComponent navRequest, ref EnemyHitInboxComponent hitInbox, ref EnemyBuffRequestComponent buffRequest)
        {
            // 锁敌命令：写入目标请求组件，由锁敌系统消费。
            if (mailbox.HasLockCmd && capability.Flags.HasFlag(EnemyCapabilityFlags.LockTarget))
            {
                targetRequest.HasRequest = true;
                targetRequest.ForceUnlock = mailbox.LockCmd.ForceUnlock;
                targetRequest.ForceTarget = mailbox.LockCmd.ForceTarget;
                targetRequest.Reason = mailbox.LockCmd.Reason;
            }
            mailbox.HasLockCmd = false;

            // 导航命令：写入导航请求组件，由导航系统消费。
            if (mailbox.HasNavCmd && capability.Flags.HasFlag(EnemyCapabilityFlags.Navigation))
            {
                navRequest.HasRequest = true;
                navRequest.Command = mailbox.NavCmd;
            }
            mailbox.HasNavCmd = false;

            // 受击命令：写入受击收件箱，由受击系统消费。
            if (mailbox.HasHitCmd && capability.Flags.HasFlag(EnemyCapabilityFlags.Hurt))
            {
                hitInbox.HasHit = true;
                hitInbox.Hit = mailbox.HitCmd;
            }
            mailbox.HasHitCmd = false;

            // Buff 命令：写入 Buff 请求组件，由 Buff 系统消费。
            if (mailbox.HasBuffCmd && capability.Flags.HasFlag(EnemyCapabilityFlags.Buff))
            {
                buffRequest.HasRequest = true;
                buffRequest.Command = mailbox.BuffCmd;
            }
            mailbox.HasBuffCmd = false;
        }
    }

    /// <summary>
    /// 投射物命令分发系统。
    /// 组件作用：
    /// - EnemyCommandMailboxComponent：读取投射物命令。
    /// - EnemyProjectileRequestComponent：写入投射物请求。
    /// - EnemyCapabilityMaskComponent：控制是否启用投射物能力。
    /// </summary>
    [System]
    
    [Preserve]
    public class EnemyProjectileDispatchSystem : UpdateSystem<EnemyCapabilityMaskComponent, EnemyCommandMailboxComponent, EnemyProjectileRequestComponent>
    {
        protected override void Run(Arch.Core.Entity entity, ref EnemyCapabilityMaskComponent capability, ref EnemyCommandMailboxComponent mailbox, ref EnemyProjectileRequestComponent projectileRequest)
        {
            if (mailbox.HasProjectileCmd && capability.Flags.HasFlag(EnemyCapabilityFlags.Projectile))
            {
                projectileRequest.HasRequest = true;
                projectileRequest.Command = mailbox.ProjectileCmd;
            }
            mailbox.HasProjectileCmd = false;
        }
    }

    /// <summary>
    /// AI LOD 调度系统。
    /// 组件作用：
    /// - EnemyLodComponent：输出当前 LOD 档位、距离和下一次更新帧。
    /// - PositionComponent：提供敌人当前位置。
    /// - ViewComponent：用于筛选“玩家/非敌方可见实体”作为参考目标。
    /// </summary>
    [System]
    
    [Preserve]
    public class EnemyLodScheduleSystem : UpdateSystem<EnemyLodComponent, PositionComponent>
    {
        private static int cachedFrame = -1;
        private static bool hasTarget;
        private static Vector3 targetPos;

        protected override void Run(Arch.Core.Entity entity, ref EnemyLodComponent lod, ref PositionComponent position)
        {
            EnsureTargetPosition();
            if (!hasTarget)
            {
                // 场景无有效目标时统一降为远距 LOD，减少无意义 AI 计算。
                lod.LodLevel = EnemyLodLevel.Far;
                lod.DistanceToPlayer = float.MaxValue;
                lod.NextUpdateTick = (uint)(Time.frameCount + 16);
                return;
            }

            float distance = Vector3.Distance(position.Value, targetPos);
            lod.DistanceToPlayer = distance;
            lod.BucketId = (ushort)(Mathf.Abs(entity.GetHashCode()) % 32);

            if (distance <= 5f)
            {
                lod.LodLevel = EnemyLodLevel.Near;
                lod.NextUpdateTick = (uint)Time.frameCount;
                return;
            }

            if (distance <= 100f)
            {
                lod.LodLevel = EnemyLodLevel.Mid;
                lod.NextUpdateTick = (uint)(Time.frameCount + 3);
                return;
            }

            lod.LodLevel = EnemyLodLevel.Far;
            lod.NextUpdateTick = (uint)(Time.frameCount + 10);
        }

        private void EnsureTargetPosition()
        {
            if (cachedFrame == Time.frameCount)
            {
                return;
            }

            cachedFrame = Time.frameCount;
            hasTarget = false;
            targetPos = Vector3.zero;

            // 每帧只采集一次参考目标位置，避免每个敌人重复扫描世界。
            QueryDescription query = new QueryDescription().WithAll<PositionComponent, ViewComponent>();
            world.Query(in query, (Arch.Core.Entity entity, ref PositionComponent position, ref ViewComponent view) =>
            {
                if (hasTarget)
                {
                    return;
                }
                if (view.gameObject == null)
                {
                    return;
                }
                if (entity.Has<EnemyTag>() || entity.Has<BossTag>())
                {
                    return;
                }

                hasTarget = true;
                targetPos = position.Value;
            });
        }
    }
}
