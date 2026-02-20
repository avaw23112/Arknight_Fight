using LayerBase.LayerHub;
using Layers;

namespace Tools
{
    public static class Layer
    {
        public static LayerBase.Layers.Layer CoreLayer
        {
            get => LayerHub.ResolveInstance<CoreLayer>();
        }
        
        public static LayerBase.Layers.Layer GraphLayer
        {
            get => LayerHub.ResolveInstance<GraphLayer>();
        }
        
        public static LayerBase.Layers.Layer InteractiveLayer
        {
            get => LayerHub.ResolveInstance<InteractiveLayer>();
        }
        
        public static LayerBase.Layers.Layer NetLayer
        {
            get => LayerHub.ResolveInstance<NetLayer>();
        }
    }
}