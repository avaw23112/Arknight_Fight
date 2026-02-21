using Core.Entity.State;
using Mirror;
using UnityEngine;

namespace Core.Net.Event.NetEvent.ClientMessage
{
    public struct CTS_CharacterPositionSyncMessage : NetworkMessage
    {
        public Vector3 position;
    }

    public struct CTS_CharacterViewStateSyncMessage : NetworkMessage
    {
        public ViewState viewState;
    }
}