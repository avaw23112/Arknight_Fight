using Core.Core.Attack;
using Mirror;
using UnityEngine;

namespace Core.Net.NetEvent.ServerMessage
{
    /// <summary>
    /// 服务器广播：创建实体（Boss/Enemy）。
    /// </summary>
    public struct STC_CreateEntityMessage : NetworkMessage
    {
        public bool isBoss;
        public ulong tokenId;
        public Vector3 position;
        public Quaternion rotation;
        public bool enablePhysics;
        public NetEntityToken netToken;
    }

    public struct STC_DestroyEntityMessage : NetworkMessage
    {
        public NetEntityToken netToken;
    }

    public struct STC_CreateEntitiesMessage : NetworkMessage
    {
        public STC_CreateEntityMessage[] items;
    }

    public struct STC_DestroyEntitiesMessage : NetworkMessage
    {
        public NetEntityToken[] tokens;
    }
}
