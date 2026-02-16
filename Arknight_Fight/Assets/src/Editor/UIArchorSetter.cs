// 文件路径建议：Assets/Editor/UIAnchorSnapper.cs
// 这是 Editor 脚本：只能在 Unity 编辑器里运行，不会被打进最终包体。
#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UnityEngine.UI; // LayoutGroup / ScrollRect 等都在这里
using System;
using Object = UnityEngine.Object; // Type / StringComparison 等基础类型

public static class UIAnchorSnapper
{
    // =========================
    // 过滤规则开关（按你的需求默认开启）
    // =========================

    // 1) 是否跳过 “ScrollView 等官方复合控件” 的子层级
    // true：如果某个 RectTransform 的“父级链路上”出现 ScrollRect / Slider / InputField / Dropdown / Scrollbar / Toggle，
    //       则该 RectTransform 不会被处理（但控件根节点本身仍允许被处理）。
    private const bool SKIP_CHILDREN_UNDER_BUILTIN_UI_CONTROLS = true;

    // 2) 是否跳过 LayoutGroup 之下的子层级
    // true：如果某个 RectTransform 的“父级链路上”出现任意 LayoutGroup（Horizontal/Vertical/Grid），则不会被处理。
    private const bool SKIP_CHILDREN_UNDER_LAYOUT_GROUP = true;

    // 3) 是否在 Console 输出“被跳过的原因”（一般不建议开，会刷屏）
    private const bool VERBOSE_LOG_SKIP_REASON = false;

    // =========================
    // 菜单：全场景 Canvas 批量处理
    // =========================
    [MenuItem("Tools/UI/Anchors/把所有Canvas子物体锚点贴合到当前Rect(跳过ScrollView/LayoutGroup子层级)")]
    private static void SnapAllCanvasesChildrenAnchors()
    {
        // FindObjectsByType：
        // 在当前打开的场景中查找所有 Canvas（包含 inactive）。
        // FindObjectsInactive.Include：把未激活对象也纳入搜索范围，避免漏 UI。
        var canvases = Object.FindObjectsByType<Canvas>(FindObjectsInactive.Include, FindObjectsSortMode.None);

        int changedCount = 0;
        int skippedCount = 0;

        foreach (var canvas in canvases)
        {
            // GetComponentsInChildren(true)：
            // true 表示包含未激活的子物体。
            var rects = canvas.GetComponentsInChildren<RectTransform>(true);

            foreach (var rt in rects)
            {
                if (rt == null) continue;

                // rt.parent as RectTransform：
                // 锚点(Anchor)是“相对父 RectTransform”定义的，因此没有父 RectTransform 就没法计算。
                var parent = rt.parent as RectTransform;
                if (parent == null) continue;

                // 过滤：跳过官方控件子层级、LayoutGroup 子层级
                if (ShouldSkip(rt, out string reason))
                {
                    skippedCount++;
                    if (VERBOSE_LOG_SKIP_REASON)
                        Debug.Log($"[UIAnchorSnapper] Skip: {rt.name} | {reason}", rt);
                    continue;
                }

                if (SnapOne(rt, parent))
                    changedCount++;
            }
        }

        Debug.Log($"[UIAnchorSnapper] 完成：修改 {changedCount} 个 RectTransform，跳过 {skippedCount} 个。");
    }

    // =========================
    // 菜单：只处理选中对象（含子树）
    // =========================
    [MenuItem("Tools/UI/Anchors/把选中对象(含子物体)锚点贴合到当前Rect(跳过ScrollView/LayoutGroup子层级)")]
    private static void SnapSelectionAnchors()
    {
        var selected = Selection.gameObjects;
        if (selected == null || selected.Length == 0)
        {
            Debug.LogWarning("[UIAnchorSnapper] 未选中任何对象。请先在 Hierarchy 里选中一个 UI 对象或其父节点。");
            return;
        }

        int changedCount = 0;
        int skippedCount = 0;

        foreach (var go in selected)
        {
            if (go == null) continue;

            var rects = go.GetComponentsInChildren<RectTransform>(true);
            foreach (var rt in rects)
            {
                if (rt == null) continue;

                var parent = rt.parent as RectTransform;
                if (parent == null) continue;

                if (ShouldSkip(rt, out string reason))
                {
                    skippedCount++;
                    if (VERBOSE_LOG_SKIP_REASON)
                        Debug.Log($"[UIAnchorSnapper] Skip: {rt.name} | {reason}", rt);
                    continue;
                }

                if (SnapOne(rt, parent))
                    changedCount++;
            }
        }

        Debug.Log($"[UIAnchorSnapper] 完成：修改 {changedCount} 个 RectTransform，跳过 {skippedCount} 个。");
    }

