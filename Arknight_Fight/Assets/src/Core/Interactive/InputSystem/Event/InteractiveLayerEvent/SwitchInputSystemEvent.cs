namespace Core.InputSystem.Event.InteractLayerEvent
{
    public enum InputSystemType
    {
        Player,
        UI
    }
    public struct SwitchInputSystemEvent
    {
        public InputSystemType inputSystemType;
    }
}