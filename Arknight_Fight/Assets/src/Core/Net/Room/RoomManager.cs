using System;
using System.Collections.Generic;
using System.Linq;
using Arch.Tools;
using Core.Core.Collector;
using Core.Core.Manager;
using Core.Net;
using Core.Net.Event.LocalEvent.Server;
using Core.Net.NetEvent;
using Core.Net.NetEvent.ClientEvent;
using Core.Net.NetEvent.ServerEvent;
using Core.Net.NetEventBus;
using LayerBase.Async;
using LayerBase.Core.Event;
using LayerBase.DI;
using Mirror;

namespace Core.Net.Room
{
    /// <summary>
    /// 房间业务逻辑集中于此，由 RoomService 调用。
    /// </summary>
    public class RoomManager
    {
        private readonly RoomContext roomContext = new RoomContext();
        private readonly Dictionary<NetworkIdentifyToken, Player> playerCache = new Dictionary<NetworkIdentifyToken, Player>();
        private readonly IService service;
        private readonly CharacterManager characterManager;
        private readonly IConnectionMetricsAdapter metricsAdapter;

        public event Action<Player> OnMemberJoined;
        public event Action<Player> OnMemberLeft;
        public event Action<Player> OnMemberUpdated;
        public event Action<RoomContext> OnRoomStateChanged;

        public IReadOnlyCollection<Player> Members => roomContext.Members;

        public RoomManager(IService service, CharacterManager characterManager, IConnectionMetricsAdapter metricsAdapter)
        {
            this.service = service;
            this.characterManager = characterManager;
            this.metricsAdapter = metricsAdapter;

            // 客户端事件
            service.Subscribe<LocalCRS_ConnectedEvent>(OnClientConnected);
            service.Subscribe<LocalCRS_DisconnectedEvent>(OnClientDisconnected);
            service.Subscribe<LocalCRS_ErrorEvent>(OnClientError);

            // 服务器事件
            service.Subscribe<LocalSRC_AcceptConnectEvent>(OnServerAccept);
            service.Subscribe<LocalSRC_LoseConnectEvent>(OnServerLose);

            // 角色事件
            service.Subscribe<LocalCRS_CreateCharacterEvent>(OnServerCreateCharacter);
            service.Subscribe<LocalCRS_DestroyCharacterEvent>(OnServerDestroyCharacter);
            service.Subscribe<LocalSRC_CreateCharacterEvent>(OnClientCreateCharacter);
            service.Subscribe<LocalSRC_DestroyCharacterEvent>(OnClientDestroyCharacter);

            RegisterNetMessages();
        }

        private void RegisterNetMessages()
        {
            NET_EVENTBUS.SubscribeServer<CTS_RoomRequestSync>(HandleServerRequestSync);
            NET_EVENTBUS.SubscribeServer<CTS_RoomJoin>(HandleServerJoin);
            NET_EVENTBUS.SubscribeServer<CTS_RoomLeave>(HandleServerLeave);
            NET_EVENTBUS.SubscribeServer<CTS_RoomChangeCharacter>(HandleServerChangeCharacter);
            NET_EVENTBUS.SubscribeServer<CTS_RoomReadyState>(HandleServerReadyState);
            NET_EVENTBUS.SubscribeServer<CTS_RoomChat>(HandleServerChat);

            NET_EVENTBUS.SubscribeClient<STC_RoomSync>(HandleClientRoomSync);
            NET_EVENTBUS.SubscribeClient<STC_RoomMemberJoined>(HandleClientMemberJoined);
            NET_EVENTBUS.SubscribeClient<STC_RoomMemberLeft>(HandleClientMemberLeft);
            NET_EVENTBUS.SubscribeClient<STC_RoomCharacterChanged>(HandleClientCharacterChanged);
            NET_EVENTBUS.SubscribeClient<STC_RoomReadyStateChanged>(HandleClientReadyStateChanged);
            NET_EVENTBUS.SubscribeClient<STC_RoomChat>(HandleClientChat);
        }

        #region UI 调用

        public async LBTask<JoinRoomResult> JoinRoom(string roomId, JoinRoomOptions opts)
        {
            roomContext.State = RoomState.Joining;
            OnRoomStateChanged?.Invoke(roomContext);

            service.PostDrop(new NetworkCommendConfigEvent { port = opts.Port });
            service.PostDrop(new NetworkCommendClientRequireConnectEvent { address = opts.Address });

            var result = new JoinRoomResult();

            NET_EVENTBUS.SendToServer(new CTS_RoomJoin
            {
                roomId = roomId,
                nickname = opts.Nickname,
                character = opts.Character
            });

            return result;
        }

