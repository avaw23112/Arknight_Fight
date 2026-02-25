using Core.Core.Collector;
using Core.Net;
using Mirror;

namespace Core.Net.Room
{
    // 房间层协议（轻量，白名单内）。
    public struct CTS_RoomRequestSync : NetworkMessage
    {
        public string roomId;
    }

    public struct STC_RoomSync : NetworkMessage
    {
        public string roomId;
        public RoomMemberDto[] members;
        public bool isHost;
        public int capacity;
    }

    public struct CTS_RoomJoin : NetworkMessage
    {
        public string roomId;
        public string nickname;
        public CharacterToken character;
    }

    public struct STC_RoomMemberJoined : NetworkMessage
    {
        public RoomMemberDto member;
    }

    public struct CTS_RoomLeave : NetworkMessage
    {
        public string reason;
    }

    public struct STC_RoomMemberLeft : NetworkMessage
    {
        public NetworkIdentifyToken id;
        public string reason;
    }

    public struct CTS_RoomChangeCharacter : NetworkMessage
    {
        public CharacterToken character;
    }

    public struct STC_RoomCharacterChanged : NetworkMessage
    {
        public NetworkIdentifyToken id;
        public CharacterToken character;
    }

    public struct CTS_RoomReadyState : NetworkMessage
    {
        public bool ready;
    }

    public struct STC_RoomReadyStateChanged : NetworkMessage
    {
        public NetworkIdentifyToken id;
        public bool ready;
    }

    public struct CTS_RoomChat : NetworkMessage
    {
        public string text;
    }

    public struct STC_RoomChat : NetworkMessage
    {
        public NetworkIdentifyToken from;
        public string text;
    }

    public struct RoomMemberDto
    {
        public NetworkIdentifyToken id;
        public string nickname;
        public CharacterToken character;
        public bool ready;
    }
}
