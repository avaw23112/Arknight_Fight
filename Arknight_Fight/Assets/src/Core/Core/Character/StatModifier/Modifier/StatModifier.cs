namespace Core.Core.StatModifier.Modifier
{

    /// <summary>
    /// ModifierOp（修饰器操作类型）：
    /// - AddFlat：加固定值，例如 +20生命
    /// - AddPct ：加法百分比桶，例如 +10%（先相加）
    /// - MulPct ：乘法百分比桶，例如 ×(1+10%)（更稀有、更强）
    /// 操作类型只影响修改操作的先后顺序。
    /// AddFlat 优先级高于 AddPct，而MulPct在最后
    /// </summary>
    public enum ModifierOp
    {
        AddFlat,
        AddPct,
        MulPct,
    }
    
    public interface IStatModifier<TStat> where TStat : struct
    {
        ModifierOp Op { get; }
        string Source { get; }
        ICondition<TStat>? Condition { get; }

        bool IsActive(in TStat stat);

        void Apply(in TStat originState, ref TStat stat);
    }
    
    public abstract class StatModifier<TStat> : IStatModifier<TStat> where TStat : struct
    {
        public abstract ModifierOp Op { get; }
        public abstract string Source { get; }
        public abstract ICondition<TStat>? Condition { get; }

        public bool IsActive(in TStat stat)
        {
            return Condition == null || Condition.IsMet(in stat);
        }

        public abstract void Apply(in TStat originState, ref TStat stat);
    }
}
