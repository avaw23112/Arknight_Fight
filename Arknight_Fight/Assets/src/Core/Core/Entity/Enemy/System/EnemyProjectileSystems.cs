using Arch;
using Arch.Core;
using Arch.Core.Extensions;
using Attributes;
using Core.Core.Entity.Enemy.Component;
using Core.Entity;
using UnityEngine;
using UnityEngine.Scripting;

namespace Core.Core.Entity.Enemy.System
{
    /// <summary>
    /// 投射物生成系统。
    /// 组件作用：
    /// - EnemyProjectileRequestComponent：输入发射请求。
    /// - ProjectileWeaponConfigComponent：提供速度/半径/寿命配置。
    /// - PositionComponent/RotationComponent：提供默认发射位与朝向。
    /// - EnemyDirtyFlagsComponent：标记事件脏位用于同步。
    /// </summary>
    [System]
    
    [Preserve]
    public class EnemyProjectileSpawnSystem : UpdateSystem<EnemyProjectileRequestComponent, ProjectileWeaponConfigComponent, PositionComponent, RotationComponent, EnemyDirtyFlagsComponent>
    {
        protected override void Run(Arch.Core.Entity entity, ref EnemyProjectileRequestComponent request, ref ProjectileWeaponConfigComponent config, ref PositionComponent position, ref RotationComponent rotation, ref EnemyDirtyFlagsComponent dirty)
        {
            if (!request.HasRequest)
            {
                return;
            }

            CmdFireProjectile cmd = request.Command;
            request.HasRequest = false;

            // 优先使用外部指定生成点/方向，未指定时回退到角色前方。
            Vector3 spawnPos = cmd.SpawnPos == Vector3.zero ? position.Value + Vector3.up * 1.2f : cmd.SpawnPos;
            Vector3 dir = cmd.InitialDir.sqrMagnitude > 1e-6f ? cmd.InitialDir.normalized : (rotation.Value * Vector3.forward).normalized;
            float charge = Mathf.Clamp(cmd.ChargeRatio, 0.1f, 3f);

            // 投射物组件在创建时一次性挂齐，运行期只改字段。
            world.Create(
                new ProjectileTag(),
                new PositionComponent { Value = spawnPos },
                new RotationComponent { Value = Quaternion.LookRotation(dir.sqrMagnitude > 1e-6f ? dir : Vector3.forward) },
                new ProjectileRuntimeComponent
                {
                    Owner = entity,
                    Velocity = dir * (config.Speed * charge),
                    RemainTime = config.LifeTime,
                    DamageScale = charge,
                    Radius = config.Radius,
                    ProjectileToken = cmd.ProjectileToken
                },
                new ProjectileHitContextComponent
                {
                    HasHit = false,
                    HitEntity = Arch.Core.Entity.Null,
                    HitPoint = Vector3.zero
                },
                new ProjectileDestroyTag
                {
                    PendingDestroy = false
                });

            dirty.Flags |= EnemyDirtyFlags.Event;
        }
    }

    /// <summary>
    /// 投射物运动模拟系统。
    /// 组件作用：
    /// - PositionComponent：更新位置。
    /// - ProjectileRuntimeComponent：更新速度和剩余寿命。
    /// - ProjectileDestroyTag：寿命到期时置 PendingDestroy。
    /// </summary>
    [System]
    
    [Preserve]
    public class EnemyProjectileSimulateSystem : UpdateSystem<ProjectileTag, PositionComponent, ProjectileRuntimeComponent, ProjectileDestroyTag>
    {
        protected override void Run(Arch.Core.Entity entity, ref ProjectileTag tag, ref PositionComponent position, ref ProjectileRuntimeComponent runtime, ref ProjectileDestroyTag destroyTag)
        {
            if (destroyTag.PendingDestroy)
            {
                return;
            }

            if (runtime.RemainTime <= 0f)
            {
                destroyTag.PendingDestroy = true;
                return;
            }

            runtime.RemainTime -= Time.deltaTime;
            runtime.Velocity += Physics.gravity * Time.deltaTime;
            position.Value += runtime.Velocity * Time.deltaTime;
        }
    }

    /// <summary>
    /// 投射物命中检测系统。
    /// 组件作用：
    /// - ProjectileHitContextComponent：记录命中目标和命中点。
    /// - ProjectileDestroyTag：命中后置 PendingDestroy。
    /// - ProjectileRuntimeComponent：提供拥有者和碰撞半径。
    /// </summary>
    [System]
    
