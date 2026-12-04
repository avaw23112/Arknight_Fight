# Arknight_Fight · Unity 动作战斗与游戏开发框架

独立开发的动作战斗与多人联机技术原型，围绕角色控制（3C）、近战状态机、敌人 AI、游戏运行时架构、编辑器工具及网络同步开展开发。

| 项目信息 | 说明 |
| --- | --- |
| 开发周期 | 2026.01—2026.03（个人项目记录） |
| 开发方式 | 独立开发 |
| 引擎 / 语言 | Unity 2022.3.55f1c1 / C# |
| 技术栈 | Arch ECS、Mirror / KCP、Input System、Cinemachine、HybridCLR、Addressables |
| 仓库状态 | 历史源码归档，当前不提供可运行构建 |
| 阅读基线 | MVC 分支原始提交 [8306708](https://github.com/avaw23112/Arknight_Fight/commit/8306708ed263c69b64215ad444cc90a9e335b37b) |

## 核心技术成果与源码索引

| 方向 | 现存实现 | 技术文档 |
| --- | --- | --- |
| 角色控制（3C） | 输入、相机、运动状态机、ECS 角色物理、动画及 Foot Lock IK | [3C 与物理](docs/01-CharacterController.md) |
| 动作战斗 | 攻击窗口、准备与格挡状态机、装备、Buff、Actor 命令管线探索 | [动作战斗](docs/02-CombatSystem.md) |
| 敌人 AI | 目标感知与评分、Flow Field 构建/复用、空间哈希与动态避障 | [敌人 AI](docs/03-EnemyAI.md) |
| 运行时架构 | Arch ECS 扩展、系统注册/排序/调度、DI、事件总线与对象池 | [运行时框架](docs/04-RuntimeFramework.md) |
| 工程化 | Project Settings、编译管线、热重载、csproj 补丁、HybridCLR 与 Addressables 集成 | [构建工具链](docs/05-BuildPipeline.md) |
| 地图编辑 | 模块编辑、地图 Bundle Prefab 导出、网格处理与导航数据烘焙 | [地图编辑器](docs/06-MapEditor.md) |
| 网络同步 | Mirror/KCP 接入、房间成员及准备状态、角色状态消息、实体快照 | [多人联机](docs/07-NetworkSync.md) |

每篇技术文档均包含设计目标、模块职责、核心流程、可点击的源码索引及当前验证边界。

## 架构概览

```mermaid
flowchart TD
  A[游戏业务] --> B[角色 / 战斗 / 敌人 / 地图]
  A --> C[相机 / 动画 / 输入 / 网络]
  B --> D[ArchFramework Runtime]
  C --> D
  D --> E[Arch ECS / DI / EventBus]
  F[Unity Runtime Adapter] --> D
  G[Editor 工具链] --> F
```

该图概括源码模块的职责，不表示精确的程序集依赖图。

## 目录导览

| 目录 | 职责 |
| --- | --- |
| [Assets/ArchFramework/Runtime](Arknight_Fight/Assets/ArchFramework/Runtime) | 通用运行时基础设施 |
| [Assets/ArchFramework/Unity](Arknight_Fight/Assets/ArchFramework/Unity) | Unity 适配与编辑器工具链 |
| [Assets/src/Core/Core](Arknight_Fight/Assets/src/Core/Core) | 角色、战斗、实体、物理、地图 |
| [Assets/src/Core/Graph](Arknight_Fight/Assets/src/Core/Graph) | 相机与动画表现 |
| [Assets/src/Core/Interactive](Arknight_Fight/Assets/src/Core/Interactive) | 输入与交互 |
| [Assets/src/Core/Net](Arknight_Fight/Assets/src/Core/Net) | 网络连接、房间与消息 |
| [Assets/src/Editor](Arknight_Fight/Assets/src/Editor) | 地图等业务编辑工具 |
| [DataTables](DataTables) / [Tools](Tools) | 配置与配套工具 |
| [历史设计文档](Arknight_Fight/Project) | 开发期间的设计记录，含规划与重构方案 |

## 开发记录

以下链接为项目开发期间留下的原始提交，不是事后补写的开发历史。

| 阶段 | 原始记录 |
| --- | --- |
| 2 月中旬 | [UI 流程](https://github.com/avaw23112/Arknight_Fight/commit/8008c08bfe797ddbac5ee3d62941b33a53091f21) |
| 2 月下旬 | [第三人称摄像机](https://github.com/avaw23112/Arknight_Fight/commit/70fe565aadb981df5fd33dbb17e548f65e562ebb)、[ViewState 联网同步](https://github.com/avaw23112/Arknight_Fight/commit/8df1bfee16855a30e42c0a7cd3274c56713730af)、[动画系统](https://github.com/avaw23112/Arknight_Fight/commit/0969adf644d182a85c0f00a062de745b2383fe47)、[Foot Lock](https://github.com/avaw23112/Arknight_Fight/commit/257efa8e61e18b1de70813c7b6ef13f277adef02) |
| 3 月上旬 | [角色物理与武器状态](https://github.com/avaw23112/Arknight_Fight/commit/533d75e9dd5807e19266538d2e74108bccbc0fab)、[地图工具](https://github.com/avaw23112/Arknight_Fight/commit/66c98bed583dc453033b1cf12eadc5133ee9f7af) |
| 3 月中旬 | Actor、命令管线、Buff 与 MVC 重构（见 [MVC 提交历史](https://github.com/avaw23112/Arknight_Fight/commits/MVC/)） |

## 项目归档说明

原本地工程资源丢失，现存两个源码分支均未保留完整 Unity 场景（.unity）和预制体（.prefab）。仓库仍保留业务源码、运行时框架、编辑器工具、部分工程配置及 Git 开发历史。现阶段以源码审阅为主，不提供完整游戏构建、演示视频或未经验证的性能数据。

本页及 docs/ 为后续整理的技术作品集，原始设计文档与历史提交保持不变。MVC 是较新的源码分支；本文档不声称所有原型功能均已端到端运行验证。
