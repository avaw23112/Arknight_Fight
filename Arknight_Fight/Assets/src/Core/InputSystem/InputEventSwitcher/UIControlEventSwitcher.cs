using Core.InputSystem.UIControlEvent;
using Events;
using UnityEngine;

namespace Core.InputSystem.InputEventSwitcher
{
    public class UIControlEventSwitcher
    {
        UIInputSystem uiInputSystem;

        public UIControlEventSwitcher(UIInputSystem UIInputSystem)
        {
            uiInputSystem = UIInputSystem;
        }
        
        public void Update()
        {
            if (uiInputSystem.NavigateAmount > 0.1f)
            {
                OnNavigate(uiInputSystem.NavigateVector, uiInputSystem.NavigateAmount);
            }

            if (uiInputSystem.IsSubmitReleased)
            {
                if (uiInputSystem.IsSubmitLongPressed)
                {
                    OnSubmitLong();
                }
                else if (uiInputSystem.IsSubmitShortPressed)
                {
                    OnSubmit();
                }
            }

            if (uiInputSystem.IsCancelReleased)
            {
                if (uiInputSystem.IsCancelLongPressed)
                {
                    OnCancelLong();
                }
                else if (uiInputSystem.IsCancelShortPressed)
                {
                    OnCancel();
                }
            }

            if (uiInputSystem.IsClickReleased)
            {
                if (uiInputSystem.IsClickLongPressed)
                {
                    OnClickLong();
                }
                else if (uiInputSystem.IsClickShortPressed)
                {
                    OnClick();
                }
            }

            if (uiInputSystem.IsRightClickReleased)
            {
                if (uiInputSystem.IsRightClickLongPressed)
                {
                    OnRightClickLong();
                }
                else if (uiInputSystem.IsRightClickShortPressed)
                {
                    OnRightClick();
                }
            }

            if (uiInputSystem.IsMiddleClickReleased)
            {
                if (uiInputSystem.IsMiddleClickLongPressed)
                {
                    OnMiddleClickLong();
                }
                else if (uiInputSystem.IsMiddleClickShortPressed)
                {
                    OnMiddleClick();
                }
            }

            if (uiInputSystem.PointPosition.sqrMagnitude > 0.1f)
            {
                OnPoint(uiInputSystem.PointPosition);
            }

            if (uiInputSystem.ScrollDelta.sqrMagnitude > 0.01f)
            {
                OnScroll(uiInputSystem.ScrollDelta);
            }

            if (uiInputSystem.TrackedDevicePosition != Vector3.zero)
            {
                OnTrackedDevicePosition(uiInputSystem.TrackedDevicePosition);
            }

            if (uiInputSystem.TrackedDeviceOrientation != Quaternion.identity)
            {
                OnTrackedDeviceOrientation(uiInputSystem.TrackedDeviceOrientation);
            }

            uiInputSystem.Reset();
        }

        public void OnNavigate(Vector2 NavigateVector, float NavigateAmount)
        {
            HU_EVENTBUS.Publish(new LocalUINavigateEvent
            {
                NavigateVector = NavigateVector,
                NavigateAmount = NavigateAmount
            });
        }

        public void OnSubmit()
        {
            HU_EVENTBUS.Publish(new LocalUISubmitEvent());
        }

        public void OnSubmitLong()
        {
            HU_EVENTBUS.Publish(new LocalUILongSubmitEvent());
        }

        public void OnCancel()
        {
            HU_EVENTBUS.Publish(new LocalUICancelEvent());
        }

        public void OnCancelLong()
        {
            HU_EVENTBUS.Publish(new LocalUILongCancelEvent());
        }

        public void OnClick()
        {
            HU_EVENTBUS.Publish(new LocalUIClickEvent());
        }

        public void OnClickLong()
        {
            HU_EVENTBUS.Publish(new LocalUILongClickEvent());
        }

        public void OnRightClick()
        {
            HU_EVENTBUS.Publish(new LocalUIRightClickEvent());
        }

        public void OnRightClickLong()
        {
            HU_EVENTBUS.Publish(new LocalUILongRightClickEvent());
        }

        public void OnMiddleClick()
        {
            HU_EVENTBUS.Publish(new LocalUIMiddleClickEvent());
        }

        public void OnMiddleClickLong()
        {
            HU_EVENTBUS.Publish(new LocalUILongMiddleClickEvent());
        }

        public void OnPoint(Vector2 Position)
        {
            HU_EVENTBUS.Publish(new LocalUIPointEvent
            {
                Position = Position
            });
        }

        public void OnScroll(Vector2 ScrollDelta)
        {
            HU_EVENTBUS.Publish(new LocalUIScrollEvent
            {
                ScrollDelta = ScrollDelta
            });
        }

        public void OnTrackedDevicePosition(Vector3 Position)
        {
            HU_EVENTBUS.Publish(new LocalUITrackedDevicePositionEvent
            {
                Position = Position
            });
        }

        public void OnTrackedDeviceOrientation(Quaternion Orientation)
        {
            HU_EVENTBUS.Publish(new LocalUITrackedDeviceOrientationEvent
            {
                Orientation = Orientation
            });
        }
    }
}
