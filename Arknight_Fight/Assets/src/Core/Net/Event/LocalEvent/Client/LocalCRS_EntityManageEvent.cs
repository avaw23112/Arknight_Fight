using Core.Core.Attack;
using Core.Net.NetEvent.NetEvent.State;
using UnityEngine;

namespace Core.Net.NetEvent.ClientEvent
{
    /// <summary>
    /// 客户端收到服务器广播的实体创建事件后，本地分发。
    /// </summary>
    public struct LocalCRS_CreateEntityEvent
    {
        public bool isBoss;
        public ulong tokenId;
        public Vector3 position;
        public Quaternion rotation;
        public bool enablePhysics;
        public NetEntityToken netToken;
    }

    public struct LocalCRS_DestroyEntityEvent
    {
        public NetEntityToken netToken;
    }

    public struct LocalCRS_CreateEntitiesEvent
    {
        public LocalCRS_CreateEntityEvent[] items;
    }

    public struct LocalCRS_DestroyEntitiesEvent
    {
        public NetEntityToken[] tokens;
    }

    public struct LocalCRS_EntityWorldStateSyncEvent
    {
        public EntitiesWorldState state;
    }
}
