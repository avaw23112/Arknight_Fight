# 动作战斗状态机与命令管线

> 源码归档技术说明｜依据 MVC 分支原始提交 `8306708`。以下为现存代码的静态阅读说明；原工程场景和预制体缺失，未重新验证完整运行效果。

## 设计目标
将输入意图、武器动作、动画时序和攻击处理拆分，避免将战斗逻辑集中于单个动画回调或角色脚本。

## 核心模块
| 模块 | 职责 |
| --- | --- |
| [CombatIntentReader](../Arknight_Fight/Assets/src/Core/Core/Character/StateMachine/Combat/CombatIntentReader.cs) | 从武器输入事件读取战斗意图 |
| [CombatAttackStateMachineBase](../Arknight_Fight/Assets/src/Core/Core/Character/StateMachine/Combat/CombatAttackStateMachineBase.cs) | 攻击进入、更新、攻击窗口、结束和退出 |
| [CombatPrepareStateMachineBase](../Arknight_Fight/Assets/src/Core/Core/Character/StateMachine/Combat/CombatPrepareStateMachineBase.cs) | 准备动作状态基类 |
| [CombatBlockStateMachineBase](../Arknight_Fight/Assets/src/Core/Core/Character/StateMachine/Combat/CombatBlockStateMachineBase.cs) | 格挡开始、持续、释放与结束 |
| [Equip](../Arknight_Fight/Assets/src/Core/Core/Character/Equip) | 装备状态及控制 |
| [Actor](../Arknight_Fight/Assets/src/Core/Core/Actor) | 后续版本的攻击命令、分发与管线组织 |
| [StatModifier](../Arknight_Fight/Assets/src/Core/Core/Character/StatModifier) | 属性修改机制 |

## 核心流程
```mermaid
flowchart LR
  A[武器输入] --> B[战斗意图]
  B --> C[战斗状态机]
  C --> D[动画归一化时间]
  D --> E[攻击窗口判断]
  E --> F[攻击处理入口]
  C --> G[状态结束或切换]
```
攻击状态机包含 OnEnter_Local / OnUpdate_Local / OnExit_Local 以及对应网络状态入口。攻击窗口与动画归一化时间参与有效攻击阶段判断，具体攻击行为由派生逻辑实现。

## 架构演进
MVC 分支增加 ActorAttackPayload、ActorAttackReplayPayload、CommendDispatcher 与 CommendPipeline 相关实现，探索将攻击命令与具体处理过程分离。角色目录另有 Buff、Skill 和 StatModifier 模块。
- [命令管线源码](../Arknight_Fight/Assets/src/Core/Core/Actor/CommendPipeline)
- [原始管线化战斗设计文档](../Arknight_Fight/Project/Combat/管线化战斗系统.md)
- [命令管线初版及后续记录](https://github.com/avaw23112/Arknight_Fight/commits/MVC/)

## 验证边界
当前可审阅攻击、准备、格挡、装备与命令处理相关代码；不能据此断言轻重击所有连段、反击、命中效果或联机战斗已完成端到端验证。原始设计文档中提出的设想与实际代码应分别阅读。

[返回项目总览](../README.md)
