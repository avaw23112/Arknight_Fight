using Core.Core.Collector;

namespace Core.Net.Room
{
    public class JoinRoomOptions
    {
        public string Address { get; set; } = "localhost";
        public ushort Port { get; set; } = 7777;
        public string Nickname { get; set; } = string.Empty;
        public CharacterToken Character { get; set; }
        public int Capacity { get; set; } = 0; // 可选，服务器端为准
    }
}
