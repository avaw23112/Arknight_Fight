using UnityEngine;

namespace Core.Net.NetEvent.ClientEvent
{
    public struct LocalCRS_CharacterQuaternionSyncMessage
    {
        public NetworkIdentifyToken identifyToken;
        public  Quaternion quaternion;
    }
    
    public struct LocalCRS_CharacterPositionSyncMessage
    {
        public NetworkIdentifyToken identifyToken;
        public Vector3 position;
    }
}