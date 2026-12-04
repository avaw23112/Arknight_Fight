# Unity 编译管线与热更新工具链

> 源码归档技术说明｜依据 MVC 分支原始提交 `8306708`。以下为现存代码的静态阅读说明；原工程场景和预制体缺失，未重新验证完整运行效果。

## 设计目标
将程序集编译、资源打包与加载相关工作组织成可配置的编辑器流程，减少重复的手动操作。

## 管线
```mermaid
flowchart LR
  A[ArchBuildConfig] --> B[前置处理]
  B --> C[程序集构建]
  C --> D[单元后处理]
  D --> E[全局后处理]
  E --> F[DLL / 资源产物]
```
AssemblyBuilderPipeline 提供 BuildIsolated、BuildFullLink、BuildOne 等入口，并组织前置处理、单元后处理和全局后处理。上图概括职责，不代表所有构建配置均启用所有处理器。

## 主要模块
| 模块 | 职责 |
| --- | --- |
| [AssemblyBuilderPipeline](../Arknight_Fight/Assets/ArchFramework/Unity/Editor/Core/CompilePipeline/AssemblyBuilderPipeline.cs) | 构建入口与处理器执行 |
| [ProcessorRegistry](../Arknight_Fight/Assets/ArchFramework/Unity/Editor/Core/CompilePipeline/ProcessorRegistry) | 处理器注册 |
| [BuildPipelineVisualizerSection](../Arknight_Fight/Assets/ArchFramework/Unity/Editor/ViewProvider/ConfigSection/CompilePipeLineSection/BuildPipelineVisualizerSection.cs) | 编译管线可视化 |
| [ConfigSettingProvider](../Arknight_Fight/Assets/ArchFramework/Unity/Editor/ViewProvider/ConfigSettingsProvider/ConfigSettingProvider.cs) | Project Settings 配置入口 |
| [CsprojPatcher](../Arknight_Fight/Assets/ArchFramework/Unity/Editor/Core/CsprojPatcher.cs) | 工程文件补丁 |
| [HotReloader](../Arknight_Fight/Assets/ArchFramework/Unity/Editor/Core/HotReloader.cs) | 编辑器热重载 |
| [HybridCLRdllExporter](../Arknight_Fight/Assets/ArchFramework/Unity/Editor/Core/CompilePipeline/Processor/UnitProcessor/HybridCLRdllExporter.cs) | HybridCLR DLL 导出处理器 |
| [AutoBuildBundleProcessor](../Arknight_Fight/Assets/ArchFramework/Unity/Editor/Core/CompilePipeline/Processor/GlobalProcessor/AutoBuildBundleProcessor.cs) | Addressables 自动打包处理器 |
| [UnityAssemblyLoader](../Arknight_Fight/Assets/ArchFramework/Unity/Runtime/UnityAdapter/UnityAssemblyLoader/UnityAssemblyLoader.cs) | 程序集与 AOT 元数据加载 |

## 技术选型
HybridCLR 与 Addressables 负责第三方热更新和资源管理基础能力；本项目实现的是其集成、配置及构建流程组织。UnityAssemblyLoader 存在 Assembly.Load 与 HybridCLR.RuntimeApi.LoadMetadataForAOTAssembly 调用，Packages/manifest.json 保留对应依赖。

## 验证边界
源码保留构建与加载入口，但未重新构建 Player，也未验证热更新发布、版本回滚、资源更新或实际构建耗时改善。

[返回项目总览](../README.md)
