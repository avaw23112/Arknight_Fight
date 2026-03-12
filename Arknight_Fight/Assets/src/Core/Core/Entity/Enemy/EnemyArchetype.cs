using Arch.Core.Extensions;
using Core.Core.Entity.Enemy.Collector;
using Core.Core.Entity.Enemy.Component;
using Core.Core.StatModifier.Buff.Collector;
using Core.Entity;
using Core.Graph.PhysicsWrapper;
using UnityEngine;

namespace Core.Core.Entity.Enemy
{
    /// <summary>
    /// 敌人原型基类：子类在 Configure 中写入静态业务数据。
    /// </summary>
    public abstract class EnemyArchetype : LogicEntityArchetype
    {
        /// <summary>
        /// 敌人公共组件初始化入口：EntityManager 创建固定签名后调用，子类可重写。
        /// </summary>
        public virtual void Initialize()
        {
           
        }

        internal void InitializeEntity( in LogicEntityBuildContext context,
                                      EnemyArchetypeToken        token,
                                      bool                       enablePhysics,
                                      bool                       enableCollision,
                                      in PhysicsProbeConfig      probeConfig)
        {
             var entity = context.Entity;
            CombatBaseStatComponent baseStat = CombatBaseStatComponent.Default;
            entity.Set(new PositionComponent { Value = context.Spawn.Position });
            entity.Set(new RotationComponent { Value = context.Spawn.Rotation });
            entity.Set(new EnemyTag());
            entity.Set(new ArchetypeInfoComponent
            {
                IsBoss = false,
                ArchetypeTokenId = token.Value,
                ActorArchetypeTokenId = token.Value,
                EnablePhysicsAtSpawn = context.Spawn.EnablePhysics
            });
            entity.Set(new ViewComponent { gameObject = null });

            entity.Set(new EnemyIdentityComponent
            {
                EnemyId = unchecked((int)token.Value),
                CampId = 1,
                SpawnTick = (uint)Mathf.Max(0, Time.frameCount)
            });
            entity.Set(EnemyCapabilityMaskComponent.Default);
            entity.Set(new EnemyLodComponent
            {
                LodLevel = EnemyLodLevel.Far,
                DistanceToPlayer = float.MaxValue,
                NextUpdateTick = 0,
                BucketId = 0
            });
            entity.Set(new EnemyBlackboardComponent
            {
                PrimaryTarget = Arch.Core.Entity.Null,
                DesiredRange = 2f,
                ThreatScore = 0f,
                BehaviorState = 0
            });
            entity.Set(new EnemyDirtyFlagsComponent
            {
                Flags = EnemyDirtyFlags.None,
                LastSentTick = 0
            });
            entity.Set(new EnemySyncShadowComponent
            {
                LastPosition = context.Spawn.Position,
                LastVelocity = Vector3.zero,
                LastTarget = Arch.Core.Entity.Null,
                LastHP = baseStat.MaxHP,
                LastPoise = baseStat.MaxPoise,
                LastHurtState = EnemyHurtState.None
            });

            entity.Set(new EnemyTargetRequestComponent());
            entity.Set(new EnemyNavRequestComponent());
            entity.Set(new EnemyHitInboxComponent());
            
            entity.Set(TargetPolicyComponent.Default);
            entity.Set(new EnemyTargetRuntimeComponent
            {
                CurrentTarget = Arch.Core.Entity.Null,
                LockStartTick = 0,
                RetargetBlockUntil = 0,
                LastKnownTargetPos = Vector3.zero
            });
            entity.Set(new EnemyPerceptionRuntimeComponent
            {
                CandidateCount = 0,
                BestToken = Arch.Core.Entity.Null,
                BestScore = float.MinValue,
                LastSenseTick = 0
            });

            entity.Set(NavPolicyComponent.Default);
            entity.Set(NavTuningComponent.Default);
            entity.Set(new EnemyNavRuntimeComponent
            {
                MoveMode = EnemyMoveMode.Chase,
                State = EnemyNavCommandType.None,
                CurrentCell = Vector2Int.zero,
                GoalCell = Vector2Int.zero,
                PreferredDir = Vector3.zero,
                FieldId = 0,
                FieldVersion = 0,
                LastPathTick = 0,
                TargetEntity = Arch.Core.Entity.Null,
                TargetPos = Vector3.zero
            });
            entity.Set(EnemyAvoidanceComponent.Default);
            entity.Set(new KinematicVelocityComponent { Velocity = Vector3.zero });
            entity.Set(new KinematicDeltaComponent { Delta = Vector3.zero });
            entity.Set(RigidbodyComponent.Default);

            entity.Set(baseStat);
            entity.Set(new EnemyCombatRuntimeComponent
            {
                HP = baseStat.MaxHP,
                Poise = baseStat.MaxPoise,
                LastHitTick = 0
            });
            entity.Set(HurtPolicyComponent.Default);
            entity.Set(new EnemyInterruptStateComponent
            {
                ActionResistLevel = 0,
                HitLockEndTick = 0,
                CanInterrupt = false
            });
            entity.Set(new EnemyHurtStateComponent
            {
                State = EnemyHurtState.None,
                EnterTick = 0,
                PendingForce = Vector3.zero,
                CanExitTick = 0
            });
            entity.Set(new EnemyHitResolvedComponent
            {
                HasResolved = false,
                FinalDamage = 0,
                FinalPoiseDamage = 0f,
                FinalInterruptLevel = 0,
                FinalForce = Vector3.zero
            });
            entity.Set(new EnemyBuffContainerComponent
            {
                Active = false,
                BuffToken = BuffToken.Invalid,
                RemainTime = 0f,
                Stack = 0,
                Source = Arch.Core.Entity.Null
            });
            entity.Set(EnemyStatModifierAggregateComponent.Identity);
            entity.Set(new BuffResistTagComponent
            {
                ImmuneMask = 0,
                ResistPct = 0f
            });
            entity.Set(ProjectileWeaponConfigComponent.Default);
            entity.Set(new EnemyChargeRuntimeComponent
            {
                IsCharging = false,
                ChargeEndTick = 0
            });

            if (enablePhysics)
            {
                entity.Set(new PhysicsProbeComponent { Config = probeConfig });
                entity.Set(new PhysicsContactComponent());
                entity.Set(enableCollision ? CollisionToggleComponent.On : CollisionToggleComponent.Off);
            }
        }
    }
}
