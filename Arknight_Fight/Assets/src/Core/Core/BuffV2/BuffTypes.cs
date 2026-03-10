using System;

namespace Core.Core.BuffV2
{
    public readonly struct BuffTemplateId : IEquatable<BuffTemplateId>
    {
        public readonly int Value;

        public BuffTemplateId(int value)
        {
            Value = value;
        }

        public bool IsValid => Value > 0;

        public bool Equals(BuffTemplateId other)
        {
            return Value == other.Value;
        }

        public override bool Equals(object obj)
        {
            return obj is BuffTemplateId other && Equals(other);
        }

        public override int GetHashCode()
        {
            return Value;
        }

        public override string ToString()
        {
            return $"BuffTemplateId({Value})";
        }

        public static bool operator ==(BuffTemplateId left, BuffTemplateId right)
        {
            return left.Equals(right);
        }

        public static bool operator !=(BuffTemplateId left, BuffTemplateId right)
        {
            return !left.Equals(right);
        }
    }

    public readonly struct BuffInstanceId : IEquatable<BuffInstanceId>
    {
        public readonly int Value;

        public BuffInstanceId(int value)
        {
            Value = value;
        }

        public bool IsValid => Value > 0;

        public bool Equals(BuffInstanceId other)
        {
            return Value == other.Value;
        }

        public override bool Equals(object obj)
        {
            return obj is BuffInstanceId other && Equals(other);
        }

        public override int GetHashCode()
        {
            return Value;
        }

        public override string ToString()
        {
            return $"BuffInstanceId({Value})";
        }

        public static bool operator ==(BuffInstanceId left, BuffInstanceId right)
        {
            return left.Equals(right);
        }

        public static bool operator !=(BuffInstanceId left, BuffInstanceId right)
        {
            return !left.Equals(right);
        }
    }

    public enum BuffKind : byte
    {
        Attribute = 1,
        Effect = 2,
        Status = 3,
        Trigger = 4,
        Periodic = 5,
        Tag = 6
    }

    public enum CombatStatId : ushort
    {
        None = 0,
        MaxHp = 1,
        Attack = 2,
        Defense = 3,
        MoveSpeed = 4,
        CritRate = 5,
        CritDamage = 6,
        AttackSpeed = 7
    }

    public enum BuffSemanticPoint : ushort
    {
        None = 0,
        AttributeFlatAdd = 100,
        AttributePercentAdd = 101,
        AttributeFinalMultiply = 102,
        AttributeOverride = 103,
        EffectDamageFlatAdd = 200,
        EffectDamagePercentAdd = 201,
        EffectDamageFinalMultiply = 202,
        EffectDamageOverride = 203,
        EffectPoiseFlatAdd = 220,
        EffectPoisePercentAdd = 221,
        EffectPoiseFinalMultiply = 222,
        EffectPoiseOverride = 223,
        EffectCancel = 240,
        StatusChanceAdd = 300,
        StatusChanceMultiply = 301,
        StatusDurationAdd = 302,
        StatusDurationMultiply = 303,
        StatusStackAdd = 304,
        StatusMaxDurationClamp = 305,
        StatusCancel = 306,
        StatusBypassImmunity = 307
    }

    [Flags]
    public enum BuffStatusApplyFlags : uint
    {
        None = 0,
        IgnoreChance = 1 << 0,
        IgnoreImmunity = 1 << 1
    }

    public enum BuffContextValueKind : int
    {
        None = 0,
        EventValue = 1,
        EffectBaseDamage = 2,
        EffectBasePoiseDamage = 3,
        StatusBaseChance = 4,
        StatusBaseDuration = 5,
        StatusBaseStacks = 6
    }

    public enum BuffRemoveReason : byte
    {
        Manual = 1,
        Expired = 2,
        Dispelled = 3,
        Death = 4,
        LeaveScene = 5
    }

    public enum BuffEventKind : ushort
    {
        None = 0,
        OnBuffAdded = 1,
        OnBuffRemoved = 2,
        OnBuffStackChanged = 3,
        OnPeriodic = 4,
        OnHit = 10,
        OnDamageTaken = 11,
        OnKill = 12,
        OnCrit = 13,
        OnSkillCast = 14
    }

    public enum BuffActionTarget : byte
    {
        Owner = 1,
        Source = 2,
        Target = 3
    }
}
