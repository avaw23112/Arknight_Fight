# 多人联机、房间业务与实体状态同步

> 源码归档技术说明｜依据 MVC 分支原始提交 `8306708`。以下为现存代码的静态阅读说明；原工程场景和预制体缺失，未重新验证完整运行效果。

## 设计目标
基于 Mirror / KCP 接入网络传输，将连接生命周期、房间业务、角色状态及实体同步职责拆分。Mirror 与 KCP 提供基础网络能力，不属于本项目自行实现的传输协议。

## 模块关系
```mermaid
flowchart TD
  A[Mirror / KCP] --> B[连接管理]
  B --> C[房间业务]
  B --> D[网络消息]
  D --> E[角色状态]
  D --> F[实体同步]
  F --> G[组件快照与序列化]
```

## 关键实现
- NetConnectionService 管理网络启动、连接与停止命令，EnsureNetworkManager 中接入 KcpTransport；NetworkConnectionManager 继承 Mirror NetworkManager，处理客户端及服务端连接、断开与错误回调。
- RoomManager 管理房间上下文、成员缓存，注册加入、退出、角色变更、准备状态、聊天和房间同步等消息，提供成员变化事件。
- 角色状态管理器包含本地与网络状态切换处理入口。
- EntitySnapshotSerializer 提供带 SchemaVersion 的实体快照序列化及反序列化入口；快照含实体标识、位置、旋转、物理标记与组件快照。
- EnemyDirtyCollectSystem 对敌人相关状态及同步影子数据进行变化收集。

## 源码索引
- [NetConnectionService](../Arknight_Fight/Assets/src/Core/Net/NetConnectionService.cs)
- [NetworkConnectionManager](../Arknight_Fight/Assets/src/Core/Net/NetConnection/NetworkConnectionManager.cs)
- [RoomManager](../Arknight_Fight/Assets/src/Core/Net/Room/RoomManager.cs)
- [网络消息](../Arknight_Fight/Assets/src/Core/Net/Event/NetMessage)
- [CharacterStateManager](../Arknight_Fight/Assets/src/Core/Core/Character/Manager/CharacterStateManager.cs)
- [实体快照](../Arknight_Fight/Assets/src/Core/Core/Entity/Net/EntitySnapshotSerializer.cs) / [组件快照登记](../Arknight_Fight/Assets/src/Core/Core/Entity/Net/ComponentSnapshotRegistry.cs)
- [EnemySyncSystems](../Arknight_Fight/Assets/src/Core/Core/Entity/System/EnemySyncSystems.cs)

## 验证边界
仓库包含上述网络业务及序列化实现，但未恢复多人场景进行端到端联机测试。不声明延迟补偿、预测回滚、断线恢复或并发容量已经验证。历史 [network-roadmap.md](../Arknight_Fight/docs/network-roadmap.md) 是阶段规划，不作为已实现成果证明。

[返回项目总览](../README.md)
