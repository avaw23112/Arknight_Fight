using System;
using System.Collections.Generic;
using Core.Core.Manager;
using Core.Net;
using Core.Net.NetEvent;
using LayerBase.Async;
using LayerBase.DI;
using LayerBase.Layers;
using Layers;
using Mirror;
using Array = System.Array;

namespace Core.Net.Room
{
    /// <summary>
    /// 房间功能对外入口：注册到层，转调用 RoomManager。
    /// </summary>
    [OwnerLayer(typeof(NetLayer))]
    public class RoomService : IService
    {
        private RoomManager roomManager;

        public event Action<Player> OnMemberJoined;
        public event Action<Player> OnMemberLeft;
        public event Action<Player> OnMemberUpdated;
        public event Action<RoomContext> OnRoomStateChanged;

        public IReadOnlyCollection<Player> Members => roomManager?.Members ?? Array.Empty<Player>();

        public void ConfigureServices(IServiceCollection services)
        {
            // 延迟到容器构建后再解析依赖，避免在 ConfigureServices 阶段调用 GetService
            services.AddSingleton<RoomManager>(sp =>
            {
                var characterManager = sp.GetService(typeof(CharacterManager));

                IConnectionMetricsAdapter metricsAdapter = null;
                var kcp = NetworkManager.singleton ? NetworkManager.singleton.transport as kcp2k.KcpTransport : null;
                if (kcp != null)
                {
                    metricsAdapter = new Adapters.MetricsAdapter(kcp);
                }

                var manager = new RoomManager(this, characterManager as CharacterManager, metricsAdapter);

                manager.OnMemberJoined += p => OnMemberJoined?.Invoke(p);
                manager.OnMemberLeft += p => OnMemberLeft?.Invoke(p);
                manager.OnMemberUpdated += p => OnMemberUpdated?.Invoke(p);
                manager.OnRoomStateChanged += ctx => OnRoomStateChanged?.Invoke(ctx);

                roomManager = manager;
                return manager;
            });
        }

        public LBTask<JoinRoomResult> JoinRoom(string roomId, JoinRoomOptions opts) =>
            roomManager.JoinRoom(roomId, opts);

        public LBTask LeaveRoom(string reason = "/") =>
            roomManager.LeaveRoom(reason);

        public Player FindPlayer(NetworkIdentifyToken id) =>
            roomManager.FindPlayer(id);
    }
}
