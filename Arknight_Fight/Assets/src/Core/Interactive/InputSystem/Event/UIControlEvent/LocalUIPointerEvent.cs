using UnityEngine;

namespace Core.InputSystem.UIControlEvent
{
    public struct LocalUIPointEvent
    {
        public Vector2 Position;
    }

    public struct LocalUIScrollEvent
    {
        public Vector2 ScrollDelta;
    }

    public struct LocalUITrackedDevicePositionEvent
    {
        public Vector3 Position;
    }

    public struct LocalUITrackedDeviceOrientationEvent
    {
        public Quaternion Orientation;
    }
}