    // =========================
    // 过滤逻辑（你提出的两条规则核心在这里）
    // =========================
    private static bool ShouldSkip(RectTransform rt, out string reason)
    {
        // reason：输出“为什么跳过”，用于调试或你未来调整规则时快速定位原因
        reason = string.Empty;

        // 规则 A：跳过 LayoutGroup 的子层级（但 LayoutGroup 自己允许处理）
        if (SKIP_CHILDREN_UNDER_LAYOUT_GROUP && IsChildOfLayoutGroup(rt))
        {
            reason = "Under LayoutGroup (Horizontal/Vertical/GridLayoutGroup) subtree.";
            return true;
        }

        // 规则 B：跳过官方复合 UI 控件的子层级（但控件根节点允许处理）
        if (SKIP_CHILDREN_UNDER_BUILTIN_UI_CONTROLS && IsChildOfBuiltinUIControl(rt))
        {
            reason = "Under built-in UI control subtree (e.g., ScrollView/Slider/InputField/Dropdown/Scrollbar/Toggle).";
            return true;
        }

        return false;
    }

    /// <summary>
    /// 判断 rt 是否位于任意 LayoutGroup 的“子层级”下（不包含 rt 自己）。
    /// LayoutGroup：
    ///   Unity 的 UI 自动布局基类，常见子类有：
    ///   - HorizontalLayoutGroup（横向排布）
    ///   - VerticalLayoutGroup（纵向排布）
    ///   - GridLayoutGroup（网格排布）
    /// 这些组件会在布局计算时主动改子物体的尺寸/位置，因此我们不去动它们的子节点锚点更安全。
    /// </summary>
    private static bool IsChildOfLayoutGroup(RectTransform rt)
    {
        // 从父级开始向上查（不包含自身）
        Transform p = rt.parent;
        while (p != null)
        {
            if (p.GetComponent<LayoutGroup>() != null)
                return true;

            p = p.parent;
        }
        return false;
    }

    /// <summary>
    /// 判断 rt 是否位于“官方复合 UI 控件”的子层级下（不包含 rt 自己）。
    /// 这里我们把以下控件视为“有内部结构、内部锚点不该被批量改动”的类型：
    /// - ScrollRect   （ScrollView 的核心组件：Viewport/Content/Scrollbar 内部结构很固定）
    /// - Slider       （有 Handle/Fill 等内部子节点）
    /// - Scrollbar    （有 SlidingArea/Handle 等内部子节点）
    /// - InputField   （有 Text/Placeholder 等内部子节点）
    /// - Dropdown     （有 Template/Item 等内部子节点）
    /// - Toggle       （有 Background/Checkmark 等内部子节点）
    ///
    /// 说明：
    /// - 我们只要父级链路上出现这些组件，就认为当前 rt 是“它的内部子物体”，应跳过。
    /// - 但控件根节点本身（挂组件的那一层）仍允许你处理，因为你可能想对它做整体布局。
    /// </summary>
    private static bool IsChildOfBuiltinUIControl(RectTransform rt)
    {
        Transform p = rt.parent;
        while (p != null)
        {
            // ScrollView 的核心：ScrollRect（它不是 Selectable，因此单独判断）
            if (p.GetComponent<ScrollRect>() != null)
                return true;

            // 以下都是 Selectable 的派生类，但我们按具体类型判断，避免把 Button 这类也误伤得太狠
            if (p.GetComponent<Slider>() != null)
                return true;

            if (p.GetComponent<Scrollbar>() != null)
                return true;

            if (p.GetComponent<InputField>() != null)
                return true;

            if (p.GetComponent<Dropdown>() != null)
                return true;

            if (p.GetComponent<Toggle>() != null)
                return true;

            // 可选：如果你项目里用 TextMeshPro 的下拉/输入框，也会有类似“内部结构不要动”的问题。
            // 这里用反射按类型名判断，避免项目未安装 TMPro 时编译报错。
            if (HasComponentByTypeName(p, "TMPro.TMP_InputField, Unity.TextMeshPro"))
                return true;

            if (HasComponentByTypeName(p, "TMPro.TMP_Dropdown, Unity.TextMeshPro"))
                return true;

            p = p.parent;
        }
        return false;
    }

