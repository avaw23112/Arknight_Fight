using Arch;
using Arch.Core;
using Attributes;
using Core.Core.Entity.Enemy.Component;
using Core.Entity;
using Core.Graph.PhysicsWrapper;
using UnityEngine;
using UnityEngine.Scripting;

namespace Core.Core.Entity.Enemy.System
{
    /// <summary>
    /// 脏标记采集系统。
    /// 组件作用：
    /// - EnemySyncShadowComponent：缓存上次已同步的快照值。
    /// - PositionComponent/KinematicVelocityComponent：用于检测位移与速度变化。
    /// - EnemyTargetRuntimeComponent：检测锁定目标变化。
    /// - EnemyCombatRuntimeComponent/EnemyHurtStateComponent：检测战斗状态变化。
    /// - EnemyDirtyFlagsComponent：输出脏位供网络层打包发送。
    /// </summary>
    [System]
    
    [Preserve]
    public class EnemyDirtyCollectSystem : UpdateSystem<EnemyDirtyFlagsComponent, EnemySyncShadowComponent, PositionComponent, KinematicVelocityComponent, EnemyTargetRuntimeComponent, EnemyCombatRuntimeComponent, EnemyHurtStateComponent>
    {
        private const float PositionThresholdSqr = 0.0025f;   // 0.05m
        private const float VelocityThresholdSqr = 0.01f;
        private const float PoiseThreshold = 0.01f;

        protected override void Run(Arch.Core.Entity entity, ref EnemyDirtyFlagsComponent dirty, ref EnemySyncShadowComponent shadow, ref PositionComponent position, ref KinematicVelocityComponent velocity, ref EnemyTargetRuntimeComponent target, ref EnemyCombatRuntimeComponent combat, ref EnemyHurtStateComponent hurt)
        {
            // Transform 脏位：位置或速度超过阈值才置位，避免微抖导致频繁同步。
            if ((position.Value - shadow.LastPosition).sqrMagnitude > PositionThresholdSqr ||
                (velocity.Velocity - shadow.LastVelocity).sqrMagnitude > VelocityThresholdSqr)
            {
                dirty.Flags |= EnemyDirtyFlags.Transform;
                shadow.LastPosition = position.Value;
                shadow.LastVelocity = velocity.Velocity;
            }

            // Target 脏位：锁敌目标变更。
            if (target.CurrentTarget != shadow.LastTarget)
            {
                dirty.Flags |= EnemyDirtyFlags.Target;
                shadow.LastTarget = target.CurrentTarget;
            }

            // Combat 脏位：血量或韧性变化。
            if (combat.HP != shadow.LastHP || Mathf.Abs(combat.Poise - shadow.LastPoise) > PoiseThreshold)
            {
                dirty.Flags |= EnemyDirtyFlags.Combat;
                shadow.LastHP = combat.HP;
                shadow.LastPoise = combat.Poise;
            }

            // State 脏位：受击状态变化。
            if (hurt.State != shadow.LastHurtState)
            {
                dirty.Flags |= EnemyDirtyFlags.State;
                shadow.LastHurtState = hurt.State;
            }
        }
    }
}
