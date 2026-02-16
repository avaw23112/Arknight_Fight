using Arch.Tools;
using HybridCLR.Editor;
using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Arch.Compilation.Editor
{
	[GlobalPostBuildProcessor]
	internal class AutoCopyMetaDllProcessor : IGlobalPostProcessor, IPostBuildProcessorGUI
	{
		public string Name => "补充元数据dll导出器";
		public string Description => "用于自动拷贝补充元数据";

		public void OnGUI(SerializedObject config)
		{
		}

		public void Process(ArchBuildConfig cfg)
		{
			string metaDir = cfg.buildSetting.MetaDllPath;

			string basePath = Path.Combine(Application.dataPath, "..",
				SettingsUtil.AssembliesPostIl2CppStripDir,
				EditorUserBuildSettings.activeBuildTarget.ToString());

			foreach (string szMetaDllName in SettingsUtil.AOTAssemblyNames)
			{
				Debug.Log($"pre Copy Meta Dll: {szMetaDllName}");
				string path = Path.Combine(basePath, $"{szMetaDllName}.dll");
				if (File.Exists(path))
				{
					Debug.Log($"Copy Meta Dll: {szMetaDllName}");
					Builder.CopyCompiledDll(path, metaDir, ".bytes");
				}
				else
				{
					Debug.LogWarning($"Copy Meta Dll: {szMetaDllName} Failed");
				}
			}
			AssetDatabase.Refresh();
		}
	}
}