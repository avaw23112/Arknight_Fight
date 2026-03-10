using Arch;
using Arch.Tools;
using Attributes;
using Core.Core.BuffV2;
using Core.Core.BuffV2.Context;
using Core.Core.BuffV2.Runtime;
using Core.Core.BuffV2.Service;
using Core.Core.Entity.Enemy.Component;
using Core.Graph.PhysicsWrapper;
using LayerBase.LayerHub;
using Layers;
using UnityEngine;
using UnityEngine.Scripting;

namespace Core.Core.Entity.Enemy.System
{
    [System]
    [After(typeof(EnemyCommandDispatchSystem))]
    [After(typeof(EnemyProjectileHitEmitSystem))]
    [Before(typeof(EnemyHitResolvePipelineSystem))]
    [Preserve]
    public class EnemyHitBuffEffectResolveSystem : UpdateSystem<EnemyHitInboxComponent>
    {
        private static IBuffFacade buffFacade;

        protected override void Run(Arch.Core.Entity entity, ref EnemyHitInboxComponent inbox)
        {
            if (!inbox.HasHit)
            {
                return;
            }

            buffFacade ??= LayerHub.ResolveInstance<CoreLayer>()?.GetService<IBuffFacade>();
            if (buffFacade == null)
            {
                return;
            }

            CmdApplyHit hit = inbox.Hit;
            var context = new BuffEffectContext(
                hit.Source,
                entity,
                hit.Damage,
                hit.PoiseDamage,
                hit.IsCritical,
                0,
                0,
                hit.Flags);

            BuffEffectResult result = buffFacade.ResolveEffect(in context);
            if (result.IsCancelled)
            {
                inbox.HasHit = false;
                return;
            }

            hit.Damage = Mathf.Max(0, Mathf.RoundToInt(result.FinalDamage));
            hit.PoiseDamage = Mathf.Max(0f, result.FinalPoiseDamage);
            inbox.Hit = hit;
        }
    }

