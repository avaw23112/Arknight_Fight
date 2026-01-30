using Core.Net.NetEvent.NetEvent;

namespace Tools.WorldState
{
    public class WorldStateExporter
    {
        public static void Export<StateSyncEvent>(ref IWorldState<StateSyncEvent> worldState,ref NetWorldStateSyncEvent stateSyncEvent) 
            where StateSyncEvent : struct
        {
            
        }
    }
}