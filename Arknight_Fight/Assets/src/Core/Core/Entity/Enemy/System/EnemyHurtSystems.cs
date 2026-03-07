using Arch;
using Arch.Core;
using Attributes;
using Core.Core.Entity.Enemy.Component;
using Core.Graph.PhysicsWrapper;
using UnityEngine;
using UnityEngine.Scripting;

namespace Core.Core.Entity.Enemy.System
{
    /// <summary>
    /// 受击收件箱预处理系统。
    /// 组件作用：
    /// - EnemyHitInboxComponent：受击输入缓存。
    /// - EnemyHitResolvedComponent：受击结算缓存（由后续系统写入）。
    /// </summary>
    [System]
    
    [Preserve]
    public class EnemyHitInboxCollectSystem : UpdateSystem<EnemyHitInboxComponent, EnemyHitResolvedComponent>
    {
        protected override void Run(Arch.Core.Entity entity, ref EnemyHitInboxComponent inbox, ref EnemyHitResolvedComponent resolved)
        {
            if (!inbox.HasHit)
            {
                return;
            }

            // 仅标记“有待结算输入”，具体伤害/韧性计算在 Resolve 阶段完成。
            resolved.HasResolved = false;
        }
    }

    /// <summary>
    /// 受击数值结算系统。
    /// 组件作用：
    /// - EnemyHitInboxComponent：输入原始受击数据。
    /// - CombatBaseStatComponent：基础抗性参数（当前主要用于结构保留）。
    /// - EnemyStatModifierAggregateComponent：Buff 聚合后的数值修正。
    /// - EnemyHitResolvedComponent：输出最终伤害/韧性伤害/打断级别/击退力。
    /// </summary>
    [System]
    
    [Preserve]
    public class EnemyHitResolveSystem : UpdateSystem<EnemyHitInboxComponent, CombatBaseStatComponent, EnemyStatModifierAggregateComponent, EnemyHitResolvedComponent>
    {
        protected override void Run(Arch.Core.Entity entity, ref EnemyHitInboxComponent inbox, ref CombatBaseStatComponent baseStat, ref EnemyStatModifierAggregateComponent modifier, ref EnemyHitResolvedComponent resolved)
        {
            if (!inbox.HasHit)
            {
                return;
            }

            CmdApplyHit hit = inbox.Hit;
            inbox.HasHit = false;

            // 先应用 Buff 聚合后的伤害/韧性倍率，再应用打断抗性修正。
            float damageMul = Mathf.Max(0f, modifier.DamageInMul);
            float poiseMul = Mathf.Max(0f, modifier.PoiseInMul);

            int finalDamage = Mathf.Max(0, Mathf.RoundToInt(hit.Damage * damageMul));
            float finalPoise = Mathf.Max(0f, hit.PoiseDamage * poiseMul);
            byte finalInterrupt = hit.InterruptLevel;
            if (modifier.InterruptResistAdd != 0)
            {
                int adjusted = Mathf.Max(0, hit.InterruptLevel - modifier.InterruptResistAdd);
                finalInterrupt = (byte)Mathf.Clamp(adjusted, 0, byte.MaxValue);
            }

            resolved.HasResolved = true;
            resolved.FinalDamage = finalDamage;
            resolved.FinalPoiseDamage = finalPoise;
            resolved.FinalInterruptLevel = finalInterrupt;
            resolved.FinalForce = hit.Force;
        }
    }

    /// <summary>
    /// 生命与韧性扣减系统。
    /// 组件作用：
    /// - EnemyHitResolvedComponent：读取结算结果。
    /// - EnemyCombatRuntimeComponent：写入 HP/Poise/受击帧。
    /// - EnemyDirtyFlagsComponent：标记战斗数据脏位。
    /// </summary>
    [System]
    
    [Preserve]
    public class EnemyDamagePoiseApplySystem : UpdateSystem<EnemyHitResolvedComponent, EnemyCombatRuntimeComponent, EnemyDirtyFlagsComponent>
    {
        protected override void Run(Arch.Core.Entity entity, ref EnemyHitResolvedComponent resolved, ref EnemyCombatRuntimeComponent combat, ref EnemyDirtyFlagsComponent dirty)
        {
            if (!resolved.HasResolved)
            {
                return;
            }

            combat.HP = Mathf.Max(0, combat.HP - resolved.FinalDamage);
            combat.Poise = Mathf.Max(0f, combat.Poise - resolved.FinalPoiseDamage);
            combat.LastHitTick = (uint)Time.frameCount;

            dirty.Flags |= EnemyDirtyFlags.Combat;
        }
    }

    /// <summary>
    /// 打断判定系统。
    /// 组件作用：
    /// - EnemyHitResolvedComponent：输入最终打断等级。
    /// - CombatBaseStatComponent / EnemyInterruptStateComponent：提供霸体等级与动作抗打断等级。
    /// </summary>
    [System]
    
    [Preserve]
    public class EnemyInterruptResolveSystem : UpdateSystem<EnemyHitResolvedComponent, CombatBaseStatComponent, EnemyInterruptStateComponent>
    {
        protected override void Run(Arch.Core.Entity entity, ref EnemyHitResolvedComponent resolved, ref CombatBaseStatComponent baseStat, ref EnemyInterruptStateComponent interrupt)
        {
            if (!resolved.HasResolved)
            {
                interrupt.CanInterrupt = false;
                return;
            }

            int resistLevel = Mathf.Max(baseStat.SuperArmorLevel, interrupt.ActionResistLevel);
            interrupt.CanInterrupt = resolved.FinalInterruptLevel > resistLevel;
        }
    }

