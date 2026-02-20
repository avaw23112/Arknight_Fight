namespace Core.InputSystem.Event.InteractLayerEvent
{
    public enum InputSystemType
    {
        Player,
        UI
    }
    public struct LocalCommend_SwitchInputSystemEvent
    {
        public InputSystemType inputSystemType;
    }
}