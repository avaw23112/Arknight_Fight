using Core.Core.Collector;
using Core.Entity;
using Core.Net;
using Mirror;

namespace Core.Net.Room
{
    /// <summary>
    /// 房间内的玩家实体，聚合网络标识、角色数据、连接状态与通信能力。
    /// </summary>
    public class Player
    {
        public NetworkIdentifyToken Id { get; set; } = NetworkIdentifyToken.None;
        public string Nickname { get; set; } = string.Empty;
        public CharacterToken CharacterToken { get; set; }
        public Character? CharacterRef { get; set; }
        public NetworkConnection? ConnRef { get; set; }
        public bool Ready { get; set; }
        public ConnectionStats Stats { get; } = new ConnectionStats();
        public PlayerCommChannel Comm { get; internal set; }
        
        // TODO: Avatar resource reference (根据后续资源系统填充)
    }
}