    /// <summary>
    /// 通过“程序集限定类型名”判断组件是否存在（用于可选支持 TMPro，但不强依赖 TMPro 包）。
    /// </summary>
    /// <param name="t">t：要检测的 Transform。</param>
    /// <param name="assemblyQualifiedName">
    /// assemblyQualifiedName：形如 "Namespace.TypeName, AssemblyName" 的字符串。
    /// 例："TMPro.TMP_InputField, Unity.TextMeshPro"
    /// </param>
    private static bool HasComponentByTypeName(Transform t, string assemblyQualifiedName)
    {
        // Type.GetType：
        // 通过字符串拿到 Type。
        // 如果项目里没有对应程序集/类型，会返回 null（不会报错）。
        Type type = Type.GetType(assemblyQualifiedName);
        if (type == null) return false;

        // GetComponent(Type)：
        // 用 Type 动态查询组件是否挂在该对象上。
        return t.GetComponent(type) != null;
    }

    // =========================
    // 核心：对单个 RectTransform 做“锚点贴合当前矩形”
    // =========================
    private static bool SnapOne(RectTransform rt, RectTransform parent)
    {
        // parent.rect.size：
        // 父容器当前可布局矩形的宽高（单位：像素/Canvas单位）。
        // 我们需要它来把 offset（像素偏移）换算成 anchor（0~1 的比例）。
        Vector2 parentSize = parent.rect.size;

        // 防止除以 0：父容器尺寸为 0 时无法换算比例
        if (Mathf.Approximately(parentSize.x, 0f) || Mathf.Approximately(parentSize.y, 0f))
            return false;

        // AnchorMin / AnchorMax：
        //   - 描述“锚点框”的左下角/右上角（相对父容器的比例坐标）。
        //   - (0,0) 是父容器左下角，(1,1) 是父容器右上角。
        //
        // offsetMin / offsetMax：
        //   - 描述“当前矩形边缘”相对“锚点框边缘”的像素偏移。
        //   - offsetMin 对应左下边缘偏移，offsetMax 对应右上边缘偏移。
        //
        // 目标“锚点贴合当前 Rect 四角”的含义：
        //   1) 把 offsetMin/offsetMax 吃进 anchor（变成比例偏移）
        //   2) 然后把 offsetMin/offsetMax 归零
        //
        // 好处：
        //   - 视觉位置/大小不变
        //   - 锚点变成贴合当前矩形四角，后续分辨率变化时更省手工校对
        Vector2 oldAnchorMin = rt.anchorMin;
        Vector2 oldAnchorMax = rt.anchorMax;
        Vector2 oldOffsetMin = rt.offsetMin;
        Vector2 oldOffsetMax = rt.offsetMax;

        Vector2 newAnchorMin = new Vector2(
            oldAnchorMin.x + oldOffsetMin.x / parentSize.x,
            oldAnchorMin.y + oldOffsetMin.y / parentSize.y
        );

        Vector2 newAnchorMax = new Vector2(
            oldAnchorMax.x + oldOffsetMax.x / parentSize.x,
            oldAnchorMax.y + oldOffsetMax.y / parentSize.y
        );

        // 如果已经是目标状态就不改（避免无意义 Dirty/Undo）
        bool alreadySnapped =
            Approximately2(oldAnchorMin, newAnchorMin) &&
            Approximately2(oldAnchorMax, newAnchorMax) &&
            Approximately2(oldOffsetMin, Vector2.zero) &&
            Approximately2(oldOffsetMax, Vector2.zero);

        if (alreadySnapped)
            return false;

        // Undo.RecordObject：
        // 让批处理可撤销（Ctrl+Z），否则一口气改错很难回退。
        Undo.RecordObject(rt, "Snap UI Anchors To Current Rect");

        rt.anchorMin = newAnchorMin;
        rt.anchorMax = newAnchorMax;

        // offset 清零：锚点已贴到当前矩形边缘，偏移就应归零以保持视觉不变
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;

        // 标记脏：提示 Unity 该对象数据已变，需要保存到场景
        EditorUtility.SetDirty(rt);

        return true;
    }

    /// <summary>
    /// 近似比较 Vector2（避免浮点误差导致“看起来相等但判定不相等”）
    /// </summary>
    /// <param name="a">a：第一个向量。</param>
    /// <param name="b">b：第二个向量。</param>
    /// <param name="eps">eps：允许误差阈值，UI 浮点误差很常见。</param>
    private static bool Approximately2(Vector2 a, Vector2 b, float eps = 0.0001f)
    {
        return Mathf.Abs(a.x - b.x) < eps && Mathf.Abs(a.y - b.y) < eps;
    }
}
#endif
