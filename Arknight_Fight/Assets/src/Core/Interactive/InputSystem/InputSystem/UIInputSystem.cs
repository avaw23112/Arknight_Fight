using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Core.InputSystem
{
    public class UIInputSystem : PlayerController.IUIActions, IDisposable
    {
        PlayerController playerController;
        
        public float HoldThreshold = 0.35f;

        Vector2 navigateVector;
        float navigateAmount;
        Vector2 pointPosition;
        Vector2 scrollDelta;
        Vector3 trackedDevicePosition;
        Quaternion trackedDeviceOrientation;

        bool submitPressed;
        bool cancelPressed;
        bool clickPressed;
        bool rightClickPressed;
        bool middleClickPressed;

        bool submitReleased;
        bool cancelReleased;
        bool clickReleased;
        bool rightClickReleased;
        bool middleClickReleased;

        bool submitShortPressed;
        bool submitLongPressed;
        bool cancelShortPressed;
        bool cancelLongPressed;
        bool clickShortPressed;
        bool clickLongPressed;
        bool rightClickShortPressed;
        bool rightClickLongPressed;
        bool middleClickShortPressed;
        bool middleClickLongPressed;

        float submitPressedTime = -1f;
        float cancelPressedTime = -1f;
        float clickPressedTime = -1f;
        float rightClickPressedTime = -1f;
        float middleClickPressedTime = -1f;

        public UIInputSystem(PlayerController PlayerController)
        {
            playerController = PlayerController;
            playerController.UI.SetCallbacks(this);
        }

        public void Enable()
        {
            playerController.UI.Enable();
        }
        public void Dispose()
        {
            playerController.UI.Disable();
        }

        public Vector2 NavigateVector => navigateVector;
        public float NavigateAmount => navigateAmount;
        public Vector2 PointPosition => pointPosition;
        public Vector2 ScrollDelta => scrollDelta;
        public Vector3 TrackedDevicePosition => trackedDevicePosition;
        public Quaternion TrackedDeviceOrientation => trackedDeviceOrientation;

        public bool IsSubmitPressed => submitPressed;
        public bool IsCancelPressed => cancelPressed;
        public bool IsClickPressed => clickPressed;
        public bool IsRightClickPressed => rightClickPressed;
        public bool IsMiddleClickPressed => middleClickPressed;

        public bool IsSubmitReleased => submitReleased;
        public bool IsCancelReleased => cancelReleased;
        public bool IsClickReleased => clickReleased;
        public bool IsRightClickReleased => rightClickReleased;
        public bool IsMiddleClickReleased => middleClickReleased;

        public bool IsSubmitShortPressed => submitShortPressed;
        public bool IsSubmitLongPressed => submitLongPressed;
        public bool IsCancelShortPressed => cancelShortPressed;
        public bool IsCancelLongPressed => cancelLongPressed;
        public bool IsClickShortPressed => clickShortPressed;
        public bool IsClickLongPressed => clickLongPressed;
        public bool IsRightClickShortPressed => rightClickShortPressed;
        public bool IsRightClickLongPressed => rightClickLongPressed;
        public bool IsMiddleClickShortPressed => middleClickShortPressed;
        public bool IsMiddleClickLongPressed => middleClickLongPressed;

        public void Reset()
        {
            navigateVector = Vector2.zero;
            navigateAmount = 0f;
            pointPosition = Vector2.zero;
            scrollDelta = Vector2.zero;
            trackedDevicePosition = Vector3.zero;
            trackedDeviceOrientation = Quaternion.identity;

            submitPressed = false;
            cancelPressed = false;
            clickPressed = false;
            rightClickPressed = false;
            middleClickPressed = false;

            submitReleased = false;
            cancelReleased = false;
            clickReleased = false;
            rightClickReleased = false;
            middleClickReleased = false;

            submitShortPressed = false;
            submitLongPressed = false;
            cancelShortPressed = false;
            cancelLongPressed = false;
            clickShortPressed = false;
            clickLongPressed = false;
            rightClickShortPressed = false;
            rightClickLongPressed = false;
            middleClickShortPressed = false;
            middleClickLongPressed = false;
        }

        public void OnNavigate(InputAction.CallbackContext context)
        {
            if (context.canceled)
            {
                navigateVector = Vector2.zero;
                navigateAmount = 0f;
                return;
            }

            var value = context.ReadValue<Vector2>();
            navigateVector = value;
            navigateAmount = Mathf.Clamp01(value.magnitude);
        }

        public void OnSubmit(InputAction.CallbackContext context)
        {
            HandlePress(context, ref submitPressed, ref submitShortPressed, ref submitLongPressed, ref submitReleased, ref submitPressedTime);
        }

        public void OnCancel(InputAction.CallbackContext context)
        {
            HandlePress(context, ref cancelPressed, ref cancelShortPressed, ref cancelLongPressed, ref cancelReleased, ref cancelPressedTime);
        }

        public void OnPoint(InputAction.CallbackContext context)
        {
            pointPosition = context.canceled ? Vector2.zero : context.ReadValue<Vector2>();
        }

        public void OnClick(InputAction.CallbackContext context)
        {
            HandlePress(context, ref clickPressed, ref clickShortPressed, ref clickLongPressed, ref clickReleased, ref clickPressedTime);
        }

        public void OnRightClick(InputAction.CallbackContext context)
        {
            HandlePress(context, ref rightClickPressed, ref rightClickShortPressed, ref rightClickLongPressed, ref rightClickReleased, ref rightClickPressedTime);
        }

        public void OnMiddleClick(InputAction.CallbackContext context)
        {
            HandlePress(context, ref middleClickPressed, ref middleClickShortPressed, ref middleClickLongPressed, ref middleClickReleased, ref middleClickPressedTime);
        }

        public void OnScrollWheel(InputAction.CallbackContext context)
        {
            scrollDelta = context.canceled ? Vector2.zero : context.ReadValue<Vector2>();
        }

        public void OnTrackedDevicePosition(InputAction.CallbackContext context)
        {
            trackedDevicePosition = context.canceled ? Vector3.zero : context.ReadValue<Vector3>();
        }

        public void OnTrackedDeviceOrientation(InputAction.CallbackContext context)
        {
            trackedDeviceOrientation = context.canceled ? Quaternion.identity : context.ReadValue<Quaternion>();
        }

        void HandlePress(InputAction.CallbackContext context,
                         ref bool isPressed,
                         ref bool shortPressed,
                         ref bool longPressed,
                         ref bool released,
                         ref float pressedTime)
        {
            isPressed = true;
            if (context.started)
            {
                pressedTime = Time.time;
                released = false;
                return;
            }

            if (context.canceled)
            {
                released = true;
                float duration = pressedTime < 0f ? 0f : Time.time - pressedTime;
                if (duration < HoldThreshold)
                {
                    shortPressed = true;
                }
                else
                {
                    longPressed = true;
                }
                pressedTime = -1f;
            }
        }
    }
}
