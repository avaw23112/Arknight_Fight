using System;
using Arch;
using Core.Core.BuffV2;
using Core.Core.StatModifier.Buff.Collector;
using UnityEngine;

namespace Core.Core.Entity.Enemy.Component
{
    [Flags]
    public enum EnemyCapabilityFlags : uint
    {
        None = 0,
        LockTarget = 1 << 0,
        Navigation = 1 << 1,
        Hurt = 1 << 2,
        Buff = 1 << 3,
        Projectile = 1 << 4,
        All = LockTarget | Navigation | Hurt | Buff | Projectile
    }

    [Flags]
    public enum EnemyDirtyFlags : uint
    {
        None = 0,
        Transform = 1 << 0,
        Target = 1 << 1,
        Navigation = 1 << 2,
        Combat = 1 << 3,
        Buff = 1 << 4,
        State = 1 << 5,
        Event = 1 << 6
    }

    public enum EnemyLodLevel : byte
    {
        Near = 0,
        Mid = 1,
        Far = 2
    }

    public enum EnemyMoveMode : byte
    {
        Chase = 0,
        KeepDistance = 1,
        Stand = 2
    }

    public enum EnemyNavCommandType : byte
    {
        None = 0,
        StartToTarget = 1,
        StartToPos = 2,
        Stop = 3,
        SetMode = 4
    }

    public enum EnemyHurtState : byte
    {
        None = 0,
        Light = 1,
        Heavy = 2,
        Launch = 3,
        Knockdown = 4,
        Death = 5
    }

    public enum EnemyBuffCommandType : byte
    {
        None = 0,
        Add = 1,
        Remove = 2,
        Refresh = 3
    }

    public struct EnemyIdentityComponent : IComponent
    {
        public int EnemyId;
        public int CampId;
        public uint SpawnTick;
    }

    public struct EnemyCapabilityMaskComponent : IComponent
    {
        public EnemyCapabilityFlags Flags;

        public static EnemyCapabilityMaskComponent Default => new EnemyCapabilityMaskComponent
        {
            Flags = EnemyCapabilityFlags.All
        };
    }

    public struct EnemyLodComponent : IComponent
    {
        public EnemyLodLevel LodLevel;
        public float DistanceToPlayer;
        public uint NextUpdateTick;
        public ushort BucketId;
    }

    public struct EnemyBlackboardComponent : IComponent
    {
        public Arch.Core.Entity PrimaryTarget;
        public float DesiredRange;
        public float ThreatScore;
        public byte BehaviorState;
    }

    public struct EnemyDirtyFlagsComponent : IComponent
    {
        public EnemyDirtyFlags Flags;
        public uint LastSentTick;
    }

    public struct EnemySyncShadowComponent : IComponent
    {
        public Vector3 LastPosition;
        public Vector3 LastVelocity;
        public Arch.Core.Entity LastTarget;
        public int LastHP;
        public float LastPoise;
        public EnemyHurtState LastHurtState;
    }

    public struct CmdLockTarget
    {
        public bool ForceUnlock;
        public Arch.Core.Entity ForceTarget;
        public byte Reason;
    }

    public struct CmdNav
    {
        public EnemyNavCommandType Type;
        public Arch.Core.Entity TargetEntity;
        public Vector3 TargetPosition;
        public EnemyMoveMode MoveMode;
    }

    public struct CmdApplyHit
    {
        public Arch.Core.Entity Source;
        public int Damage;
        public float PoiseDamage;
        public bool IsCritical;
        public byte InterruptLevel;
        public Vector3 Force;
        public Vector3 HitPoint;
        public uint Flags;
    }

    public struct CmdBuff
    {
        public EnemyBuffCommandType Type;
        public BuffToken BuffToken;
        public BuffTemplateId TemplateId;
        public float Duration;
        public float FrequenceIntervalOverride;
        public short StackDelta;
        public Arch.Core.Entity Source;
        public float Chance01;
        public int StatusTypeId;
        public int SkillId;
        public int ImmunityTagId;
        public float RollValue01;
        public BuffStatusApplyFlags StatusFlags;
        public BuffRemoveReason RemoveReason;
    }

    public struct CmdFireProjectile
    {
        public Vector3 SpawnPos;
        public Vector3 InitialDir;
        public Arch.Core.Entity TargetEntity;
        public uint ProjectileToken;
        public float ChargeRatio;
    }

    public struct EnemyCommandMailboxComponent : IComponent
    {
        public bool HasLockCmd;
        public CmdLockTarget LockCmd;

        public bool HasNavCmd;
        public CmdNav NavCmd;

        public bool HasHitCmd;
        public CmdApplyHit HitCmd;

        public bool HasBuffCmd;
        public CmdBuff BuffCmd;