    [Preserve]
    public class EnemyProjectileCollisionSystem : UpdateSystem<ProjectileTag, PositionComponent, ProjectileRuntimeComponent, ProjectileHitContextComponent, ProjectileDestroyTag>
    {
        protected override void Run(Arch.Core.Entity entity, ref ProjectileTag tag, ref PositionComponent position, ref ProjectileRuntimeComponent runtime, ref ProjectileHitContextComponent hitContext, ref ProjectileDestroyTag destroyTag)
        {
            if (hitContext.HasHit || destroyTag.PendingDestroy)
            {
                return;
            }

            EnemySpatialHashRuntime.EnsureBuilt(world);
            float radius = Mathf.Max(0.05f, runtime.Radius);
            Vector3 min = position.Value - Vector3.one * radius;
            Vector3 max = position.Value + Vector3.one * radius;

            var candidates = Arch.Tools.Pool.ListPool<Arch.Core.Entity>.Get();
            EnemySpatialHashRuntime.QueryAabb(min, max, candidates);

            for (int i = 0; i < candidates.Count; i++)
            {
                Arch.Core.Entity target = candidates[i];
                if (!world.IsAlive(target) || target == runtime.Owner || !target.Has<PositionComponent>())
                {
                    continue;
                }

                Vector3 targetPos = target.Get<PositionComponent>().Value;
                if ((targetPos - position.Value).sqrMagnitude > radius * radius)
                {
                    continue;
                }

                hitContext.HasHit = true;
                hitContext.HitEntity = target;
                hitContext.HitPoint = position.Value;
                destroyTag.PendingDestroy = true;
                break;
            }

            Arch.Tools.Pool.ListPool<Arch.Core.Entity>.Release(candidates);
        }
    }

    /// <summary>
    /// 投射物伤害发射系统。
    /// 组件作用：
    /// - ProjectileHitContextComponent：读取命中结果。
    /// - EnemyHitInboxComponent：向被命中的敌人写入受击命令。
    /// - ProjectileRuntimeComponent：提供伤害倍率、来源实体和击退方向。
    /// </summary>
    [System]
    
    [Preserve]
    public class EnemyProjectileHitEmitSystem : UpdateSystem<ProjectileTag, ProjectileRuntimeComponent, ProjectileHitContextComponent>
    {
        protected override void Run(Arch.Core.Entity entity, ref ProjectileTag tag, ref ProjectileRuntimeComponent runtime, ref ProjectileHitContextComponent hitContext)
        {
            if (!hitContext.HasHit || hitContext.HitEntity == Arch.Core.Entity.Null || !world.IsAlive(hitContext.HitEntity))
            {
                return;
            }

            if (hitContext.HitEntity.Has<EnemyHitInboxComponent>())
            {
                ref var inbox = ref hitContext.HitEntity.Get<EnemyHitInboxComponent>();
                inbox.HasHit = true;
                inbox.Hit = new CmdApplyHit
                {
                    Source = runtime.Owner,
                    Damage = Mathf.RoundToInt(20f * runtime.DamageScale),
                    PoiseDamage = 15f * runtime.DamageScale,
                    InterruptLevel = 1,
                    Force = runtime.Velocity.normalized * 30f,
                    HitPoint = hitContext.HitPoint,
                    Flags = 0
                };
            }

            // 命中上下文只消费一次，避免重复发伤害。
            hitContext.HasHit = false;
            hitContext.HitEntity = Arch.Core.Entity.Null;
            hitContext.HitPoint = Vector3.zero;
        }
    }

    /// <summary>
    /// 投射物销毁系统。
    /// 组件作用：
    /// - ProjectileDestroyTag：当 PendingDestroy=true 时销毁实体。
    /// </summary>
    [System]
    
    [Preserve]
    public class EnemyProjectileDestroySystem : UpdateSystem<ProjectileTag, ProjectileDestroyTag>
    {
        protected override void Run(Arch.Core.Entity entity, ref ProjectileTag tag, ref ProjectileDestroyTag destroyTag)
        {
            if (!destroyTag.PendingDestroy)
            {
                return;
            }

            world.Destroy(entity);
        }
    }
}
