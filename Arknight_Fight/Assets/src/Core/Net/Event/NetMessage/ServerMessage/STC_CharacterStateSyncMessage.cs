using Mirror;
using UnityEngine;

namespace Core.Net.NetEvent.ServerMessage
{
    public struct STC_CharacterPositionSyncMessage : NetworkMessage
    {
        public NetworkIdentifyToken Identity;
        public Vector3 Position;
    }
    
    public struct STC_CharacterQuaternionSyncMessage : NetworkMessage
    {
        public NetworkIdentifyToken Identity;
        public Quaternion Rotation;
    }
}