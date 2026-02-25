using Core.Core.Collector;
using Core.Core.Collector;
using Core.Net.NetEventBus;

namespace Core.Net.Room
{
    /// <summary>
    /// 玩家级别的消息白名单封装，避免 UI 直接操作 NET_EVENTBUS。
    /// </summary>
    public class PlayerCommChannel
    {
        public void SendChat(string text)
        {
            NET_EVENTBUS.SendToServer(new CTS_RoomChat { text = text });
        }

        public void SendReady(bool ready)
        {
            NET_EVENTBUS.SendToServer(new CTS_RoomReadyState { ready = ready });
        }

        public void ChangeCharacter(CharacterToken character)
        {
            NET_EVENTBUS.SendToServer(new CTS_RoomChangeCharacter { character = character });
        }

        internal void RequestSync(string roomId)
        {
            NET_EVENTBUS.SendToServer(new CTS_RoomRequestSync { roomId = roomId });
        }
    }
}
