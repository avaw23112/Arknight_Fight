using System;
using Arch.Tools;
using Mirror;

namespace Core.Net.NetEventBus
{
    public partial class NET_EVENTBUS
    {
        public static bool IsHost => NetworkServer.active && NetworkClient.active;
        public static bool IsClient => NetworkClient.active && !NetworkServer.active;
        public static bool IsServer => NetworkServer.active && !NetworkClient.active;
        
        /// <summary>
        /// 订阅网络消息
        /// </summary>
        /// <param name="handler"></param>
        /// <typeparam name="NetMsg"></typeparam>
        public static void SubscribeClient<NetMsg>(Action<NetMsg> handler) where NetMsg :struct, NetworkMessage
        {
            NetworkClient.RegisterHandler<NetMsg>(handler);
        }
        
        /// <summary>
        /// 取消订阅
        /// </summary>
        /// <typeparam name="NetMsg"></typeparam>
        public static void UnsubscribeClient<NetMsg>()where NetMsg :struct, NetworkMessage
        {
            NetworkClient.UnregisterHandler<NetMsg>();
        }
        
        /// <summary>
        /// 服务器：订阅某种网络消息（客户端发来时回调）
        /// </summary>
        /// <param name="handler">
        /// handler：回调函数；当服务器收到 NetMsg 时调用。
        /// - 第一个参数 conn：哪个客户端发来的（关键！）
        /// - 第二个参数 msg：消息内容
        /// </param>
        /// <param name="requireAuthentication">
        /// requireAuthentication：是否要求该连接已认证才处理该消息；默认 true。:contentReference[oaicite:17]{index=17}
        /// </param>
        /// <typeparam name="NetMsg">NetMsg：消息类型</typeparam>
        public static void SubscribeServer<NetMsg>(Action<NetworkConnectionToClient, NetMsg> handler, bool requireAuthentication = true)
            where NetMsg : struct, NetworkMessage
        {
            NetworkServer.RegisterHandler<NetMsg>(handler, requireAuthentication);
        }

        /// <summary>
        /// 服务器：取消订阅某种网络消息
        /// </summary>
        /// <typeparam name="NetMsg">NetMsg：要取消的消息类型</typeparam>
        public static void UnsubscribeServer<NetMsg>()
            where NetMsg : struct, NetworkMessage
        {
            NetworkServer.UnregisterHandler<NetMsg>();
        }
        
        /// <summary>
        /// 客户端 -> 服务器：发送消息
        /// </summary>
        /// <param name="msg">
        /// msg：要发送的数据包（struct）；会被 Mirror 序列化后发给服务器。:contentReference[oaicite:12]{index=12}
        /// </param>
        /// <param name="channelId">
        /// channelId：通道；默认可靠 Channels.Reliable。:contentReference[oaicite:13]{index=13}
        /// </param>
        /// <typeparam name="NetMsg">NetMsg：消息类型</typeparam>
        /// <returns>是否发送成功（连接状态不满足则 false）</returns>
        public static bool SendToServer<NetMsg>(NetMsg msg, int channelId = Channels.Reliable)
            where NetMsg : struct, NetworkMessage
        {
            // NetworkClient.isConnected：是否已连接完成（比 active 更适合用来判断“能不能发”）。:contentReference[oaicite:14]{index=14}
            if (!NetworkClient.isConnected)
            {
                return false;               // 未连接完成：不发送
            }

            if (!IsClient)
            {
                return false;
            }

            NetworkClient.Send(msg, channelId);

            return true;                    // 走到这里说明“已调用发送”
        }
        
        /// <summary>
        /// 服务器：广播给所有客户端
        /// </summary>
        /// <param name="msg">msg：要广播的消息</param>
        /// <param name="channelId">channelId：通道（默认可靠）</param>
        /// <param name="sendToReadyOnly">
        /// sendToReadyOnly：是否只发给“已 ready”的客户端。
        /// - Mirror 的 SendToAll 默认 sendToReadyOnly=false，连未 ready 的也会收到。:contentReference[oaicite:20]{index=20}
        /// - 如果你不想发给加载中/未进世界的连接：传 true，或直接用 NetworkServer.SendToReady。:contentReference[oaicite:21]{index=21}
        /// </param>
        /// <typeparam name="NetMsg">NetMsg：消息类型</typeparam>
        /// <returns>是否调用成功（服务器未启动则 false）</returns>
        public static bool Broadcast<NetMsg>(NetMsg msg, int channelId = Channels.Reliable, bool sendToReadyOnly = true)
            where NetMsg : struct, NetworkMessage
        {
            // NetworkServer.active：服务器是否已启动。:contentReference[oaicite:22]{index=22}
            if (!NetworkServer.active)
            {
                return false;               
            }

            NetworkServer.SendToAll(msg, channelId, sendToReadyOnly);

            return true;
        }
        
        public static bool BroadcastExpect<NetMsg>(NetMsg msg,NetworkConnectionToClient expect_conn, int channelId = Channels.Reliable, bool sendToReadyOnly = true)
            where NetMsg : struct, NetworkMessage
        {
            // NetworkServer.active：服务器是否已启动。:contentReference[oaicite:22]{index=22}
            if (!NetworkServer.active)
            {
                return false;               
            }

            foreach (var connections in NetworkServer.connections.Values)
            {
                if (connections == expect_conn)
                    continue;
                connections.Send(msg,channelId);
            }
            return true;
        }

        public static bool BroadcastExpect<NetMsg>(NetMsg msg, NetworkIdentifyToken expect_conn,
                                                   int    channelId = Channels.Reliable, bool sendToReadyOnly = true)
            where NetMsg : struct, NetworkMessage
        {
            if (!NetworkServer.active)
            {
                return false;
            }
            var conn = NetworkServer.connections[expect_conn.Id];
            BroadcastExpect(msg, conn, channelId, sendToReadyOnly);
            return true;
        }

        /// <summary>
        /// 服务器：单播给某个客户端
        /// </summary>
        /// <param name="conn">
        /// conn：目标客户端连接（NetworkConnectionToClient）
        /// - 服务器端每个客户端都有一个对应的 conn（你在 handler 的第一个参数就能拿到）
        /// </param>
        /// <param name="msg">msg：要发送的消息</param>
        /// <param name="channelId">channelId：通道（默认可靠）</param>
        /// <typeparam name="NetMsg">NetMsg：消息类型</typeparam>
        /// <returns>是否发送成功</returns>
        public static bool SendToClient<NetMsg>(NetworkConnectionToClient conn, NetMsg msg, int channelId = Channels.Reliable)
            where NetMsg : struct, NetworkMessage
        {
            if (!NetworkServer.active)
            {
                return false;
            }

            if (conn == null)
                return false;

            conn.Send(msg, channelId);

            return true;
        }

        public static bool SendToServerOrBroadCast<NetMsg, NetMsg2>(NetMsg STC_Msg, NetMsg2 CTS_Msg,int channelId = Channels.Reliable)
            where NetMsg: struct, NetworkMessage
            where NetMsg2: struct, NetworkMessage
        {
            if (IsHost || IsServer)
            {
                return Broadcast(STC_Msg, channelId);
            }
            else
            {
                return SendToServer(CTS_Msg, channelId);
            }
        }
    }
}