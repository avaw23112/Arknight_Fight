using Core.Entity.State;
using UnityEngine;

namespace Core.Net.Event.LocalEvent.Server
{
    public struct LocalSRC_CharacterPositionSyncMessage
    {
        public NetworkIdentifyToken identity;
        public Vector3 position;
    }

    public struct LocalSRC_ViewStateSyncMessage
    {
        public NetworkIdentifyToken identity;
        public ViewState viewState;
    }

}
