using System;
using UnityEngine.InputSystem;

namespace Core.InputSystem
{
    public class UIInputSystem:PlayerController.IUIActions,IDisposable
    {
        PlayerController playerController;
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

        public void OnNavigate(InputAction.CallbackContext context)
        {
        }

        public void OnSubmit(InputAction.CallbackContext context)
        {
        }

        public void OnCancel(InputAction.CallbackContext context)
        {
        }

        public void OnPoint(InputAction.CallbackContext context)
        {
        }

        public void OnClick(InputAction.CallbackContext context)
        {
        }

        public void OnRightClick(InputAction.CallbackContext context)
        {
        }

        public void OnMiddleClick(InputAction.CallbackContext context)
        {
        }

        public void OnScrollWheel(InputAction.CallbackContext context)
        {
        }

        public void OnTrackedDevicePosition(InputAction.CallbackContext context)
        {
        }

        public void OnTrackedDeviceOrientation(InputAction.CallbackContext context)
        {
        }
    }
}