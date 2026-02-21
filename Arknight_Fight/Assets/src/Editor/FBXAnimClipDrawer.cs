namespace Editor
{
 #if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;                       // EditorWindow / Selection / AssetDatabase 等编辑器 API
using UnityEngine;                       // Object / Debug / GUILayout 等

/// <summary>
/// FBX 动画提取 + 重命名工具（独立面板）
/// - 从选中的 FBX 中提取 AnimationClip 子资源为独立 .anim 文件
/// - 输出到 FBX 同级目录
/// - 重命名规则：
///   1 个 Clip:    {FBX原名}_Anim
///   多个 Clip:    {FBX原名}_Anim_1..n   （按 FBX 内 Clip 顺序从 1 到 n 递增）
/// </summary>
public class FbxClipExtractPanel : EditorWindow
{
    // 是否覆盖同名 .anim 文件（同级目录里已经存在同名输出时）
    // true ：删除旧文件再写入，确保输出文件名严格符合命名规则
    // false：不删除旧文件，但会导致命名冲突；此时会生成唯一文件名（会偏离你要求的精确命名）
    private bool _overwriteExisting = true;

    // 是否在批量处理多个 FBX 时显示进度条
    private bool _showProgressBar = true;

    // 菜单入口：打开独立面板
    [MenuItem("Tools/FBX/Extract Clips Panel")]
    private static void OpenWindow()
    {
        // GetWindow<T>(utility, title, focus)
        // utility: true  => 工具窗样式
        // title  : 窗口标题
        // focus  : true  => 打开后聚焦
        var win = GetWindow<FbxClipExtractPanel>(true, "FBX Clip Extractor", true);

        // 限制最小尺寸，避免 UI 过挤
        win.minSize = new Vector2(520f, 260f);
    }

    private void OnGUI()
    {
        GUILayout.Space(8);
        EditorGUILayout.LabelField("FBX 动画提取 + 重命名", EditorStyles.boldLabel);

        EditorGUILayout.HelpBox(
            "使用方法：\n" +
            "1) 在 Project 里选中一个或多个 .fbx\n" +
            "2) 点击下方按钮\n\n" +
            "输出：在 FBX 同级目录生成 .anim。\n" +
            "命名：FBX原名_Anim 或 FBX原名_Anim_1..n。",
            MessageType.Info
        );

        GUILayout.Space(6);

        _overwriteExisting = EditorGUILayout.ToggleLeft("若输出同名 .anim 已存在，则覆盖（推荐开启以严格符合命名规则）", _overwriteExisting);
        _showProgressBar   = EditorGUILayout.ToggleLeft("批量处理时显示进度条", _showProgressBar);

        GUILayout.Space(10);

        string[] selectedFbxPaths = GetSelectedFbxPaths();

        EditorGUILayout.LabelField($"当前选择 FBX 数量：{selectedFbxPaths.Length}");

        using (new EditorGUI.IndentLevelScope())
        {
            using (var scroll = new EditorGUILayout.ScrollViewScope(Vector2.zero, GUILayout.Height(70)))
            {
                if (selectedFbxPaths.Length == 0)
                {
                    EditorGUILayout.LabelField("（未选择 .fbx）");
                }
                else
                {
                    foreach (string p in selectedFbxPaths)
                        EditorGUILayout.LabelField(p);
                }
            }
        }

        GUILayout.Space(10);

        using (new EditorGUI.DisabledScope(selectedFbxPaths.Length == 0))
        {
            if (GUILayout.Button("提取并重命名（从当前选择）", GUILayout.Height(36)))
            {
                ExtractFromFbxPaths(selectedFbxPaths, _overwriteExisting, _showProgressBar);
            }
        }

        GUILayout.Space(6);

        EditorGUILayout.HelpBox(
            "注意：本工具只在编辑器中运行（EditorWindow + AssetDatabase）。\n" +
            "编号顺序：优先按 FBX 导入器（Import Settings > Animation）里的 Clip 顺序；匹配不全时会用剩余 Clip 的自然顺序补齐。",
            MessageType.None
        );
    }

    /// <summary>
    /// 获取当前 Project 选择中所有 .fbx 的资产路径。
    /// </summary>
    private static string[] GetSelectedFbxPaths()
    {
        // Selection.objects：Project 窗口当前选择的对象集合
        UnityEngine.Object[] objs = Selection.objects;

        var paths = new List<string>(capacity: objs.Length);

        foreach (UnityEngine.Object o in objs)
        {
            // 将资产对象映射到项目路径，例如 "Assets/Chars/Hero.fbx"
            string path = AssetDatabase.GetAssetPath(o);

            if (string.IsNullOrEmpty(path))
                continue;

            // 只处理 .fbx（忽略大小写）
            if (!path.EndsWith(".fbx", StringComparison.OrdinalIgnoreCase))
                continue;

            paths.Add(path);
        }

        // 去重，避免重复处理
        return paths.Distinct().ToArray();
    }

    /// <summary>
    /// 批量处理多个 FBX：提取 AnimationClip 并保存为 .anim
    /// </summary>
    /// <param name="fbxPaths">要处理的 FBX 资产路径数组，例如 "Assets/xxx.fbx"</param>
    /// <param name="overwriteExisting">是否覆盖同名输出 .anim（见字段说明）</param>
    /// <param name="showProgressBar">是否显示进度条（批量处理更直观）</param>
    private static void ExtractFromFbxPaths(string[] fbxPaths, bool overwriteExisting, bool showProgressBar)
    {
        if (fbxPaths == null || fbxPaths.Length == 0)
            return;

        try
        {
            for (int fbxIndex = 0; fbxIndex < fbxPaths.Length; fbxIndex++)
            {
                string fbxPath = fbxPaths[fbxIndex];

                if (showProgressBar)
                {
                    // progress：0..1 的进度
                    EditorUtility.DisplayProgressBar(
                        "Extracting FBX Clips",
                        $"Processing: {fbxPath}",
                        (float)fbxIndex / Mathf.Max(1, fbxPaths.Length)
                    );
                }

                ExtractSingleFbx(fbxPath, overwriteExisting);
            }
        }
        finally
        {
            if (showProgressBar)
                EditorUtility.ClearProgressBar();

            // 保存与刷新，确保新生成的 .anim 立刻显示在 Project 中
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        Debug.Log($"[FBX Clip Extractor] 完成：共处理 {fbxPaths.Length} 个 FBX。");
    }

    /// <summary>
    /// 处理单个 FBX：提取其内部 AnimationClip 子资源并保存为独立 .anim
    /// </summary>
    /// <param name="fbxPath">FBX 的资产路径，例如 "Assets/Chars/Hero.fbx"</param>
    /// <param name="overwriteExisting">是否覆盖同名输出 .anim</param>
    private static void ExtractSingleFbx(string fbxPath, bool overwriteExisting)
    {
        if (string.IsNullOrEmpty(fbxPath))
            return;

        // 输出目录：FBX 同级目录
        string outDir = Path.GetDirectoryName(fbxPath)?.Replace("\\", "/");
        if (string.IsNullOrEmpty(outDir))
            return;

        // FBX 原名（不含扩展名）
        string fbxBaseName = Path.GetFileNameWithoutExtension(fbxPath);

        // 获取导入器（FBX 通常对应 ModelImporter），用于拿到 Clip 顺序信息
        var importer = AssetImporter.GetAtPath(fbxPath) as ModelImporter;

        // 读取 FBX 内嵌的 AnimationClip 子资源
        var subClips = AssetDatabase
            .LoadAllAssetRepresentationsAtPath(fbxPath)
            .OfType<AnimationClip>()
            .Where(IsValidClip)
            .ToList();

        if (subClips.Count == 0)
        {
            Debug.LogWarning($"[FBX Clip Extractor] {fbxPath} 未找到可提取的 AnimationClip。");
            return;
        }

        // 从导入器拿到“期望顺序”的 clip 名称列表
        List<string> orderedNames = GetImporterClipNamesInOrder(importer);

        // 名称 -> 队列：支持同名 clip 按出现顺序逐个取出
        var nameToQueue = new Dictionary<string, Queue<AnimationClip>>(StringComparer.Ordinal);
        foreach (var c in subClips)
        {
            if (!nameToQueue.TryGetValue(c.name, out var q))
            {
                q = new Queue<AnimationClip>();
                nameToQueue.Add(c.name, q);
            }
            q.Enqueue(c);
        }

        // 生成最终“按顺序排列”的原始 clip 列表
        var orderedOriginalClips = new List<AnimationClip>(capacity: subClips.Count);

        if (orderedNames.Count > 0)
        {
            // 优先按导入器顺序匹配
            foreach (string clipName in orderedNames)
            {
                if (nameToQueue.TryGetValue(clipName, out var q) && q.Count > 0)
                    orderedOriginalClips.Add(q.Dequeue());
            }
        }

        // 把剩余未匹配到的 clip 补齐，保证不漏
        foreach (var kv in nameToQueue)
        {
            while (kv.Value.Count > 0)
                orderedOriginalClips.Add(kv.Value.Dequeue());
        }

        int total = orderedOriginalClips.Count;

        // 逐个克隆并保存为 .anim
        for (int i = 0; i < total; i++)
        {
            AnimationClip src = orderedOriginalClips[i];

            // ★ 命名规则（按你的要求去掉括号）：
            // - 单个：{FBX原名}_Anim
            // - 多个：{FBX原名}_Anim_1..n
            // i 从 0 开始，所以编号使用 (i + 1)
            string newName = (total == 1)
                ? $"{fbxBaseName}_Anim"
                : $"{fbxBaseName}_Anim_{i + 1}";

            // 输出路径：同级目录 + .anim
            string outPath = $"{outDir}/{MakeSafeFileName(newName)}.anim";

            // 同名处理
            if (AssetDatabase.LoadAssetAtPath<AnimationClip>(outPath) != null)
            {
                if (overwriteExisting)
                {
                    AssetDatabase.DeleteAsset(outPath);
                }
                else
                {
                    // 会导致文件名偏离规则（自动加后缀），所以默认建议 overwriteExisting=true
                    outPath = AssetDatabase.GenerateUniqueAssetPath(outPath);
                }
            }

            // 克隆：从 FBX 子资源复制出独立 AnimationClip（脱离 FBX）
            AnimationClip copy = UnityEngine.Object.Instantiate(src);

            // 设置新 clip 的对象名（Inspector 更直观，也有助于后续引用）
            copy.name = newName;

            // 保存为独立 .anim 资产文件
            AssetDatabase.CreateAsset(copy, outPath);

            Debug.Log($"[FBX Clip Extractor] Extracted: {fbxPath} -> {outPath}");
        }
    }

    /// <summary>
    /// 从 FBX 导入器里获取 clip 的“顺序名称列表”。
    /// </summary>
    private static List<string> GetImporterClipNamesInOrder(ModelImporter importer)
    {
        var result = new List<string>();
        if (importer == null)
            return result;

        // clipAnimations：用户在 Import Settings > Animation 手动配置过的列表（优先）
        ModelImporterClipAnimation[] clips = importer.clipAnimations;

        // defaultClipAnimations：Unity 自动解析出的默认列表
        if (clips == null || clips.Length == 0)
            clips = importer.defaultClipAnimations;

        if (clips == null || clips.Length == 0)
            return result;

        for (int i = 0; i < clips.Length; i++)
        {
            string n = clips[i].name;
            if (!string.IsNullOrEmpty(n))
                result.Add(n);
        }

        return result;
    }

    /// <summary>
    /// 过滤 Unity 可能生成的内部/预览 Clip（不同版本可能略有差异）
    /// </summary>
    private static bool IsValidClip(AnimationClip clip)
    {
        if (clip == null)
            return false;

        if (string.IsNullOrEmpty(clip.name))
            return false;

        // "__" 开头通常是内部用途
        if (clip.name.StartsWith("__", StringComparison.Ordinal))
            return false;

        return true;
    }

    /// <summary>
    /// 清理文件名中的非法字符，避免文件系统报错。
    /// </summary>
    private static string MakeSafeFileName(string name)
    {
        char[] invalid = Path.GetInvalidFileNameChars();
        foreach (char c in invalid)
            name = name.Replace(c, '_');

        return name;
    }
}
#endif
}