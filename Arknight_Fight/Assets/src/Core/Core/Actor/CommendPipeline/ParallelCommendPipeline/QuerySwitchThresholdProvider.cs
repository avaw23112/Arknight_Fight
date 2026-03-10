namespace Tools.CommendPipeline.Runtime
{
    /// <summary>
    /// Query 切换阈值提供器：
    /// 仅依据“命令数量”做路径选择，不引入密度或其它复杂策略。
    /// </summary>
    public abstract class QuerySwitchThresholdProvider
    {
        /// <summary>
        /// 命令数量严格大于该值时，切换到 Query 路径。
        /// 业务可按具体负载覆写。
        /// </summary>
        protected virtual int GetQuerySwitchCount()
        {
            return 128;
        }

        protected bool ShouldUseQuery(int commandCount)
        {
            return commandCount > GetQuerySwitchCount();
        }
    }
}
