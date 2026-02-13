using System;
using Arch.Tools;
using Attributes;

namespace Core.Interactive.UI
{
    /// <summary>
    /// 标记一个 MonoBehaviour 为可注册的 UI View。
    /// </summary>
    [AttributeUsage(AttributeTargets.Class)]
    public class UIViewAttribute : BaseAttribute
    {
        public string AddressKey { get; }
        public UILayer DefaultLayer { get; }
        public bool CloseOthersOnOpen { get; }
        public bool UsePoolByDefault { get; }

        public UIViewAttribute(string addressKey, UILayer defaultLayer = UILayer.Default, bool closeOthersOnOpen = false, bool usePoolByDefault = true)
        {
            AddressKey = addressKey;
            DefaultLayer = defaultLayer;
            CloseOthersOnOpen = closeOthersOnOpen;
            UsePoolByDefault = usePoolByDefault;
        }
    }

    /// <summary>
    /// AttributeSystem 负责把标记的 View 注册到运行时注册表。
    /// </summary>
    public class UIViewAttributeSystem : AttributeSystem<UIViewAttribute>
    {
        public override void Process(UIViewAttribute attribute, Type directType)
        {
            if (directType.IsAbstract)
            {
                ArchLog.LogError($"{directType} 不能是抽象类");
                return;
            }

            if (!typeof(UIViewBase).IsAssignableFrom(directType))
            {
                ArchLog.LogError($"{directType} 必须继承 UIViewBase 才能被注册为 UI 视图");
                return;
            }

            UIViewRegistry.CacheAttributeDescriptor(new ViewDescriptor
            {
                ViewType = directType,
                AddressKey = attribute.AddressKey,
                DefaultLayer = attribute.DefaultLayer,
                CloseOthersOnOpen = attribute.CloseOthersOnOpen,
                UsePoolByDefault = attribute.UsePoolByDefault
            });

            ArchLog.LogInfo($"注册 UI 视图 {directType.Name} -> {attribute.AddressKey}({attribute.DefaultLayer})");
        }
    }
}
