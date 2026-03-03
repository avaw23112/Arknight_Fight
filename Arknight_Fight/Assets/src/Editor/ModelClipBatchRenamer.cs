#if UNITY_EDITOR

using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Editor
{
    class ModelClipBatchRenamer
    {
        // MenuItem：把一个静态方法挂到 Unity 顶部菜单上
        // - 路径 "Tools/Animation/..." 决定菜单层级
        // - priority 用来控制菜单排序（数值越小越靠前）
        [MenuItem("Tools/Animation/Rename Model Clips As {File}_{Index}", priority = 1200)]
        private static void RenameSelectedModelClips()
        {
            // CollectModelAssetPathsFromSelection：
            // - 收集“Project 视图里选中的资源”，并支持“选中的是文件夹”的情况（会递归找该文件夹下所有模型资源）。
            HashSet<string> modelPaths = CollectModelAssetPathsFromSelection();

            if (modelPaths.Count == 0)
            {
                Debug.LogWarning("[ModelClipBatchRenamer] 未找到可处理的模型资源（请在 Project 里选中 FBX/模型文件或文件夹）。");
                return;
            }

            int processedModelCount = 0;   // 统计：实际处理了多少个模型文件
            int renamedClipCount   = 0;   // 统计：总共改了多少个动画片段名

            // AssetDatabase.StartAssetEditing/StopAssetEditing：
            // - AssetDatabase：Unity 编辑器里管理“资源导入/刷新/保存”的系统（类似“项目资源数据库”）。
            // - StartAssetEditing：把一堆导入操作“批处理”，减少频繁刷新带来的卡顿。
            AssetDatabase.StartAssetEditing();
            try
            {
                foreach (string path in modelPaths)
                {
                    // AssetImporter.GetAtPath：
                    // - AssetImporter：资源导入器基类（不同类型资源有不同 importer）。
                    // - ModelImporter：专门处理模型文件（FBX 等）的导入器，可读写导入设置（包括动画切片信息）。
                    ModelImporter importer = AssetImporter.GetAtPath(path) as ModelImporter;
                    if (importer == null)
                        continue; // 不是模型导入器就跳过（例如纹理、材质、脚本等）

                    string fileNameNoExt = Path.GetFileNameWithoutExtension(path);

                    // RenameClipsForModel：
                    // - 核心逻辑：把该模型文件内所有导入的动画片段（AnimationClip）按 {文件名}_{序号} 重命名
                    // - 返回本次实际重命名的 clip 数量（用于统计）
                    int renamedInThisModel = RenameClipsForModel(importer, fileNameNoExt);

                    if (renamedInThisModel > 0)
                    {
                        processedModelCount++;
                        renamedClipCount += renamedInThisModel;

                        // SaveAndReimport：
                        // - Save：保存导入设置到 .meta（元文件：Unity 用来记录资源导入配置/依赖/子资源信息的文件）
                        // - Reimport：重新导入该资源，让新的 clip 名字真正生成到子资源（sub-asset）上
                        //   子资源（sub-asset）解释：一个主资源文件（比如 FBX）内部可以包含多个“子资源”
                        //   例如：多个 AnimationClip、Mesh、Material 等，它们在 Project 里会折叠显示在主资源下面。
                        importer.SaveAndReimport();
                    }
                }
            }
            finally
            {
                AssetDatabase.StopAssetEditing();
            }

            // SaveAssets/Refresh：
            // - SaveAssets：把所有标记为“脏”的资源更改写盘
            // - Refresh：让 Project 视图刷新显示（通常 SaveAndReimport 已触发导入，但做一次刷新更稳）
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log($"[ModelClipBatchRenamer] 完成：处理模型文件 {processedModelCount} 个，重命名动画片段 {renamedClipCount} 个。");
        }

        // 这是 MenuItem 的“校验函数”（Validate）：
        // - 名字无所谓，但必须和上面 MenuItem 的路径一致，且多一个参数 true
        // - 返回 true：菜单可点击；返回 false：菜单置灰不可点
        [MenuItem("Tools/Animation/Rename Model Clips As {File}_{Index}", validate = true)]
        private static bool RenameSelectedModelClips_Validate()
        {
            // 只要选区里能找到至少 1 个模型资源，就让菜单可用
            HashSet<string> modelPaths = CollectModelAssetPathsFromSelection();
            return modelPaths.Count > 0;
        }

        private static HashSet<string> CollectModelAssetPathsFromSelection()
        {
            // HashSet：集合，自动去重（同一路径不会重复处理）
            HashSet<string> result = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            // Selection.objects：
            // - Selection：Unity 编辑器里“当前选中对象”的入口
            // - objects：选中对象数组（可能是文件、文件夹，也可能是场景物体）
            foreach (UnityEngine.Object obj in Selection.objects)
            {
                // AssetDatabase.GetAssetPath：
                // - 如果 obj 是 Project 资源，会返回 "Assets/xxx"
                // - 如果 obj 是 Scene 里的物体，通常会返回空字符串
                string path = AssetDatabase.GetAssetPath(obj);
                if (string.IsNullOrEmpty(path))
                    continue;

                if (AssetDatabase.IsValidFolder(path))
                {
                    // FindAssets("t:Model", folders)：
                    // - t:Model 表示查找“模型类型”的资源（包含 FBX、OBJ 等导入为模型的资源）
                    // - 返回的是 GUID（全局唯一标识），需要再转换成路径
                    string[] guids = AssetDatabase.FindAssets("t:Model", new[] { path });
                    foreach (string guid in guids)
                    {
                        string modelPath = AssetDatabase.GUIDToAssetPath(guid);
                        if (!string.IsNullOrEmpty(modelPath))
                            result.Add(modelPath);
                    }
                }
                else
                {
                    // 直接是某个资源文件
                    result.Add(path);
                }
            }

            return result;
        }

        private static int RenameClipsForModel(ModelImporter importer, string baseName)
        {
            // 参数说明：
            // - importer：该模型文件对应的 ModelImporter（用它读/写动画切片信息）
            // - baseName：模型文件名（不含扩展名），用于拼接新 clip 名字：{baseName}_{index}

            // ModelImporter.clipAnimations：
            // - clipAnimations：你手动在 Inspector 的 “Animation” 页签里切出来的片段配置
            // - 注意：Unity 文档提到，第一次导入时 clipAnimations 可能是空数组
            //   这时可以用 defaultClipAnimations 作为“默认生成出来的切片列表”来初始化。 :contentReference[oaicite:0]{index=0}
            ModelImporterClipAnimation[] clips = importer.clipAnimations;

            if (clips == null || clips.Length == 0)
            {
                // defaultClipAnimations：
                // - Unity 根据模型里的 Take/动作信息自动推导出来的默认片段列表
                // - 我们用它作为“当前真实存在的片段清单”，避免 clipAnimations 为空时无法改名。 :contentReference[oaicite:1]{index=1}
                clips = importer.defaultClipAnimations;
            }

            if (clips == null || clips.Length == 0)
                return 0; // 该模型没有任何可导入的动画片段

            int renamedCount = 0;

            // 片段序号从 1 开始：
            // - 你需求里的“片段数”更像“第几个片段/序号”
            // - 这样如果该文件下有 N 段动画，最终名字就是：File_1 ... File_N
            for (int i = 0; i < clips.Length; i++)
            {
                string newClipName = $"{baseName}_{i + 1}";

                // ModelImporterClipAnimation.name：
                // - 这是 Unity 生成出来的 AnimationClip（子资源）的显示名字
                // - 修改它，然后把数组写回 importer.clipAnimations，再 reimport，就会应用到子资源上
                if (!string.Equals(clips[i].name, newClipName, StringComparison.Ordinal))
                {
                    clips[i].name = newClipName;
                    renamedCount++;
                }
            }

            if (renamedCount > 0)
            {
                // 把修改后的 clips 写回 clipAnimations：
                // - 这一步很关键：只有写回 importer.clipAnimations，Unity 才知道你要用这套切片配置
                importer.clipAnimations = clips;
            }

            return renamedCount;
        }    
    }
    
}
#endif
