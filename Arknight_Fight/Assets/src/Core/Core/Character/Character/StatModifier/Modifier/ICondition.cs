namespace Core.Core.StatModifier.Modifier
{
    /// <summary>
    /// 条件接口：根据 Runtime 判断是否成立。
    /// </summary>
    public interface ICondition<TStat> where TStat : struct
    {
        bool IsMet(in TStat stat);
    }
}
