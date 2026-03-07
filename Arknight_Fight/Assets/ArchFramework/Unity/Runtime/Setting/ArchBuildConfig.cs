using Arch.Runtime;
using Arch.Tools;
using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace Arch
{
	[Serializable]
	public class IsolatedAssembly
	{
		public string assemblyName = "Hotfix";
		public string outputDir = "";
		public List<string> sourceDirs = new();
		public List<string> additionalDefines = new();
		public List<string> additionalReferences = new();
		public bool useEngineModules = true;
		public bool editorAssembly = false;
	}

	[Serializable]
	public class FullLinkAssembly
	{
		public string assemblyName = "Game.FullLink";
		public string outputDir = "";
		public List<string> sourceDirs = new();
		public List<string> additionalDefines = new();
		public List<string> additionalReferences = new();
		public bool useEngineModules = true;
		public bool editorAssembly = false;
	}

	[Serializable]
	public class BuildSetting
	{
		[Header("Metadata Dll Path")]
		public string MetaDllPath = "";

		[Header("Hotfix Dll Path")]
		public string HotFixDllPath = "";

		[Header("Assembly Build Mode")]
		public AssemblyBuildMode buildMode = AssemblyBuildMode.Isolated;

		[Header("Hot Reload Assemblies (ordered)")]
		public List<string> hotReloadAssemblies = new();

		[Header("Isolated Build Items")]
		public List<IsolatedAssembly> isolated = new();

		[Header("Full Link Build Item")]
		public FullLinkAssembly fullLink = new FullLinkAssembly();

		public enum AssemblyBuildMode
		{
			Isolated,
			FullLink
		}
	}

	[Serializable]
	public class CompilePipeLineSetting
	{
		[Header("Pre Build Processors")]
		public List<string> preBuildProcessors = new();

		[Header("Unit Post Build Processors")]
		public List<string> postProcessors = new();

		[Header("Global Post Build Processors")]
		public List<string> globalPostProcessors = new();

		[Header("Post Export Directory")]
		public string postExportDir = "Assets/BuildOutput";

		[Header("Post Export Suffix")]
		public string postExportSuffix = "hotfix";

		[Header("Weaver Paths")]
		public List<string> weaverPaths = new();
	}

	[Serializable]
	public class SystemCollectionEntry
	{
		public string id = Guid.NewGuid().ToString("N");
		public string name = "New Collection";
		public List<string> systems = new();
	}

	[Serializable]
	public class SystemOrderItem
	{
		public bool isCollection;
		public string value = "";
	}

	[Serializable]
	public class SystemGroupLayout
	{
		public List<SystemCollectionEntry> collections = new();
		public List<SystemOrderItem> topLevelItems = new();
	}

	[Serializable]
	public class SystemBuildSetting
	{
		[Header("PureAwake Systems")]
		public List<string> pureAwakeSystems = new();
		public SystemGroupLayout pureAwakeLayout = new();

		[Header("ReactiveAwake Systems")]
		public List<string> reactiveAwakeSystems = new();
		public SystemGroupLayout reactiveAwakeLayout = new();

		[Header("Update Systems")]
		public List<string> updateSystems = new();
		public SystemGroupLayout updateLayout = new();

		[Header("FixedUpdate Systems")]
		public List<string> fixedUpdateSystems = new();
		public SystemGroupLayout fixedUpdateLayout = new();

		[Header("LateUpdate Systems")]
		public List<string> lateUpdateSystems = new();
		public SystemGroupLayout lateUpdateLayout = new();

		[Header("PureDestroy Systems")]
		public List<string> pureDestroySystems = new();
		public SystemGroupLayout pureDestroyLayout = new();

		[Header("ReactiveDestroy Systems")]
		public List<string> reactiveDestroySystems = new();
		public SystemGroupLayout reactiveDestroyLayout = new();
	}

	/// <summary>
	/// Unified build config.
	/// </summary>
	[CreateAssetMenu(fileName = "ArchBuildConfig", menuName = "Arch/ArchBuildConfig")]
	public class ArchBuildConfig : ScriptableObject
	{
		[Header("Compile Pipeline Setting")]
		public CompilePipeLineSetting compilePipeLineSetting = new CompilePipeLineSetting();

		[Header("Build Setting")]
		public BuildSetting buildSetting = new BuildSetting();

		[Header("System Build Setting")]
		public SystemBuildSetting systemBuildSetting = new SystemBuildSetting();

		public static ArchBuildConfig LoadOrCreate()
		{
			AsyncOperationHandle<ArchBuildConfig> handle = default;
			ArchBuildConfig cfg = null;

#if UNITY_EDITOR
			if (!File.Exists(GameRoot.Setting.ArchSettingPath))
			{
				Directory.CreateDirectory(GameRoot.Setting.SettingPath);
				cfg = ScriptableObject.CreateInstance<ArchBuildConfig>();
				AssetDatabase.CreateAsset(cfg, GameRoot.Setting.ArchSettingPath);
				AssetDatabase.SaveAssets();
				AssetDatabase.Refresh();
			}
			else
			{
				cfg = AssetDatabase.LoadAssetAtPath<ArchBuildConfig>(GameRoot.Setting.ArchSettingPath);
			}
			return cfg;
#endif
			try
			{
				handle = Addressables.LoadAssetAsync<ArchBuildConfig>(GameRoot.Setting.ArchSettingPath);
				handle.WaitForCompletion();
				if (handle.Status == AsyncOperationStatus.Failed)
				{
					ArchLog.LogError("Load archBuildConfig failed!");
					return null;
				}

				cfg = handle.Result;
				// Guard against address found but cast failed.
				if (cfg == null)
				{
					ArchLog.LogError("Load archBuildConfig failed!");
					return null;
				}

				return cfg;
			}
			catch
			{
				ArchLog.LogError("Load archBuildConfig failed!");
				throw;
			}
		}
	}
}