        public async LBTask LeaveRoom(string reason = "")
        {
            NET_EVENTBUS.SendToServer(new CTS_RoomLeave { reason = reason });
            CleanupRoom();
            service.PostDrop(new NetworkCommendStopEvent());
        }

        public Player FindPlayer(NetworkIdentifyToken id)
        {
            roomContext.TryGetPlayer(id, out var p);
            return p;
        }

        #endregion

        #region 客户端事件

        private EventHandledState OnClientConnected(in LocalCRS_ConnectedEvent _)
        {
            roomContext.State = RoomState.Joined;
            OnRoomStateChanged?.Invoke(roomContext);
            return EventHandledState.HandledAndContinue;
        }

        private EventHandledState OnClientDisconnected(in LocalCRS_DisconnectedEvent _)
        {
            CleanupRoom();
            return EventHandledState.HandledAndContinue;
        }

        private EventHandledState OnClientError(in LocalCRS_ErrorEvent evt)
        {
            ArchLog.LogError($"[Room] Network error: {evt.error} {evt.reason}");
            return EventHandledState.HandledAndContinue;
        }

        #endregion

        #region 服务器事件

        private EventHandledState OnServerAccept(in LocalSRC_AcceptConnectEvent evt)
        {
            UpdateStats(evt.conn);
            return EventHandledState.HandledAndContinue;
        }

        private EventHandledState OnServerLose(in LocalSRC_LoseConnectEvent evt)
        {
            if (evt.conn != null)
            {
                var id = new NetworkIdentifyToken(evt.conn);
                RemoveMember(id, "disconnect");
            }
            return EventHandledState.HandledAndContinue;
        }

        #endregion

        #region 角色事件

        private EventHandledState OnServerCreateCharacter(in LocalCRS_CreateCharacterEvent evt)
        {
            AttachCharacter(evt.identifyToken, evt.characterToken);
            return EventHandledState.HandledAndContinue;
        }

        private EventHandledState OnServerDestroyCharacter(in LocalCRS_DestroyCharacterEvent evt)
        {
            DetachCharacter(evt.identifyToken);
            return EventHandledState.HandledAndContinue;
        }

        private EventHandledState OnClientCreateCharacter(in LocalSRC_CreateCharacterEvent evt)
        {
            AttachCharacter(evt.identifyToken, evt.characterToken);
            return EventHandledState.HandledAndContinue;
        }

        private EventHandledState OnClientDestroyCharacter(in LocalSRC_DestroyCharacterEvent evt)
        {
            DetachCharacter(evt.identifyToken);
            return EventHandledState.HandledAndContinue;
        }

        #endregion

        #region 客户端消息

        private void HandleClientRoomSync(STC_RoomSync msg)
        {
            roomContext.Clear();
            roomContext.RoomId = msg.roomId;
            roomContext.IsHost = msg.isHost;
            roomContext.Capacity = msg.capacity;
            roomContext.State = RoomState.Joined;

            foreach (var dto in msg.members ?? Array.Empty<RoomMemberDto>())
            {
                UpsertMemberFromDto(dto);
            }

            OnRoomStateChanged?.Invoke(roomContext);
        }

        private void HandleClientMemberJoined(STC_RoomMemberJoined msg)
        {
            var player = UpsertMemberFromDto(msg.member);
            OnMemberJoined?.Invoke(player);
        }

        private void HandleClientMemberLeft(STC_RoomMemberLeft msg)
        {
            if (roomContext.Remove(msg.id))
            {
                if (playerCache.TryGetValue(msg.id, out var player))
                {
                    playerCache.Remove(msg.id);
                    OnMemberLeft?.Invoke(player);
                }
            }
        }

        private void HandleClientCharacterChanged(STC_RoomCharacterChanged msg)
        {
            if (roomContext.TryGetPlayer(msg.id, out var player))
            {
                player.CharacterToken = msg.character;
                OnMemberUpdated?.Invoke(player);
            }
        }

        private void HandleClientReadyStateChanged(STC_RoomReadyStateChanged msg)
        {
            if (roomContext.TryGetPlayer(msg.id, out var player))
            {
                player.Ready = msg.ready;
                OnMemberUpdated?.Invoke(player);
            }
        }

        private void HandleClientChat(STC_RoomChat msg)
        {
            // 留作 UI 挂载
        }

        #endregion

        #region 服务器消息

        private void HandleServerRequestSync(NetworkConnectionToClient conn, CTS_RoomRequestSync msg)
        {
            if (roomContext.State != RoomState.Joined) return;
            var payload = new STC_RoomSync
            {
                roomId = roomContext.RoomId,
                isHost = true,
                capacity = roomContext.Capacity,
                members = roomContext.Members.Select(ToDto).ToArray()
            };
            NET_EVENTBUS.SendToClient(conn, payload);
        }