        public bool HasProjectileCmd;
        public CmdFireProjectile ProjectileCmd;
    }

    public struct EnemyTargetRequestComponent : IComponent
    {
        public bool HasRequest;
        public bool ForceUnlock;
        public Arch.Core.Entity ForceTarget;
        public byte Reason;
    }

    public struct EnemyNavRequestComponent : IComponent
    {
        public bool HasRequest;
        public CmdNav Command;
    }

    public struct EnemyHitInboxComponent : IComponent
    {
        public bool HasHit;
        public CmdApplyHit Hit;
    }

    public struct EnemyBuffRequestComponent : IComponent
    {
        public bool HasRequest;
        public CmdBuff Command;
    }

    public enum BuffDurationPolicy : byte
    {
        Refresh = 0,
        Extend = 1,
        KeepMax = 2
    }

    public enum BuffStackPolicy : byte
    {
        Additive = 0,
        Override = 1,
        Clamp = 2
    }

    public struct EnemyStatBuffDefinition
    {
        public BuffToken Token;
        public short MaxStack;
        public float Duration;
        public float FrequenceInterval;
        public BuffDurationPolicy DurationPolicy;
        public BuffStackPolicy StackPolicy;
    }

    public struct EnemyProjectileRequestComponent : IComponent
    {
        public bool HasRequest;
        public CmdFireProjectile Command;
    }

    public struct TargetPolicyComponent : IComponent
    {
        public float SenseRadius;
        public float SenseFovDeg;
        public float LoseRadius;
        public byte MaxCandidate;
        public bool NeedLosCheck;
        public ushort RetargetCooldownTick;
        public float DistWeight;
        public float ThreatWeight;

        public static TargetPolicyComponent Default => new TargetPolicyComponent
        {
            SenseRadius = 18f,
            SenseFovDeg = 130f,
            LoseRadius = 24f,
            MaxCandidate = 12,
            NeedLosCheck = true,
            RetargetCooldownTick = 18,
            DistWeight = 1f,
            ThreatWeight = 0.3f
        };
    }

    public struct EnemyTargetRuntimeComponent : IComponent
    {
        public Arch.Core.Entity CurrentTarget;
        public uint LockStartTick;
        public uint RetargetBlockUntil;
        public Vector3 LastKnownTargetPos;
    }

    public struct EnemyPerceptionRuntimeComponent : IComponent
    {
        public byte CandidateCount;
        public Arch.Core.Entity BestToken;
        public float BestScore;
        public uint LastSenseTick;
    }

    public struct NavPolicyComponent : IComponent
    {
        public float NearDirectDistance;
        public float KeepDistance;
        public ushort RepathTickInterval;

        public static NavPolicyComponent Default => new NavPolicyComponent
        {
            NearDirectDistance = 3f,
            KeepDistance = 4f,
            RepathTickInterval = 12
        };
    }

    public struct NavTuningComponent : IComponent
    {
        public float MaxSpeed;
        public float Accel;
        public float Decel;
        public float SlopePenaltyScale;

        public static NavTuningComponent Default => new NavTuningComponent
        {
            MaxSpeed = 4f,
            Accel = 20f,
            Decel = 28f,
            SlopePenaltyScale = 1.8f
        };
    }

    public struct EnemyNavRuntimeComponent : IComponent
    {
        public EnemyMoveMode MoveMode;
        public EnemyNavCommandType State;
        public Vector2Int CurrentCell;
        public Vector2Int GoalCell;
        public Vector3 PreferredDir;
        public int FieldId;
        public uint FieldVersion;
        public uint LastPathTick;
        public Arch.Core.Entity TargetEntity;
        public Vector3 TargetPos;
    }

    public struct EnemyAvoidanceComponent : IComponent
    {
        public float Radius;
        public Vector3 PreferredVelocity;
        public Vector3 SolvedVelocity;
        public byte MaxNeighbors;
        public float TimeHorizon;
        public byte NeighborCount;
        public Vector3 Separation;

        public static EnemyAvoidanceComponent Default => new EnemyAvoidanceComponent
        {
            Radius = 0.45f,
            PreferredVelocity = Vector3.zero,
            SolvedVelocity = Vector3.zero,
            MaxNeighbors = 8,
            TimeHorizon = 0.75f,
            NeighborCount = 0,
            Separation = Vector3.zero
        };
    }

    public struct CombatBaseStatComponent : IComponent
    {
        public int MaxHP;
        public float MaxPoise;
        public byte SuperArmorLevel;
        public float PoiseRecoverPerSec;

        public static CombatBaseStatComponent Default => new CombatBaseStatComponent
        {
            MaxHP = 100,
            MaxPoise = 100f,
            SuperArmorLevel = 0,
            PoiseRecoverPerSec = 12f
        };
    }