    [System]
    [After(typeof(EnemyHitBuffEffectResolveSystem))]
    [Before(typeof(EnemyCombatHitApplySystem))]
    [Before(typeof(EnemyHitInterruptPipelineSystem))]
    [Preserve]
    public class EnemyHitResolvePipelineSystem : UpdateSystem<EnemyHitInboxComponent, CombatBaseStatComponent, EnemyStatModifierAggregateComponent, EnemyHitResolvedComponent>
    {
        protected override void Run(Arch.Core.Entity entity, ref EnemyHitInboxComponent inbox, ref CombatBaseStatComponent baseStat, ref EnemyStatModifierAggregateComponent modifier, ref EnemyHitResolvedComponent resolved)
        {
            if (!inbox.HasHit)
            {
                return;
            }

            CmdApplyHit hit = inbox.Hit;
            inbox.HasHit = false;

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

    [System]
    [After(typeof(EnemyHitResolvePipelineSystem))]
    [Before(typeof(EnemyHurtStatePipelineSystem))]
    [Preserve]
    public class EnemyCombatHitApplySystem : UpdateSystem<EnemyHitResolvedComponent, EnemyCombatRuntimeComponent, EnemyDirtyFlagsComponent>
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

    [System]
    [After(typeof(EnemyHitResolvePipelineSystem))]
    [Before(typeof(EnemyHurtStatePipelineSystem))]
    [Preserve]
    public class EnemyHitInterruptPipelineSystem : UpdateSystem<EnemyHitResolvedComponent, CombatBaseStatComponent, EnemyInterruptStateComponent>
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

    [System]
    [After(typeof(EnemyCombatHitApplySystem))]
    [After(typeof(EnemyHitInterruptPipelineSystem))]
    [Before(typeof(EnemyHurtForcePipelineSystem))]
    [Preserve]
    public class EnemyHurtStatePipelineSystem : UpdateSystem<EnemyHitResolvedComponent, EnemyCombatRuntimeComponent, HurtPolicyComponent, EnemyInterruptStateComponent, EnemyHurtStateComponent, EnemyDirtyFlagsComponent>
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

    [System]
    [After(typeof(EnemyHurtStatePipelineSystem))]
    [Preserve]
    public class EnemyHurtForcePipelineSystem : UpdateSystem<EnemyHurtStateComponent, RigidbodyComponent>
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

    [System]
    [Preserve]
    public class EnemyPoiseRecoverPipelineSystem : UpdateSystem<EnemyCombatRuntimeComponent, CombatBaseStatComponent, EnemyHurtStateComponent>
    {
        protected override void Run(Arch.Core.Entity entity, ref EnemyCombatRuntimeComponent combat, ref CombatBaseStatComponent baseStat, ref EnemyHurtStateComponent hurt)
        {
            if (combat.HP <= 0 || hurt.State == EnemyHurtState.Death)
            {
                return;
            }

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

    [System]
    [After(typeof(EnemyCommandDispatchSystem))]
    [Preserve]
    public class EnemyBuffV2RequestSystem : UpdateSystem<EnemyBuffRequestComponent>
    {
        private static IBuffFacade buffFacade;
        private static IBuffTemplateRepository templateRepository;

        protected override void Run(Arch.Core.Entity entity, ref EnemyBuffRequestComponent request)
        {
            if (!request.HasRequest)
            {
                return;
            }

            request.HasRequest = false;
            CmdBuff command = request.Command;

            buffFacade ??= LayerHub.ResolveInstance<CoreLayer>()?.GetService<IBuffFacade>();
            templateRepository ??= LayerHub.ResolveInstance<CoreLayer>()?.GetService<IBuffTemplateRepository>();
            if (buffFacade == null)
            {
                return;
            }

            if (!command.TemplateId.IsValid)
            {
                if (command.BuffToken.IsValid)
                {
                    ArchLog.LogWarning("EnemyBuffRequestComponent currently requires BuffTemplateId for BuffV2. Legacy BuffToken mapping will be handled during migration.");
                }
                return;
            }

            switch (command.Type)
            {
                case EnemyBuffCommandType.Add:
                case EnemyBuffCommandType.Refresh:
                    ResolveStatusApply(entity, command);
                    break;
                case EnemyBuffCommandType.Remove:
                    buffFacade.TryRemoveFirst(
                        entity,
                        command.TemplateId,
                        command.RemoveReason == 0 ? BuffRemoveReason.Manual : command.RemoveReason,
                        out _);
                    break;
            }
        }

        private void ResolveStatusApply(Arch.Core.Entity target, CmdBuff command)
        {
            float baseDuration = ResolveBaseDuration(command.TemplateId, command.Duration);
            float baseChance = command.Chance01 > 0f ? Mathf.Clamp01(command.Chance01) : 1f;
            short baseStacks = (short)Mathf.Max(1, command.StackDelta == 0 ? 1 : command.StackDelta);
            float rollValue = ResolveRollValue(baseChance, command);

            var context = new BuffStatusApplyContext(
                command.Source,
                target,
                command.TemplateId,
                baseChance,
                baseDuration,
                baseStacks,
                command.StatusTypeId,
                command.SkillId,
                command.ImmunityTagId,
                rollValue,
                command.StatusFlags);

            buffFacade.ResolveStatusApply(in context, out _);
        }

        private float ResolveBaseDuration(BuffTemplateId templateId, float duration)
        {
            if (duration >= 0f)
            {
                return duration;
            }

            if (templateRepository != null &&
                templateRepository.TryGet(templateId, out BuffTemplate template))
            {
                return Mathf.Max(0f, template.DefaultDuration);
            }

            return 0f;
        }

        private static float ResolveRollValue(float baseChance, CmdBuff command)
        {
            if ((command.StatusFlags & BuffStatusApplyFlags.IgnoreChance) != 0 || baseChance >= 1f)
            {
                return 0f;
            }

            if (command.RollValue01 > 0f)
            {
                return Mathf.Clamp01(command.RollValue01);
            }

            return Random.value;
        }
    }
}
