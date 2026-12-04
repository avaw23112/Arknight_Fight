# ECS 敌人感知、群体导航与避障

> 源码归档技术说明｜依据 MVC 分支原始提交 `8306708`。以下为现存代码的静态阅读说明；原工程场景和预制体缺失，未重新验证完整运行效果。

## 设计目标
用独立 ECS 系统组织敌人目标感知、选择、导航与移动修正，使群体共享导航数据，而非为每个敌人独立维护完整寻路结果。

## 目标决策
```mermaid
flowchart LR
  A[候选目标感知] --> B[目标评分]
  B --> C[提交目标]
  C --> D[目标丢失处理]
  D --> A
```
EnemyTargetSystems 中包含 EnemyTargetSenseBroadphaseSystem、EnemyTargetScoreSystem、EnemyTargetCommitSystem 与 EnemyTargetLostSystem。感知阶段含 Physics.Linecast 视线检测，目标切换逻辑包含冷却控制。

## 导航与避障
```mermaid
flowchart LR
  A[导航请求] --> B[Flow Field 构建或复用]
  B --> C[方向采样]
  C --> D[移动意图]
  E[邻居粗筛] --> F[避障求解]
  D --> G[运动修正]
  F --> G
```
EnemyNavigationSystems 将导航请求解析、流场构建或复用、方向采样、移动意图和避障拆为独立系统。EnemyRuntimeCaches 包含空间哈希桶、AABB 邻居查询以及按 key/id 管理的流场缓存。共享流场与空间粗筛是降低重复计算的设计手段，本仓库未提供其性能测量结果。

## 源码索引
- [EnemyAIComponents](../Arknight_Fight/Assets/src/Core/Core/Entity/Component/EnemyAIComponents.cs)：组件定义及运行数据。
- [EnemyTargetSystems](../Arknight_Fight/Assets/src/Core/Core/Entity/System/EnemyTargetSystems.cs)：目标决策。
- [EnemyNavigationSystems](../Arknight_Fight/Assets/src/Core/Core/Entity/System/EnemyNavigationSystems.cs)：导航、移动意图与避障。
- [EnemyRuntimeCaches](../Arknight_Fight/Assets/src/Core/Core/Entity/System/EnemyRuntimeCaches.cs)：空间哈希与流场复用。
- [EnemySyncSystems](../Arknight_Fight/Assets/src/Core/Core/Entity/System/EnemySyncSystems.cs)：敌人状态变化收集。
- [地图烘焙工具](../Arknight_Fight/Assets/src/Editor/Map/MapEditorWindow.Bundle.cs)：地图导航数据来源相关工具。

## 验证边界
代码可证明目标选择、流场导航和动态避障的实现路径；不宣称已达到特定敌人数、帧率、内存开销或避障稳定性指标。

[返回项目总览](../README.md)
