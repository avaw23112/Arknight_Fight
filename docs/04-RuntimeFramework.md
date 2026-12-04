# ArchFramework 运行时架构

> 源码归档技术说明｜依据 MVC 分支原始提交 `8306708`。以下为现存代码的静态阅读说明；原工程场景和预制体缺失，未重新验证完整运行效果。

## 设计目标
将游戏业务与通用运行时能力分离，并通过 Unity 适配层连接引擎生命周期、资源和程序集加载能力。框架以第三方 Arch ECS 为基础，项目代码负责其扩展和业务组织，并非自行实现整个 ECS 库。

## 分层结构
```mermaid
flowchart TD
  A[游戏业务 Assets/src] --> B[ArchFramework Runtime]
  C[Unity Adapter] --> B
  D[Unity Editor 工具] --> C
  B --> E[Arch ECS]
  B --> F[DI / EventBus / Resource / Pool]
```

| 模块 | 职责 |
| --- | --- |
| [Attributes](../Arknight_Fight/Assets/ArchFramework/Runtime/Attributes) | 特性收集及系统注册处理 |
| [ECS](../Arknight_Fight/Assets/ArchFramework/Runtime/ECS) | 系统生命周期、排序、调度和 ECS 扩展 |
| [DI](../Arknight_Fight/Assets/ArchFramework/Runtime/DI) | 服务描述、注册与解析 |
| [EventBus](../Arknight_Fight/Assets/ArchFramework/Runtime/EventBus) | 结构体泛型事件订阅、取消及发布 |
| [Assembly](../Arknight_Fight/Assets/ArchFramework/Runtime/Assembly) | 程序集加载抽象 |
| [Pool](../Arknight_Fight/Assets/ArchFramework/Runtime/Tools/Pool) | 集合复用等基础工具 |
| [Unity Runtime](../Arknight_Fight/Assets/ArchFramework/Unity/Runtime) | Unity 资源、程序集、PlayerLoop 等适配 |

## 核心实现
- 通过 SystemAttributeSystem 等特性处理器组织系统注册，排序与调度分别设置接口及实现。
- DefaultSystemScheduler 提供更新、固定更新及 LateUpdate 调度入口；UnityPlayerLoopScheduler 提供 Unity 侧适配。
- EventBus 按泛型事件类型维护订阅处理器，提供 Subscribe、Unsubscribe、Publish 等接口。
- GameRoot 与 UnityAssemblyLoader 组织 Unity 运行环境与加载入口。

## 阅读索引
[SystemAttributeSystem](../Arknight_Fight/Assets/ArchFramework/Runtime/Attributes/AttributeSystem/SystemAttributeSystem.cs) · [DefaultSystemScheduler](../Arknight_Fight/Assets/ArchFramework/Runtime/ECS/SystemScheduler/DefaultSystemScheduler.cs) · [EventBus](../Arknight_Fight/Assets/ArchFramework/Runtime/EventBus/EventBus/EventBus.cs) · [UnityPlayerLoopScheduler](../Arknight_Fight/Assets/ArchFramework/Unity/Runtime/UnityAdapter/UnitySystemScheduler/UnityPlayerLoopScheduler.cs) · [GameRoot](../Arknight_Fight/Assets/ArchFramework/Unity/Runtime/GameRoot/GameRoot.cs)

## 验证边界
此文档说明历史框架的代码组织与接口，不将后续独立项目 LayerBase 的性能测试或功能归入本项目。跨 AOT/热更新程序集的完整运行及事件通信效果未复测。

[返回项目总览](../README.md)
