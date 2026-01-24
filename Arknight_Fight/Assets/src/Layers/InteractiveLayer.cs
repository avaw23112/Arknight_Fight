using Core.InputSystem;
using LayerBase.Layers;

namespace Layers
{
    public class InteractiveLayer : Layer
    {
        InputLayer inputLayer;
        
        
        
        public override void Update()
        {
            inputLayer.Update();
        }
    }
}