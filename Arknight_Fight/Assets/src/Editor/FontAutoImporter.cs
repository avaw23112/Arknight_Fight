// 放到 Assets/Editor/FontAutoImporter.cs
// 这是一个“编辑器脚本”：只在 Unity Editor 里运行，打包到游戏时不会进入最终包体。
//（新名词解释）
// - 编辑器脚本：专门扩展 Unity 编辑器的代码，用来批处理/自动化资产操作。
// - AssetDatabase：Unity 编辑器提供的“资产数据库 API”，用来查找、创建、保存 Assets。
// - MenuItem：在 Unity 顶部菜单栏加一个按钮入口。

#if UNITY_EDITOR
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

// TextMeshPro 的 API
using TMPro;
using UnityEngine.TextCore.LowLevel;

public static class FontAutoImporter
{
    // ===== 你可以改的配置 =====

    // 需要扫描的源字体目录（把 .ttf/.otf 放这里）
    // 参数作用：告诉脚本去哪里找“原始字体文件”
    private const string SourceFontFolder = "Assets/Art/Front/Raw";

    // 生成 TMP Font Asset 的输出目录
    // 参数作用：告诉脚本把生成出来的 .asset 放在哪
    private const string OutputTmpFolder = "Assets/Art/Front/TMP";

    // 你的中文兜底字体“名字关键字”（不是文件名也行，包含即可）
    // 参数作用：脚本会在“已生成的 TMP 字体”里找一个名字包含此关键字的字体，当作 fallback
    // 举例：你生成了 "SourceHanSansSC-Regular_TMP" 或 "NotoSansCJKsc-Regular_TMP"
    private const string CjkFallbackNameContains = "HarmonyOS"; // 也可改成 "NotoSans" / "HarmonyOS" / "OPPOSans"

    // ===== 字体生成参数（偏科幻 UI 的推荐默认）=====

    // 字形采样点大小（sampling point size）
    // 参数作用：生成 SDF 时用来采样字形轮廓的“参考字号”。越大细节越多，但生成更慢、也更吃 atlas。
    private const int SamplingPointSize = 90;

    // 字形在图集里的边距（padding）
    // 参数作用：避免 SDF 边缘在缩放/发光时互相污染；做科幻 UI 常见会加描边/Glow，padding 不要太小。
    private const int AtlasPadding = 9;

    // 图集尺寸（atlasWidth/atlasHeight）
    // 参数作用：字形会被打包进一张或多张“贴图图集”，分辨率越大能容纳更多字形，但占内存也更多。
    private const int AtlasWidth = 2048;
    private const int AtlasHeight = 2048;

    // 渲染模式：SDFAA（SDF + 抗锯齿）
    // 参数作用：决定 TMP 用什么方式生成/渲染字形。SDFAA 是 UI 科技风很常用的平衡方案。
    private const GlyphRenderMode RenderMode = GlyphRenderMode.SDFAA;

    // Dynamic：动态字库（运行时按需加入字形）
    // 参数作用：尤其适合中文：不可能一次性把所有汉字都塞进图集里，所以用动态模式“用到再加”。
    private const AtlasPopulationMode PopulationMode = AtlasPopulationMode.Dynamic;

    // 多图集支持：当第一张 atlas 装不下更多字形时，自动开新的一张
    // 参数作用：避免动态字形增长时“装不下就报错”。
    private const bool EnableMultiAtlasSupport = true;

