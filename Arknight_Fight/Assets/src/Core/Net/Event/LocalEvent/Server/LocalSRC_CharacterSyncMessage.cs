
using UnityEngine;

namespace Core.Net.Event.LocalEvent.Server
{
    public struct LocalSRC_CharacterPositionSyncMessage
    {
        public NetworkIdentifyToken identity;
        public Vector3 position;
    }

}