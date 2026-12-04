# 角色控制、动画与物理（3C）

> 源码归档技术说明｜依据 MVC 分支原始提交 `8306708`。以下为现存代码的静态阅读说明；原工程场景和预制体缺失，未重新验证完整运行效果。

## 设计目标
将玩家输入、角色状态、运动计算、相机与动画表现分离，支持近战动作游戏中的移动、转向与视角控制。

## 模块与职责
| 模块 | 职责 |
| --- | --- |
| [InputSystem](../Arknight_Fight/Assets/src/Core/Interactive/InputSystem) | 玩家与 UI 输入入口 |
| [CharacterStateManager](../Arknight_Fight/Assets/src/Core/Core/Character/Manager/CharacterStateManager.cs) | 角色及装备状态切换、本地与网络状态消息处理 |
| [BaseMotion](../Arknight_Fight/Assets/src/Core/Core/Character/StateMachine/BaseMotion) | 移动、蹲伏、跳跃、闪避等状态基类 |
| [Physics](../Arknight_Fight/Assets/src/Core/Core/Physics) | 重力、接触检测、速度和位置积分、坡面与台阶约束 |
| [Camera](../Arknight_Fight/Assets/src/Core/Graph/Camera) | 相机管理与事件 |
| [Animation](../Arknight_Fight/Assets/src/Core/Graph/Animation) | 动画资源、运行时及动画任务 |
| [FootLockSolver](../Arknight_Fight/Assets/src/Core/Graph/Mono/IK/FootLockSolver.cs) | 足部锁定、骨盆补偿及 IK 权重相关处理 |

## 核心流程（按模块职责概括）
```mermaid
flowchart LR
  A[玩家输入] --> B[角色状态机]
  B --> C[运动意图]
  C --> D[ECS 物理系统]
  D --> E[位置与表现同步]
  B --> F[动画状态]
  F --> G[Foot Lock IK]
  H[相机控制] --> E
```
该图为职责关系示意，不表示所有系统在每帧中的严格调用顺序。

## 关键实现
- 角色与装备状态由不同的状态切换入口管理。CharacterStateManager 还处理客户端及服务端相关状态消息。
- 角色物理通过 ECS 组件与独立系统组织；可从 PhysicsContactUpdateSystem、SurfaceConstraintSystem、StepConstraintSystem 与积分系统追踪接触、运动和约束处理。
- FootLockSolver 结合 Animator、FootProbe、RigBuilder 与骨盆约束，暴露锁定阈值、平滑时间及 IK 权重等参数，用于足部贴地和锁定表现。

## 阅读路径
1. 从 [CharacterStateManager](../Arknight_Fight/Assets/src/Core/Core/Character/Manager/CharacterStateManager.cs) 阅读状态切换。
2. 查看 [Physics 系统目录](../Arknight_Fight/Assets/src/Core/Core/Physics/System) 与 [物理探测器](../Arknight_Fight/Assets/src/Core/Core/Physics/PhysicsContactSampler.cs)。
3. 查看 [AnimationRuntime](../Arknight_Fight/Assets/src/Core/Graph/Animation/Runtime/AnimationRuntime.cs) 和 [FootLockSolver](../Arknight_Fight/Assets/src/Core/Graph/Mono/IK/FootLockSolver.cs)。
4. 原始历史记录：[第三人称摄像机本地端完成](https://github.com/avaw23112/Arknight_Fight/commit/70fe565aadb981df5fd33dbb17e548f65e562ebb)、[FootLock 已经完成](https://github.com/avaw23112/Arknight_Fight/commit/257efa8e61e18b1de70813c7b6ef13f277adef02)、[物理与角色武器状态流程](https://github.com/avaw23112/Arknight_Fight/commit/533d75e9dd5807e19266538d2e74108bccbc0fab)。

## 验证边界
代码与提交记录支撑上述模块的开发经历；无现存演示场景可确认动作手感、脚底滑动改善幅度或所有地形适配效果。

[返回项目总览](../README.md)
