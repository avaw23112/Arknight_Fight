namespace Core.Core.Affect.Impact
{
    /// <summary>
    /// 冲击等级：用离散档位表达“受击程度”，便于策划/状态机做分支。
    /// - Light/Medium/Heavy：轻/中/重硬直
    /// - Knockdown：击倒（进入倒地状态）
    /// - Launch：击飞（上抛，通常要配合受力/位移）
    /// </summary>
    public enum ImpactLevel
    {
        Light,
        Medium,
        Heavy,
        Knockdown,
        Launch,
    }
}