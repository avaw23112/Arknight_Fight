using Core.InputSystem;
using Core.InputSystem.Event.InteractLayerEvent;
using Events;
using LayerBase.Layers;

namespace Layers
{
    public partial class InteractiveLayer : Layer
    {
        InputLayer inputLayer;

        public InteractiveLayer()
        {
            inputLayer = new InputLayer();
            
            HU_EVENTBUS.Subscribe<SwitchInputSystemEvent>(SwitchInputSystem);
            HU_EVENTBUS.Publish(new SwitchInputSystemEvent(){inputSystemType = InputSystemType.Player});
        }
        
        public override void Update()
        {
            inputLayer.Update();
        }

        public void SwitchInputSystem(SwitchInputSystemEvent switchInputSystemEvent)
        {
            if (switchInputSystemEvent.inputSystemType == InputSystemType.Player)
            {
                inputLayer.SwitchToPlayer();
            }
            else
            {
                inputLayer.SwitchToUI();
            }
        }
    }
}