        private void HandleServerJoin(NetworkConnectionToClient conn, CTS_RoomJoin msg)
        {
            var id = new NetworkIdentifyToken(conn);
            var player = GetOrCreatePlayer(id);
            player.Nickname = msg.nickname;
            player.CharacterToken = msg.character;
            player.ConnRef = conn;
            player.Comm = new PlayerCommChannel();
            roomContext.AddOrUpdate(player);

            NET_EVENTBUS.Broadcast(new STC_RoomMemberJoined { member = ToDto(player) });
            UpdateStats(conn);
        }

        private void HandleServerLeave(NetworkConnectionToClient conn, CTS_RoomLeave msg)
        {
            var id = new NetworkIdentifyToken(conn);
            RemoveMember(id, msg.reason);
        }

        private void HandleServerChangeCharacter(NetworkConnectionToClient conn, CTS_RoomChangeCharacter msg)
        {
            var id = new NetworkIdentifyToken(conn);
            if (roomContext.TryGetPlayer(id, out var player))
            {
                player.CharacterToken = msg.character;
                NET_EVENTBUS.Broadcast(new STC_RoomCharacterChanged { id = id, character = msg.character });
                OnMemberUpdated?.Invoke(player);
            }
        }

        private void HandleServerReadyState(NetworkConnectionToClient conn, CTS_RoomReadyState msg)
        {
            var id = new NetworkIdentifyToken(conn);
            if (roomContext.TryGetPlayer(id, out var player))
            {
                player.Ready = msg.ready;
                NET_EVENTBUS.Broadcast(new STC_RoomReadyStateChanged { id = id, ready = msg.ready });
                OnMemberUpdated?.Invoke(player);
            }
        }

        private void HandleServerChat(NetworkConnectionToClient conn, CTS_RoomChat msg)
        {
            var id = new NetworkIdentifyToken(conn);
            NET_EVENTBUS.Broadcast(new STC_RoomChat { from = id, text = msg.text });
        }

        #endregion

        #region 内部

        private void CleanupRoom()
        {
            roomContext.Clear();
            playerCache.Clear();
            OnRoomStateChanged?.Invoke(roomContext);
        }

        private Player GetOrCreatePlayer(NetworkIdentifyToken id)
        {
            if (playerCache.TryGetValue(id, out var player))
            {
                return player;
            }

            player = new Player
            {
                Id = id,
                Comm = new PlayerCommChannel()
            };

            playerCache[id] = player;
            return player;
        }

        private Player UpsertMemberFromDto(RoomMemberDto dto)
        {
            var player = GetOrCreatePlayer(dto.id);
            player.Nickname = dto.nickname;
            player.CharacterToken = dto.character;
            player.Ready = dto.ready;
            roomContext.AddOrUpdate(player);
            OnMemberUpdated?.Invoke(player);
            return player;
        }

        private RoomMemberDto ToDto(Player player)
        {
            return new RoomMemberDto
            {
                id = player.Id,
                nickname = player.Nickname,
                character = player.CharacterToken,
                ready = player.Ready
            };
        }

        private void AttachCharacter(NetworkIdentifyToken id, CharacterToken token)
        {
            if (!roomContext.TryGetPlayer(id, out var player)) return;
            player.CharacterToken = token;
            player.CharacterRef = characterManager.GetOtherCharacter(id);
            OnMemberUpdated?.Invoke(player);
        }

        private void DetachCharacter(NetworkIdentifyToken id)
        {
            if (!roomContext.TryGetPlayer(id, out var player)) return;
            player.CharacterRef = null;
            OnMemberUpdated?.Invoke(player);
        }

        private void RemoveMember(NetworkIdentifyToken id, string reason)
        {
            if (roomContext.Remove(id))
            {
                if (playerCache.TryGetValue(id, out var player))
                {
                    playerCache.Remove(id);
                    NET_EVENTBUS.Broadcast(new STC_RoomMemberLeft { id = id, reason = reason });
                    OnMemberLeft?.Invoke(player);
                }
            }
        }

        private void UpdateStats(NetworkConnectionToClient conn)
        {
            if (conn == null) return;
            var id = new NetworkIdentifyToken(conn);
            if (roomContext.TryGetPlayer(id, out var player) && metricsAdapter != null)
            {
                metricsAdapter.FillServerMetrics(conn, player.Stats);
                OnMemberUpdated?.Invoke(player);
            }
        }

        #endregion
    }
}
