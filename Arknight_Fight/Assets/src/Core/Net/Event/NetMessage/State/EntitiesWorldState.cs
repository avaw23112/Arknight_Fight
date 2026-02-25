namespace Core.Net.NetEvent.NetEvent.State
{
    /// <summary>
    /// 实体世界状态（全量快照），payload 由上层自定义序列化。
    /// </summary>
    public struct EntitiesWorldState
    {
        public ushort SchemaVersion;
        public byte[] Payload;
    }

}
