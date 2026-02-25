namespace Core.Net.Room
{
    /// <summary>
    /// 可由不同 Transport 适配层填充的连接质量数据。
    /// </summary>
    public class ConnectionStats
    {
        /// <summary>往返时延，秒。</summary>
        public double RttSeconds { get; set; }
        /// <summary>估算丢包比例，0-1，可由适配层近似或置空。</summary>
        public double? LossRatio { get; set; }
        /// <summary>上行速率 Bytes/s。</summary>
        public long? SendRateBytes { get; set; }
        /// <summary>下行速率 Bytes/s。</summary>
        public long? ReceiveRateBytes { get; set; }
        /// <summary>发送队列长度。</summary>
        public int? SendQueue { get; set; }
        /// <summary>接收队列长度。</summary>
        public int? ReceiveQueue { get; set; }
    }
}
