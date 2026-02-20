using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

namespace Core.Interactive.UI.Tools.UITools
{
    /// <summary>
    /// 常用 UI 查找工具（全部静态），统一深度搜索逻辑，减少遍历样板。
    /// </summary>
    public static class UITool
    {
        private static readonly Dictionary<string, GameObject> Cache = new Dictionary<string, GameObject>(StringComparer.OrdinalIgnoreCase);
        private static Transform globalCacheRoot;

        /// <summary>
        /// 从 root 开始按深度优先搜索名字匹配的 GameObject。
        /// 支持包含匹配（默认忽略大小写）。未找到返回 null。
        /// </summary>
        public static GameObject Find(GameObject root, string keyword, bool includeInactive = true, StringComparison comparison = StringComparison.OrdinalIgnoreCase)
        {
            if (root == null || string.IsNullOrEmpty(keyword))
            {
                return null;
            }

            var stack = new Stack<Transform>();
            stack.Push(root.transform);

            while (stack.Count > 0)
            {
                var current = stack.Pop();
                if (!includeInactive && !current.gameObject.activeInHierarchy)
                {
                    // 跳过未激活节点及其子节点
                    continue;
                }

                if (current.name.IndexOf(keyword, comparison) >= 0)
                {
                    return current.gameObject;
                }

                for (var i = current.childCount - 1; i >= 0; i--)
                {
                    stack.Push(current.GetChild(i));
                }
            }
            throw new NullReferenceException("[UITOOLS] keyword can't found");
        }

        /// <summary>
        /// 深度优先搜索子节点并返回第一个命中的组件。
        /// </summary>
        public static T FindComponent<T>(GameObject root, bool includeInactive = true) where T : Component
        {
            if (root == null)
            {
                return null;
            }

            var stack = new Stack<Transform>();
            stack.Push(root.transform);

            while (stack.Count > 0)
            {
                var current = stack.Pop();
                if (!includeInactive && !current.gameObject.activeInHierarchy)
                {
                    continue;
                }

                var comp = current.GetComponent<T>();
                if (comp != null)
                {
                    return comp;
                }

                for (var i = current.childCount - 1; i >= 0; i--)
                {
                    stack.Push(current.GetChild(i));
                }
            }
            throw new NullReferenceException($"[UITOOLS] root can't found {typeof(T).Name} Component");
        }
        
        /// <summary>
        /// 从 root 开始按深度优先搜索名字匹配的 GameObject。
        /// 支持包含匹配（默认忽略大小写）。未找到返回 null。
        /// </summary>
        public static T FindComponentInChild<T>(GameObject root, string keyword, bool includeInactive = true, StringComparison comparison = StringComparison.OrdinalIgnoreCase) where T : Component
        {
            if (root == null || string.IsNullOrEmpty(keyword))
            {
                return null;
            }

            var stack = new Stack<Transform>();
            stack.Push(root.transform);

            while (stack.Count > 0)
            {
                var current = stack.Pop();
                if (!includeInactive && !current.gameObject.activeInHierarchy)
                {
                    continue;
                }

                if (current.name.IndexOf(keyword, comparison) >= 0)
                {
                    return current.gameObject.GetComponent<T>();
                }

                for (var i = current.childCount - 1; i >= 0; i--)
                {
                    stack.Push(current.GetChild(i));
                }
            }

            throw new NullReferenceException("[UITOOLS] keyword can't found");
        }

        /// <summary>
        /// 销毁目标 GameObject，默认使用 Object.Destroy（下一帧生效）。
        /// </summary>
        public static void Destroy(GameObject target, bool immediate = false)
        {
            if (target == null)
            {
                return;
            }

            if (immediate)
            {
                UnityEngine.Object.DestroyImmediate(target);
            }
            else
            {
                UnityEngine.Object.Destroy(target);
            }
        }

        /// <summary>
        /// 通过名字包含匹配查找并销毁子节点（深度优先）。找不到则无操作。
        /// </summary>
        public static void DestroyChild(GameObject root, string keyword, bool includeInactive = true, bool immediate = false, StringComparison comparison = StringComparison.OrdinalIgnoreCase)
        {
            var child = Find(root, keyword, includeInactive, comparison);
            Destroy(child, immediate);
        }

        /// <summary>
        /// 销毁指定节点下的所有直接子对象。
        /// </summary>
        public static void DestroyAllChild(GameObject root, bool immediate = false)
        {
            if (root == null)
            {
                return;
            }

            var t = root.transform;
            // 反向遍历可同时兼容 Destroy 和 DestroyImmediate，且零 GC。
            for (var i = t.childCount - 1; i >= 0; i--)
            {
                var child = t.GetChild(i).gameObject;
                if (immediate)
                {
                    UnityEngine.Object.DestroyImmediate(child);
                }
                else
                {
                    UnityEngine.Object.Destroy(child);
                }
            }
        }

