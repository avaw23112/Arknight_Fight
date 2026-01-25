using System;
using Core.InputSystem.InputEventSwitcher;
using LayerBase.DI;
using LayerBase.DI.Options;
using LayerBase.Layers;
using Layers;

namespace Core.InputSystem
{
    internal class InputLayer :IDisposable,IUpdate
    {
        PlayerController playerController;
        PlayerInputSystem playerInputSystem;
        UIInputSystem uiInputSystem;
        
        CharacterControlEventSwitcher characterControlEventSwitcher;
        UIControlEventSwitcher uiControlEventSwitcher;
        bool isUIInput;
        
        public InputLayer()
        {
            playerController = new PlayerController();
            playerInputSystem = new PlayerInputSystem(playerController);
            uiInputSystem = new UIInputSystem(playerController);
            characterControlEventSwitcher = new CharacterControlEventSwitcher(playerInputSystem);
            uiControlEventSwitcher = new UIControlEventSwitcher(uiInputSystem);
        }
        public void Dispose()
        {
            playerInputSystem.Dispose();
            uiInputSystem.Dispose();
        }
        public void SwitchToUI()
        {
            isUIInput = true;
            uiInputSystem.Enable();
            playerInputSystem.Dispose();
        }
        public void SwitchToPlayer()
        {
            isUIInput = false;
            playerInputSystem.Enable();
            uiInputSystem.Dispose();
        }
        
        /// <summary>
        /// 根据输入系统中的状态值，决定发送的事件
        /// </summary>
        public void Update()
        {
            if (isUIInput)
            {
                uiControlEventSwitcher.Update();
            }
            else
            {
                characterControlEventSwitcher.Update();
            }
        }

    
    }
}
