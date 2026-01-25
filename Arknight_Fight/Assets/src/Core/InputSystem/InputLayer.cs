using System;
using Arch.Tools;
using Core.InputSystem.Event.InteractLayerEvent;
using Core.InputSystem.InputEventSwitcher;
using Events;
using LayerBase.DI;
using LayerBase.DI.Options;
using LayerBase.Layers;
using Layers;

namespace Core.InputSystem
{
    [OwnerLayer(typeof(InteractiveLayer))]
    internal class InputLayer :IDisposable,IUpdate,IService
    {
        PlayerController playerController;
        PlayerInputSystem playerInputSystem;
        UIInputSystem uiInputSystem;
        
        CharacterControlEventSwitcher characterControlEventSwitcher;
        UIControlEventSwitcher uiControlEventSwitcher;
        bool isUIInput;
        
        public void ConfigureServices(IServiceCollection services)
        {
            playerController = new PlayerController();
            playerInputSystem = new PlayerInputSystem(playerController);
            uiInputSystem = new UIInputSystem(playerController);
            characterControlEventSwitcher = new CharacterControlEventSwitcher(playerInputSystem,this);
            uiControlEventSwitcher = new UIControlEventSwitcher(uiInputSystem,this);
            
            HU_EVENTBUS.Subscribe<SwitchInputSystemEvent>(SwitchInputSystem);
            HU_EVENTBUS.Publish(new SwitchInputSystemEvent(){inputSystemType = InputSystemType.Player});
        }
        public void SwitchInputSystem(SwitchInputSystemEvent switchInputSystemEvent)
        {
            if (switchInputSystemEvent.inputSystemType == InputSystemType.Player)
            {
                isUIInput = false;
                playerInputSystem.Enable();
                uiInputSystem.Dispose();
            }
            else
            {
                isUIInput = true;
                uiInputSystem.Enable();
                playerInputSystem.Dispose();
            }
        }
        
        public void Dispose()
        {
            playerInputSystem.Dispose();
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
            ArchLog.LogDebug("InputLayer Update");
        }
    }
}
