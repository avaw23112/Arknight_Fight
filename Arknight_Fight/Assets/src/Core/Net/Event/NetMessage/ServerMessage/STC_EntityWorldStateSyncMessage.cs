using Core.Core.Attack;
using Mirror;

namespace Core.Net.NetEvent.ServerMessage
{
    /// <summary>
    /// 服务器广播：实体世界全量快照（单包）。
    /// </summary>
    public struct STC_EntityWorldStateSyncMessage : NetworkMessage
    {
        public ushort schemaVersion;
        public byte[] payload;
    }
}
