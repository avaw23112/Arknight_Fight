using kcp2k;
using Mirror;

namespace Core.Net.Room.Adapters
{
    /// <summary>
    /// 基于 KcpTransport 的简易统计，无反射强类型：仅提供 RTT，其余指标留空或聚合。
    /// </summary>
    public class MetricsAdapter : IConnectionMetricsAdapter
    {
        private readonly KcpTransport transport;

        public MetricsAdapter(KcpTransport transport)
        {
            this.transport = transport;
        }

        public void FillClientMetrics(ConnectionStats stats)
        {
            stats.RttSeconds = NetworkTime.rtt;
            // KcpTransport 暂未公开 per-connection 队列/速率，留空以保持防腐层可替换性
        }

        public void FillServerMetrics(NetworkConnectionToClient conn, ConnectionStats stats)
        {
            stats.RttSeconds = conn != null ? conn.rtt : 0;
        }
    }
}
