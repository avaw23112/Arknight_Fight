using System;
using System.Collections.Generic;
using UnityEngine;

namespace Core.Interactive.UI
{
    public interface IUIPoolService
    {
        bool TryGet(Type viewType, out UIViewBase view);
        void Return(UIViewBase view);
        void SetCapacity(Type viewType, int capacity);
    }

    public class UIPoolService : IUIPoolService
    {
        private readonly Dictionary<Type, Stack<UIViewBase>> pools = new Dictionary<Type, Stack<UIViewBase>>();
        private readonly Dictionary<Type, int> capacities = new Dictionary<Type, int>();

        public bool TryGet(Type viewType, out UIViewBase view)
        {
            if (pools.TryGetValue(viewType, out var stack) && stack.Count > 0)
            {
                view = stack.Pop();
                return true;
            }

            view = null;
            return false;
        }

        public void Return(UIViewBase view)
        {
            var type = view.GetType();
            if (!pools.TryGetValue(type, out var stack))
            {
                stack = new Stack<UIViewBase>();
                pools[type] = stack;
            }

            if (capacities.TryGetValue(type, out var capacity) && stack.Count >= capacity)
            {
                UnityEngine.Object.Destroy(view.gameObject);
                return;
            }

            view.gameObject.SetActive(false);
            view.HandleRecycle();
            stack.Push(view);
        }

        public void SetCapacity(Type viewType, int capacity)
        {
            capacities[viewType] = Math.Max(0, capacity);
        }
    }
}
