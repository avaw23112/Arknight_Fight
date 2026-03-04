using Core.Core.StatModifier.Context;

namespace Core.Core.Context
{
    public struct BaseMovementState
    {
        public float MoveSpeed;
        public float CrouchSpeed;
        public float RunSpeed;
        public float JumpHeightAmount;
    }

    public struct BaseDodgeState
    {
        public float CooldownSec;
        public float StartupSec;
        public float ActiveSec;
        public float RecoverySec;

        public float Distance;
        public float MaxSpeed;
        public float RecoveryBraking;
        public float MinInputMagnitude;

        public bool EnableInvulnerability;
        public float InvulnerabilityStartSec;
        public float InvulnerabilityEndSec;
        public bool DisableHurtboxQueryInActive;
        public bool DisableAgentCollisionInActive;

        public bool AllowAirDodge;
        public bool KeepVerticalVelocity;
        public string AnimationStateName;

        public static BaseDodgeState Default => new BaseDodgeState
        {
            CooldownSec = 0.45f,
            StartupSec = 0.05f,
            ActiveSec = 0.18f,
            RecoverySec = 0.20f,
            Distance = 3.2f,
            MaxSpeed = 14f,
            RecoveryBraking = 18f,
            MinInputMagnitude = 0.1f,
            EnableInvulnerability = true,
            InvulnerabilityStartSec = 0.03f,
            InvulnerabilityEndSec = 0.21f,
            DisableHurtboxQueryInActive = true,
            DisableAgentCollisionInActive = true,
            AllowAirDodge = false,
            KeepVerticalVelocity = true,
            AnimationStateName = "Dodge",
        };
    }

    public struct BaseAttackState
    {
        public float ComboQueueOpenNormalized;
        public float ComboQueueCloseNormalized;
        public float AttackEndNormalized;
        public bool HeavyPriorityOverLight;

        public static BaseAttackState Default => new BaseAttackState
        {
            ComboQueueOpenNormalized = 0.35f,
            ComboQueueCloseNormalized = 0.9f,
            AttackEndNormalized = 0.98f,
            HeavyPriorityOverLight = true,
        };
    }

}
