using Core.Net.NetEvent.NetEvent;

namespace Tools.WorldState
{
    public interface IWorldState<StateSyncEvent> where StateSyncEvent : struct
    {
        public void ExportState(ref StateSyncEvent stateSyncEvent);

        public void ImportState(in StateSyncEvent stateSyncEvent);
    }
}