using System;
using System.Collections.Generic;

namespace Core.Interactive.UI
{
    public struct ViewDescriptor
    {
        public Type ViewType;
        public string AddressKey;
        public UILayer DefaultLayer;
        public bool CloseOthersOnOpen;
        public bool UsePoolByDefault;
    }

    /// <summary>
    /// 保存 ViewType 到资源键与默认配置的映射。
    /// </summary>
    public class UIViewRegistry
    {
        private static readonly List<ViewDescriptor> Pending = new List<ViewDescriptor>();

        private readonly Dictionary<Type, ViewDescriptor> descriptors = new Dictionary<Type, ViewDescriptor>();

        public UIViewRegistry()
        {
            ApplyPending();
        }

        public static void CacheAttributeDescriptor(ViewDescriptor descriptor)
        {
            lock (Pending)
            {
                Pending.Add(descriptor);
            }
        }

        public void ApplyPending()
        {
            lock (Pending)
            {
                foreach (var descriptor in Pending)
                {
                    Register(descriptor);
                }

                Pending.Clear();
            }
        }

        public void Register(ViewDescriptor descriptor)
        {
            descriptors[descriptor.ViewType] = descriptor;
        }

        public bool TryGetDescriptor<TView>(out ViewDescriptor descriptor)
        {
            return TryGetDescriptor(typeof(TView), out descriptor);
        }

        public bool TryGetDescriptor(Type viewType, out ViewDescriptor descriptor)
        {
            return descriptors.TryGetValue(viewType, out descriptor);
        }
    }
}