    // 菜单入口：Tools/Fonts/Batch Create TMP Font Assets
    [MenuItem("Tools/Fonts/Batch Create TMP Font Assets")]
    public static void BatchCreateTmpFontAssets()
    {
        // 确保输出目录存在（如果没有就创建）
        EnsureFolder(OutputTmpFolder);

        // 1) 找到 SourceFontFolder 下的所有 Font 资产
        // FindAssets 返回的是 GUID（资产唯一标识），再用 GUID 转路径。
        string[] fontGuids = AssetDatabase.FindAssets("t:Font", new[] { SourceFontFolder });
        if (fontGuids == null || fontGuids.Length == 0)
        {
            Debug.LogWarning($"[FontAutoImporter] 在目录中找不到 Font：{SourceFontFolder}");
            return;
        }

        // 2) 先把已有的 TMP 字体都读出来（用于找中文 fallback）
        // 说明：我们会在生成完后，再补充设置 fallback。
        //（新名词解释）
        // - fallback：主字体缺字时，用备用字体补齐，避免显示方块。
        List<TMP_FontAsset> createdAssets = new List<TMP_FontAsset>();

        // 3) 逐个生成 TMP_FontAsset
        foreach (string guid in fontGuids)
        {
            string fontPath = AssetDatabase.GUIDToAssetPath(guid);
            Font font = AssetDatabase.LoadAssetAtPath<Font>(fontPath);
            if (font == null)
                continue;

            string fontFileName = Path.GetFileNameWithoutExtension(fontPath);
            string outPath = $"{OutputTmpFolder}/{fontFileName}_TMP.asset";

            // 如果已经生成过，就跳过（避免重复生成覆盖你的手工调整）
            if (File.Exists(outPath))
            {
                TMP_FontAsset existing = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(outPath);
                if (existing != null)
                {
                    createdAssets.Add(existing);
                    continue;
                }
            }

            // CreateFontAsset：把 Font 转成 TMP_FontAsset
            // 参数逐一说明：
            // - font：源 Font（Unity 导入的 .ttf/.otf）
            // - SamplingPointSize：采样字号（影响 SDF 细节）
            // - AtlasPadding：图集中每个字形周围留白（避免描边/发光互相污染）
            // - RenderMode：SDF 生成/渲染模式
            // - AtlasWidth / AtlasHeight：图集分辨率
            // - PopulationMode：Dynamic 表示运行时按需加入字形（适合中文）
            // - EnableMultiAtlasSupport：图集不够时自动扩展为多张
            TMP_FontAsset tmpAsset = TMP_FontAsset.CreateFontAsset(
                font,
                SamplingPointSize,
                AtlasPadding,
                RenderMode,
                AtlasWidth,
                AtlasHeight,
                PopulationMode,
                EnableMultiAtlasSupport
            );

            if (tmpAsset == null)
            {
                Debug.LogWarning($"[FontAutoImporter] 生成 TMP_FontAsset 失败：{fontPath}");
                continue;
            }

            // 4) 写入到项目中（创建 .asset）
            AssetDatabase.CreateAsset(tmpAsset, outPath);

            // 5) 把生成过程中产生的 Material/AtlasTexture 作为“子资源”塞进同一个 .asset 里，避免散落
            //（新名词解释）
            // - 子资源（Sub-Asset）：一个 .asset 文件里可以包含多个对象，管理更整洁。
            if (tmpAsset.material != null)
            {
                AssetDatabase.AddObjectToAsset(tmpAsset.material, tmpAsset);
            }
            if (tmpAsset.atlasTexture != null)
            {
                AssetDatabase.AddObjectToAsset(tmpAsset.atlasTexture, tmpAsset);
            }

            EditorUtility.SetDirty(tmpAsset);
            createdAssets.Add(tmpAsset);

            Debug.Log($"[FontAutoImporter] 已生成：{outPath}");
        }

        // 6) 保存资产
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        // 7) 设定 fallback：找一个中文 TMP 字体作为后备字体
        TMP_FontAsset cjkFallback = FindCreatedTmpFontAssetContainsName(createdAssets, CjkFallbackNameContains);

        if (cjkFallback != null)
        {
            foreach (var asset in createdAssets)
            {
                // asset == null：列表里可能混入了空引用（例如 Load 失败）
                // asset == cjkFallback：fallback 字体自己没必要再把自己加进自己的 fallback 里
                if (asset == null || asset == cjkFallback)
                    continue;

                // TMP_FontAsset.fallbackFontAssetTable 可能是 null（没初始化过）
                // 必要逻辑说明：
                // - 你马上要调用 Contains / Add，这要求它必须是一个已实例化的 List
                // - 所以这里要兜底 new 一个
                if (asset.fallbackFontAssetTable == null)
                {
                    asset.fallbackFontAssetTable = new List<TMP_FontAsset>(capacity: 1);
                    // 参数说明：
                    // - capacity: 预分配容量，1 表示我们至少会放一个 fallback（cjkFallback）
                    //   这不是必须的，只是避免第一次 Add 时内部扩容带来的小开销
                    EditorUtility.SetDirty(asset); // 告诉 Unity：这个 ScriptableObject 被改了，需要保存
                }

                // 避免重复添加：Contains 用来检查表里是否已有同一个 TMP_FontAsset 引用
                if (!asset.fallbackFontAssetTable.Contains(cjkFallback))
                {
                    asset.fallbackFontAssetTable.Add(cjkFallback); // Add：把中文字体加入后备表
                    EditorUtility.SetDirty(asset);                 // 再标脏一次，确保保存时不会丢改动
                }
            }

            AssetDatabase.SaveAssets(); // 把所有 SetDirty 的资源写回磁盘
            Debug.Log($"[FontAutoImporter] 已将中文 fallback 设置为：{cjkFallback.name}");
        }
        else
        {
            Debug.LogWarning(
                "[FontAutoImporter] 没找到中文 fallback TMP 字体。\n" +
                $"请先把中文字体（如 SourceHanSans/NotoSansCJK/HarmonyOS Sans/OPPO Sans）也放进 {SourceFontFolder} 并生成，\n" +
                $"或把 CjkFallbackNameContains 改成你实际的中文字体名字关键字。"
            );
        }
    }

    // 确保目录存在：支持 "Assets/xxx/yyy" 这种层级创建
    private static void EnsureFolder(string folderPath)
    {
        if (AssetDatabase.IsValidFolder(folderPath))
            return;

        // 把路径拆开逐级创建（Unity 只能逐级创建文件夹）
        string[] parts = folderPath.Split('/');
        string current = parts[0]; // "Assets"
        for (int i = 1; i < parts.Length; i++)
        {
            string next = $"{current}/{parts[i]}";
            if (!AssetDatabase.IsValidFolder(next))
            {
                AssetDatabase.CreateFolder(current, parts[i]);
            }
            current = next;
        }
    }

    // 在已生成列表里找一个名字包含关键字的 TMP_FontAsset
    private static TMP_FontAsset FindCreatedTmpFontAssetContainsName(List<TMP_FontAsset> list, string nameContains)
    {
        if (list == null || list.Count == 0)
            return null;

        if (string.IsNullOrEmpty(nameContains))
            return null;

        // 不区分大小写匹配
        string key = nameContains.ToLowerInvariant();
        return list.FirstOrDefault(a => a != null && a.name.ToLowerInvariant().Contains(key));
    }
}
#endif
