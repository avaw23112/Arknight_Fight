using System;
using Arch.Tools;
using Core.InputSystem.Event.Commend;
using Core.InputSystem.Event.InteractLayerEvent;
using Core.InputSystem.InputEventSwitcher;
using Events;
using LayerBase.Core.Event;
using LayerBase.DI;
using LayerBase.DI.Options;
using LayerBase.Layers;
using Layers;

namespace Core.InputSystem
{
    [OwnerLayer(typeof(InteractiveLayer))]
    internal class InputService :IDisposable,IUpdate,IService
    {
        //OS层的硬件输入驱动
        PlayerController playerController;
        
        //输入事件转化为输入状态
        PlayerInputSystem playerInputSystem;
        UIInputSystem uiInputSystem;
        
        //输入状态转化为角色事件
        CharacterControlEventSwitcher characterControlEventSwitcher;
        UIControlEventSwitcher uiControlEventSwitcher;
        
        //当前输入系统
        bool isUIInput;
        
        public void ConfigureServices(IServiceCollection services)
        {
            //功能初始化
            playerController = new PlayerController();
            playerInputSystem = new PlayerInputSystem(playerController);
            uiInputSystem = new UIInputSystem(playerController);
            characterControlEventSwitcher = new CharacterControlEventSwitcher(playerInputSystem,this);
            uiControlEventSwitcher = new UIControlEventSwitcher(uiInputSystem,this);
            
            //将两种输入状态控制者标记为全局可用
            services.AddSingleton(playerInputSystem);
            services.AddSingleton(uiInputSystem);
            
            //注册切换输入系统的事件
            this.Subscribe<LocalCommend_SwitchInputSystemEvent>(SwitchInputSystem);
            this.Subscribe<LocalCommend_SetPlayerInputConfig>(OnSetPlayerInputConfig);
        }

        private EventHandledState OnSetPlayerInputConfig(in LocalCommend_SetPlayerInputConfig value)
        {
            //在这里可以动态设置输入系统的阈值
            
            
            return EventHandledState.Handled;
        }

        public EventHandledState SwitchInputSystem(in LocalCommend_SwitchInputSystemEvent localCommendSwitchInputSystemEvent)
        {
            ArchLog.LogDebug($"Switch input system type to {localCommendSwitchInputSystemEvent.inputSystemType.ToString()}");
            if (localCommendSwitchInputSystemEvent.inputSystemType == InputSystemType.Player)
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
            return EventHandledState.Handled;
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
        }
    }
}