    /// <summary>
    /// 受击状态切换系统。
    /// 组件作用：
    /// - EnemyHitResolvedComponent：输入受击结算数据。
    /// - EnemyCombatRuntimeComponent：用于死亡判断。
    /// - HurtPolicyComponent：提供轻/重/击飞阈值与硬直锁定时间。
    /// - EnemyInterruptStateComponent：打断许可输入。
    /// - EnemyHurtStateComponent：输出受击状态、进入帧和待施加外力。
    /// - EnemyDirtyFlagsComponent：状态变化时标记脏位。
    /// </summary>
    [System]
    
    [Preserve]
    public class EnemyHurtStateTransitionSystem : UpdateSystem<EnemyHitResolvedComponent, EnemyCombatRuntimeComponent, HurtPolicyComponent, EnemyInterruptStateComponent, EnemyHurtStateComponent, EnemyDirtyFlagsComponent>
    {
        protected override void Run(Arch.Core.Entity entity, ref EnemyHitResolvedComponent resolved, ref EnemyCombatRuntimeComponent combat, ref HurtPolicyComponent policy, ref EnemyInterruptStateComponent interrupt, ref EnemyHurtStateComponent hurt, ref EnemyDirtyFlagsComponent dirty)
        {
            if (!resolved.HasResolved)
            {
                return;
            }

            uint now = (uint)Time.frameCount;
            EnemyHurtState old = hurt.State;

            if (combat.HP <= 0)
            {
                hurt.State = EnemyHurtState.Death;
            }
            else if (interrupt.CanInterrupt)
            {
                // 按韧性伤害阈值映射到受击级别。
                if (resolved.FinalPoiseDamage >= policy.LaunchThreshold)
                {
                    hurt.State = EnemyHurtState.Launch;
                }
                else if (resolved.FinalPoiseDamage >= policy.HeavyThreshold)
                {
                    hurt.State = EnemyHurtState.Heavy;
                }
                else if (resolved.FinalPoiseDamage >= policy.LightThreshold)
                {
                    hurt.State = EnemyHurtState.Light;
                }
            }

            if (hurt.State != EnemyHurtState.None)
            {
                hurt.EnterTick = now;
                hurt.CanExitTick = now + policy.HitLockTick;
                hurt.PendingForce = resolved.FinalForce;
            }

            // 结算结果只消费一次，随后清空等待下一次受击。
            resolved.HasResolved = false;
            resolved.FinalDamage = 0;
            resolved.FinalPoiseDamage = 0f;
            resolved.FinalInterruptLevel = 0;
            resolved.FinalForce = Vector3.zero;

            if (old != hurt.State)
            {
                dirty.Flags |= EnemyDirtyFlags.State | EnemyDirtyFlags.Event;
            }
        }
    }

    /// <summary>
    /// 受击外力应用系统。
    /// 组件作用：
    /// - EnemyHurtStateComponent：提供 PendingForce。
    /// - RigidbodyComponent：累积外力，由后续力学系统统一积分。
    /// </summary>
    [System]
    
    [Preserve]
    public class EnemyHurtForceApplySystem : UpdateSystem<EnemyHurtStateComponent, RigidbodyComponent>
    {
        protected override void Run(Arch.Core.Entity entity, ref EnemyHurtStateComponent hurt, ref RigidbodyComponent rigidbody)
        {
            if (hurt.PendingForce.sqrMagnitude <= 1e-6f)
            {
                return;
            }

            rigidbody.AccumulatedForce += hurt.PendingForce;
            hurt.PendingForce = Vector3.zero;
        }
    }

    /// <summary>
    /// 韧性恢复系统。
    /// 组件作用：
    /// - EnemyCombatRuntimeComponent：恢复 Poise。
    /// - CombatBaseStatComponent：提供最大韧性和恢复速度。
    /// - EnemyHurtStateComponent：控制受击状态退出时机。
    /// </summary>
    [System]
    
    [Preserve]
    public class EnemyPoiseRecoverSystem : UpdateSystem<EnemyCombatRuntimeComponent, CombatBaseStatComponent, EnemyHurtStateComponent>
    {
        protected override void Run(Arch.Core.Entity entity, ref EnemyCombatRuntimeComponent combat, ref CombatBaseStatComponent baseStat, ref EnemyHurtStateComponent hurt)
        {
            if (combat.HP <= 0 || hurt.State == EnemyHurtState.Death)
            {
                return;
            }

            // 处于硬直锁定时间内时不进行韧性恢复。
            if (hurt.State != EnemyHurtState.None && Time.frameCount < hurt.CanExitTick)
            {
                return;
            }

            combat.Poise = Mathf.Min(baseStat.MaxPoise, combat.Poise + baseStat.PoiseRecoverPerSec * Time.deltaTime);
            if (hurt.State != EnemyHurtState.None && Time.frameCount >= hurt.CanExitTick)
            {
                hurt.State = EnemyHurtState.None;
            }
        }
    }
}
