using Mirror;

namespace Core.Net.Room
{
    /// <summary>
    /// 防腐层：从具体 Transport/Mirror 采集连接质量。
    /// </summary>
    public interface IConnectionMetricsAdapter
    {
        /// <summary>为客户端（本地）填充统计。</summary>
        void FillClientMetrics(ConnectionStats stats);
        /// <summary>为服务器侧的某个连接填充统计。</summary>
        void FillServerMetrics(NetworkConnectionToClient conn, ConnectionStats stats);
    }
}