    public struct EnemyCombatRuntimeComponent : IComponent
    {
        public int HP;
        public float Poise;
        public uint LastHitTick;
    }

    public struct HurtPolicyComponent : IComponent
    {
        public float LightThreshold;
        public float HeavyThreshold;
        public float LaunchThreshold;
        public uint HitLockTick;

        public static HurtPolicyComponent Default => new HurtPolicyComponent
        {
            LightThreshold = 10f,
            HeavyThreshold = 30f,
            LaunchThreshold = 50f,
            HitLockTick = 6
        };
    }

    public struct EnemyInterruptStateComponent : IComponent
    {
        public byte ActionResistLevel;
        public uint HitLockEndTick;
        public bool CanInterrupt;
    }

    public struct EnemyHurtStateComponent : IComponent
    {
        public EnemyHurtState State;
        public uint EnterTick;
        public Vector3 PendingForce;
        public uint CanExitTick;
    }

    public struct EnemyHitResolvedComponent : IComponent
    {
        public bool HasResolved;
        public int FinalDamage;
        public float FinalPoiseDamage;
        public byte FinalInterruptLevel;
        public Vector3 FinalForce;
    }

    public struct EnemyBuffContainerComponent : IComponent
    {
        public struct RuntimeSlot
        {
            public bool Active;
            public BuffToken Token;
            public short Stack;
            public float EndTime;
            public float FrequenceInterval;
            public float FrequenceAccumulator;
            public Arch.Core.Entity Source;
        }

        public enum RuntimeEventType : byte
        {
            None = 0,
            Added = 1,
            Refreshed = 2,
            Removed = 3,
            Expired = 4,
            Frequence = 5
        }

        public struct RuntimeEvent
        {
            public RuntimeEventType Type;
            public BuffToken Token;
            public short Stack;
            public byte Slot;
            public Arch.Core.Entity Source;
        }

        public RuntimeSlot Slot0;
        public RuntimeSlot Slot1;
        public RuntimeSlot Slot2;
        public RuntimeSlot Slot3;
        public RuntimeSlot Slot4;
        public RuntimeSlot Slot5;
        public RuntimeSlot Slot6;
        public RuntimeSlot Slot7;

        public byte EventCount;
        public RuntimeEvent Event0;
        public RuntimeEvent Event1;
        public RuntimeEvent Event2;
        public RuntimeEvent Event3;
        public RuntimeEvent Event4;
        public RuntimeEvent Event5;
        public RuntimeEvent Event6;
        public RuntimeEvent Event7;

        // 兼容旧逻辑残留读写，后续可移除。
        public bool Active;
        public BuffToken BuffToken;
        public float RemainTime;
        public short Stack;
        public Arch.Core.Entity Source;
    }

    public struct EnemyStatModifierAggregateComponent : IComponent
    {
        public float DamageInMul;
        public float PoiseInMul;
        public float MoveSpeedMul;
        public short InterruptResistAdd;

        public static EnemyStatModifierAggregateComponent Identity => new EnemyStatModifierAggregateComponent
        {
            DamageInMul = 1f,
            PoiseInMul = 1f,
            MoveSpeedMul = 1f,
            InterruptResistAdd = 0
        };
    }

    public struct BuffResistTagComponent : IComponent
    {
        // 仅保留历史兼容字段；新 StatBuff 逻辑不使用位掩码免疫。
        public uint ImmuneMask;
        public float ResistPct;
    }

    public struct ProjectileWeaponConfigComponent : IComponent
    {
        public float Speed;
        public float GravityScale;
        public float LifeTime;
        public float Radius;
        public float ExplosionRadius;

        public static ProjectileWeaponConfigComponent Default => new ProjectileWeaponConfigComponent
        {
            Speed = 12f,
            GravityScale = 1f,
            LifeTime = 5f,
            Radius = 0.15f,
            ExplosionRadius = 0f
        };
    }

    public struct EnemyChargeRuntimeComponent : IComponent
    {
        public bool IsCharging;
        public uint ChargeEndTick;
    }

    public struct ProjectileTag : IComponent
    {
    }

    public struct ProjectileRuntimeComponent : IComponent
    {
        public Arch.Core.Entity Owner;
        public Vector3 Velocity;
        public float RemainTime;
        public float DamageScale;
        public float Radius;
        public uint ProjectileToken;
    }

    public struct ProjectileHitContextComponent : IComponent
    {
        public bool HasHit;
        public Arch.Core.Entity HitEntity;
        public Vector3 HitPoint;
    }

    public struct ProjectileDestroyTag : IComponent
    {
        public bool PendingDestroy;
    }
}
