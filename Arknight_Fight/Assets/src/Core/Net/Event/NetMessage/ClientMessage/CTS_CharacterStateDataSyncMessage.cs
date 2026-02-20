using Mirror;
using UnityEngine;

namespace Core.Net.Event.NetEvent.ClientMessage
{
    public struct CTS_CharacterPositionSyncMessage : NetworkMessage
    {
        public Vector3 position;
    }
    
}