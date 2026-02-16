using Core.Core.Manager;
using Core.Core.Scene;
using Core.Core.Sound;
using Core.Graph.Animation;
using Core.Interactive.UI;
using Core.Net;
using Core.Net.Room;

namespace Tools
{
    public static class Manager
    {
        public static UIManager UI { get; set; }
        public static SceneManager Scene { get; set; }
        public static CharacterManager Character { get; set; }
        public static NetworkConnectionManager Network { get; set; }
        public static RoomManager Room { get; set; }
        public static AnimationRuntimeManager Animation { get; set; }
        public static SoundManager Sound { get; set; }
    }
}