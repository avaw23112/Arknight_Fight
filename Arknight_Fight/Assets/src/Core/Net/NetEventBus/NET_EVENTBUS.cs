using System;
using Mirror;

namespace Core.Net.NetEventBus
{
    public partial class NET_EVENTBUS
    {
        /// <summary>
        /// 订阅网络消息
        /// </summary>
        /// <param name="handler"></param>
        /// <typeparam name="NetMsg"></typeparam>
        public static void Subscribe<NetMsg>(Action<NetMsg> handler) where NetMsg :struct, NetworkMessage
        {
            NetworkClient.RegisterHandler<NetMsg>(handler);
        }
        
        /// <summary>
        /// 取消订阅
        /// </summary>
        /// <typeparam name="NetMsg"></typeparam>
        public static void Unsubscribe<NetMsg>()where NetMsg :struct, NetworkMessage
        {
            NetworkClient.UnregisterHandler<NetMsg>();
        }
        
        /// <summary>
        /// 客户端向服务器发送请求
        /// </summary>
        /// <param name="msg"></param>
        /// <typeparam name="NetMsg"></typeparam>
        public static void Commend<NetMsg>(NetMsg msg) where NetMsg :struct, NetworkMessage
        {
            if (!NetworkClient.active)
                return;
            if(!NetworkClient.Ready())
                return;

            NetworkClient.Send(msg);
        }
        
        /// <summary>
        ///  Broadcast：服务器广播事件给所有客户端
        /// </summary>
        /// <param name="msg"></param>
        /// <typeparam name="NetMsg"></typeparam>
        public static void Broadcast<NetMsg>(NetMsg msg) where NetMsg :struct, NetworkMessage
        {
            if (!NetworkServer.active)
                return;

            NetworkServer.SendToAll(msg);
        }

        /// <summary>
        ///  SendTo：服务器单播事件给某个客户端
        /// </summary>
        /// <param name="conn"></param>
        /// <param name="msg"></param>
        /// <typeparam name="NetMsg"></typeparam>
        public static void SendTo<NetMsg>(NetworkConnectionToClient conn, NetMsg msg) where NetMsg :struct, NetworkMessage
        {
            if (!NetworkServer.active || conn == null)
                return;

            conn.Send(msg);
        }
    }
}