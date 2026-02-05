using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Core.Interactive.UI
{
    /// <summary>
    /// UI 视图基类，封装生命周期钩子。
    /// </summary>
    public abstract class UIViewBase : MonoBehaviour
    {
        private bool created;

        internal UIManager Owner { get; set; }
        internal UILayer Layer { get; set; }
        internal string AddressKey { get; set; }
        internal bool AllowPool { get; set; } = true;

        public bool IsVisible { get; private set; }

        protected RectTransform RectTransform => transform as RectTransform;

        internal void EnsureCreated()
        {
            if (created)
            {
                return;
            }

            created = true;
            OnCreate();
        }

        internal UniTask HandleShow(object arg)
        {
            EnsureCreated();
            IsVisible = true;
            gameObject.SetActive(true);
            OnShow(arg);
            return UniTask.CompletedTask;
        }

        internal UniTask HandleHide()
        {
            if (!created)
            {
                return UniTask.CompletedTask;
            }

            IsVisible = false;
            OnHide();
            gameObject.SetActive(false);
            return UniTask.CompletedTask;
        }
        
        internal void HandleRecycle()
        {
            OnRecycle();
        }

        internal void HandleDestroy()
        {
            OnDestroyView();
        }

        /// <summary>只调用一次，适合缓存组件、创建子 Widget。</summary>
        protected virtual void OnCreate() { }

        /// <summary>每次显示都会调用，用于数据绑定、启动动画。</summary>
        protected virtual void OnShow(object arg) { }

        /// <summary>每次隐藏调用，用于解绑事件、停止动画。</summary>
        protected virtual void OnHide() { }

        /// <summary>回收到对象池前调用，可清理临时状态。</summary>
        protected virtual void OnRecycle() { }

        /// <summary>真正销毁前调用。</summary>
        protected virtual void OnDestroyView() { }
    }
}
