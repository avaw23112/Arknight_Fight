# 模块化地图编辑器与导航数据烘焙

> 源码归档技术说明｜依据 MVC 分支原始提交 `8306708`。以下为现存代码的静态阅读说明；原工程场景和预制体缺失，未重新验证完整运行效果。

## 设计目标
面向模块化关卡制作，将地图编辑、地图资源导出、碰撞数据处理与导航数据烘焙组织在同一工具中。

## 结构与流程
```mermaid
flowchart LR
  A[地图模块] --> B[编辑与预览]
  B --> C[Bundle 构建]
  C --> D[Prefab 导出]
  C --> E[网格与导航数据处理]
  E --> F[Flow Field 烘焙数据]
  F --> G[地图数据导出]
```
MapEditorWindow 使用 partial class 将场景编辑、预览、选择辅助及 Bundle 构建拆分。地图模块类型包括地面、墙体、楼梯和斜坡。

## 关键实现
- Bundle 代码包含地面网格单元范围、墙体合并分组等数据组织逻辑，用于构建地图产物。
- BuildFlowFieldBakeData 根据源地图模块、单元尺寸和烘焙版本生成导航烘焙数据。
- 通过 MapBundleRoot.SetFlowField 写入流场数据，PrefabUtility.SaveAsPrefabAsset 保存地图 Bundle Prefab；ExportBundleJson 组织地图元数据、模块记录与导航数据导出。
- 敌人侧 EnemyFlowFieldRuntime 可作为继续追踪流场运行时消费逻辑的入口。

## 源码索引
- [MapEditorWindow](../Arknight_Fight/Assets/src/Editor/Map/MapEditorWindow.cs)：工具入口。
- [Scene](../Arknight_Fight/Assets/src/Editor/Map/MapEditorWindow.Scene.cs) / [Preview](../Arknight_Fight/Assets/src/Editor/Map/MapEditorWindow.Preview.cs)：场景编辑与预览。
- [Bundle](../Arknight_Fight/Assets/src/Editor/Map/MapEditorWindow.Bundle.cs)：地图构建、导出及烘焙。
- [Map](../Arknight_Fight/Assets/src/Core/Core/Map)：模块与地图根节点定义。
- [EnemyRuntimeCaches](../Arknight_Fight/Assets/src/Core/Core/Entity/System/EnemyRuntimeCaches.cs)：导航运行时缓存。
- [原始地图工具提交](https://github.com/avaw23112/Arknight_Fight/commit/66c98bed583dc453033b1cf12eadc5133ee9f7af)。

## 验证边界
现存仓库不含原始场景或地图 Prefab，因此不能展示工具界面实录、导出产物或实际 Draw Call / 碰撞网格优化数据。

[返回项目总览](../README.md)
