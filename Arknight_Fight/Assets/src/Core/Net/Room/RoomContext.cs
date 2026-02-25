using System.Collections.Generic;
using Core.Net;

namespace Core.Net.Room
{
    public enum RoomState
    {
        Idle,
        Joining,
        Joined,
        Leaving
    }
    
    public class RoomContext
    {
        public string RoomId { get; set; } = string.Empty;
        public bool IsHost { get; set; }
        public int Capacity { get; set; } = 0;
        public RoomState State { get; set; } = RoomState.Idle;

        private readonly Dictionary<NetworkIdentifyToken, Player> m_members = new Dictionary<NetworkIdentifyToken, Player>();

        public IReadOnlyCollection<Player> Members => m_members.Values;

        public void Clear()
        {
            m_members.Clear();
            RoomId = string.Empty;
            IsHost = false;
            Capacity = 0;
            State = RoomState.Idle;
        }

        public bool TryGetPlayer(NetworkIdentifyToken id, out Player player)
        {
            return m_members.TryGetValue(id, out player);
        }

        public bool AddOrUpdate(Player player)
        {
            if (!player.Id.IsValid)
            {
                return false;
            }
            m_members[player.Id] = player;
            return true;
        }

        public bool Remove(NetworkIdentifyToken id)
        {
            return m_members.Remove(id);
        }
    }
}