        /// <summary>
        /// 将匹配 keyword 的对象缓存起来：设为不激活并移动到安全缓存节点，避免刷新/销毁。
        /// </summary>
        /// <param name="stashRoot">藏匿根节点，同时作为查找范围的根；若存在布局组件，则改用全局 CacheRoot 存放。</param>
        /// <param name="keyword">用于在 stashRoot 子层级匹配目标 GameObject 名称（包含匹配，忽略大小写）。</param>
        public static void ItemCache(GameObject stashRoot, string keyword)
        {
            if (stashRoot == null || string.IsNullOrEmpty(keyword))
            {
                return;
            }

            var target = Find(stashRoot, keyword, true, StringComparison.OrdinalIgnoreCase);
            if (target == null)
            {
                return;
            }

            var safeParent = GetSafeCacheRoot(stashRoot.transform);

            // 保留世界矩阵以避免布局/缩放影响。
            target.transform.SetParent(safeParent, true);
            target.SetActive(false);

            Cache[keyword] = target;
        }

        /// <summary>
        /// 复制并激活已缓存的对象。返回新实例；未缓存返回 null。
        /// </summary>
        public static GameObject ItemResolve(string keyword, Transform parent = null, bool worldPositionStays = true)
        {
            if (string.IsNullOrEmpty(keyword) || !Cache.TryGetValue(keyword, out var template) || template == null)
            {
                return null;
            }

            var instance = UnityEngine.Object.Instantiate(template, parent, worldPositionStays);
            instance.name = template.name;
            instance.SetActive(true);
            return instance;
        }

        private static Transform GetSafeCacheRoot(Transform preferred)
        {
            if (preferred != null && !HasLayoutAffectingComponents(preferred))
            {
                return preferred;
            }

            if (globalCacheRoot == null)
            {
                var go = new GameObject("__UIHiddenCache");
                UnityEngine.Object.DontDestroyOnLoad(go);
                globalCacheRoot = go.transform;
            }

            return globalCacheRoot;
        }

        private static bool HasLayoutAffectingComponents(Transform t)
        {
            if (t == null)
            {
                return false;
            }

            return t.GetComponent<LayoutGroup>() != null
                   || t.GetComponent<ContentSizeFitter>() != null
                   || t.GetComponent<LayoutElement>() != null;
        }

        #region UI Event Helpers

        /// <summary>
        /// 绑定 Button 点击；可选择清空旧监听。
        /// </summary>
        public static void SetButtonClick(Button button, UnityAction handler, bool clearExisting = true)
        {
            if (button == null)
            {
                return;
            }

            if (clearExisting)
            {
                button.onClick.RemoveAllListeners();
            }

            if (handler != null)
            {
                button.onClick.AddListener(handler);
            }
        }

        /// <summary>
        /// 追加 Button 点击监听。
        /// </summary>
        public static void AddButtonClick(Button button, UnityAction handler)
        {
            if (button == null || handler == null)
            {
                return;
            }

            button.onClick.AddListener(handler);
        }

        /// <summary>
        /// 查找并绑定 Button 点击（按名称匹配子物体）。
        /// </summary>
        public static void AddButtonClick(GameObject root, string keyword, UnityAction handler, bool clearExisting = true, bool includeInactive = true)
        {
            var btn = FindComponentInChild<Button>(root, keyword, includeInactive);
            SetButtonClick(btn, handler, clearExisting);
        }

        /// <summary>
        /// 绑定 Toggle 状态变更；可选择清空旧监听。
        /// </summary>
        public static void SetToggleChanged(Toggle toggle, UnityAction<bool> handler, bool clearExisting = true)
        {
            if (toggle == null)
            {
                return;
            }

            if (clearExisting)
            {
                toggle.onValueChanged.RemoveAllListeners();
            }

            if (handler != null)
            {
                toggle.onValueChanged.AddListener(handler);
            }
        }

        /// <summary>
        /// 查找并绑定 Toggle 状态变更（按名称匹配子物体）。
        /// </summary>
        public static void SetToggleChanged(GameObject root, string keyword, UnityAction<bool> handler, bool clearExisting = true, bool includeInactive = true)
        {
            var tg = FindComponentInChild<Toggle>(root, keyword, includeInactive);
            SetToggleChanged(tg, handler, clearExisting);
        }

        /// <summary>
        /// 绑定 Dropdown 选项变更；可选择清空旧监听。
        /// </summary>
        public static void SetDropdownChanged(Dropdown dropdown, UnityAction<int> handler, bool clearExisting = true)
        {
            if (dropdown == null)
            {
                return;
            }

            if (clearExisting)
            {
                dropdown.onValueChanged.RemoveAllListeners();
            }

            if (handler != null)
            {
                dropdown.onValueChanged.AddListener(handler);
            }
        }

        /// <summary>
        /// 查找并绑定 Dropdown 选项变更（按名称匹配子物体）。
        /// </summary>
        public static void SetDropdownChanged(GameObject root, string keyword, UnityAction<int> handler, bool clearExisting = true, bool includeInactive = true)
        {
            var dd = FindComponentInChild<Dropdown>(root, keyword, includeInactive);
            SetDropdownChanged(dd, handler, clearExisting);
        }

        #endregion
    }
}
