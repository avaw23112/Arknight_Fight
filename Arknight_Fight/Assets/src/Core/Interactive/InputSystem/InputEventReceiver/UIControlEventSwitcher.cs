using Core.InputSystem.UIControlEvent;
using Events;
using LayerBase.DI;
using UnityEngine;

namespace Core.InputSystem.InputEventSwitcher
{
    public class UIControlEventSwitcher
    {
        UIInputSystem uiInputSystem;
         IService layerContainer;
 
        public UIControlEventSwitcher(UIInputSystem UIInputSystem,IService layerContainer)
        {
            this.uiInputSystem = UIInputSystem;
            this.layerContainer = layerContainer;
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
            layerContainer.Drop(new LocalUINavigateEvent
            {
                NavigateVector = NavigateVector,
                NavigateAmount = NavigateAmount
            });
            //HU_EVENTBUS.Publish(new LocalUINavigateEvent
            //{
            //    NavigateVector = NavigateVector,
            //    NavigateAmount = NavigateAmount
            //});
        }

        public void OnSubmit()
        {
            layerContainer.Drop(new LocalUISubmitEvent());
            //HU_EVENTBUS.Publish(new LocalUISubmitEvent());
        }

        public void OnSubmitLong()
        {
            layerContainer.Drop(new LocalUILongSubmitEvent());
            //HU_EVENTBUS.Publish(new LocalUILongSubmitEvent());
        }

        public void OnCancel()
        {
            layerContainer.Drop(new LocalUICancelEvent());
            //HU_EVENTBUS.Publish(new LocalUICancelEvent());
        }

        public void OnCancelLong()
        {
            layerContainer.Drop(new LocalUILongCancelEvent());
            //HU_EVENTBUS.Publish(new LocalUILongCancelEvent());
        }

        public void OnClick()
        {
            layerContainer.Drop(new LocalUIClickEvent());
            //HU_EVENTBUS.Publish(new LocalUIClickEvent());
        }

        public void OnClickLong()
        {
            layerContainer.Drop(new LocalUILongClickEvent());
            //HU_EVENTBUS.Publish(new LocalUILongClickEvent());
        }

        public void OnRightClick()
        {
            layerContainer.Drop(new LocalUIRightClickEvent());
            //HU_EVENTBUS.Publish(new LocalUIRightClickEvent());
        }

        public void OnRightClickLong()
        {
            layerContainer.Drop(new LocalUILongRightClickEvent());
            //HU_EVENTBUS.Publish(new LocalUILongRightClickEvent());
        }

        public void OnMiddleClick()
        {
            layerContainer.Drop(new LocalUIMiddleClickEvent());
            //HU_EVENTBUS.Publish(new LocalUIMiddleClickEvent());
        }

        public void OnMiddleClickLong()
        {
            layerContainer.Drop(new LocalUILongMiddleClickEvent());
            //HU_EVENTBUS.Publish(new LocalUILongMiddleClickEvent());
        }

        public void OnPoint(Vector2 Position)
        {
            layerContainer.Drop(new LocalUIPointEvent
            {
                Position = Position
            });
            //HU_EVENTBUS.Publish(new LocalUIPointEvent
            //{
            //    Position = Position
            //});
        }

        public void OnScroll(Vector2 ScrollDelta)
        {
            layerContainer.Drop(new LocalUIScrollEvent
                {
                    ScrollDelta = ScrollDelta
                }
            );
            //HU_EVENTBUS.Publish(new LocalUIScrollEvent
            //{
            //    ScrollDelta = ScrollDelta
            //});
        }

        public void OnTrackedDevicePosition(Vector3 Position)
        {
            layerContainer.Drop(new LocalUITrackedDevicePositionEvent
            {
                Position = Position
            });
            //HU_EVENTBUS.Publish(new LocalUITrackedDevicePositionEvent
            //{
            //    Position = Position
            //});
        }

        public void OnTrackedDeviceOrientation(Quaternion Orientation)
        {
            layerContainer.Drop(new LocalUITrackedDeviceOrientationEvent
            {
                Orientation = Orientation
            });
            //HU_EVENTBUS.Publish(new LocalUITrackedDeviceOrientationEvent
            //{
            //    Orientation = Orientation
            //});
        }

        
    }
}
