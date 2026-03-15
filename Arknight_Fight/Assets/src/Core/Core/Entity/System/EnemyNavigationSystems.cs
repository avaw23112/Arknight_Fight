using Arch;
using Arch.Core;
using Arch.Core.Extensions;
using Attributes;
using Core.Core.Entity.Enemy.Component;
using Core.Entity;
using Core.Graph.PhysicsWrapper;
using UnityEngine;
using UnityEngine.Scripting;

namespace Core.Core.Entity.Enemy.System
{
    /// <summary>
    /// 导航请求解析系统。
    /// 组件作用：
    /// - EnemyNavRequestComponent：接收业务层写入的导航命令。
    /// - EnemyNavRuntimeComponent：保存当前导航状态与目标。
    /// - EnemyTargetRuntimeComponent：在“跟随目标”时提供目标实体/最后已知位置。
    /// - PositionComponent：提供当前位置用于计算栅格坐标。
    /// - EnemyDirtyFlagsComponent：标记导航状态变更供网络同步。
    /// </summary>
    [System]
    [Preserve]
    public class EnemyNavRequestResolveSystem : UpdateSystem<EnemyNavRequestComponent, EnemyNavRuntimeComponent, EnemyTargetRuntimeComponent, PositionComponent, EnemyDirtyFlagsComponent>
    {
        private const float DefaultCellSize = 0.5f;

        protected override void Run(Arch.Core.Entity entity, ref EnemyNavRequestComponent request, ref EnemyNavRuntimeComponent nav, ref EnemyTargetRuntimeComponent targetRuntime, ref PositionComponent position, ref EnemyDirtyFlagsComponent dirty)
        {
            // 没有请求时不改写运行时导航状态。
            if (!request.HasRequest)
            {
                return;
            }

            CmdNav cmd = request.Command;
            request.HasRequest = false;

            // 先写入通用模式和状态，后续分命令类型细化目标。
            nav.MoveMode = cmd.MoveMode;
            nav.State = cmd.Type;

            // Stop 命令直接清空意图，保持当前位置为目标点。
            if (cmd.Type == EnemyNavCommandType.Stop)
            {
                nav.PreferredDir = Vector3.zero;
                nav.TargetEntity = Arch.Core.Entity.Null;
                nav.TargetPos = position.Value;
                dirty.Flags |= EnemyDirtyFlags.Navigation;
                return;
            }

            // StartToTarget：优先使用命令指定目标，否则使用锁敌系统给出的当前目标。
            if (cmd.Type == EnemyNavCommandType.StartToTarget)
            {
                nav.TargetEntity = cmd.TargetEntity != Arch.Core.Entity.Null ? cmd.TargetEntity : targetRuntime.CurrentTarget;
                if (nav.TargetEntity != Arch.Core.Entity.Null && world.IsAlive(nav.TargetEntity) && nav.TargetEntity.Has<PositionComponent>())
                {
                    nav.TargetPos = nav.TargetEntity.Get<PositionComponent>().Value;
                }
                else
                {
                    // 目标失效时回退到“最后已知目标位置”，避免导航状态突然失效。
                    nav.TargetEntity = Arch.Core.Entity.Null;
                    nav.TargetPos = targetRuntime.LastKnownTargetPos;
                }
            }
            else if (cmd.Type == EnemyNavCommandType.StartToPos)
            {
                // StartToPos：直接导航到指定世界坐标。
                nav.TargetEntity = Arch.Core.Entity.Null;
                nav.TargetPos = cmd.TargetPosition;
            }
            else if (cmd.Type == EnemyNavCommandType.SetMode)
            {
                // SetMode：只改移动模式，不改目标；若仍有目标实体则刷新一次目标位置。
                if (nav.TargetEntity != Arch.Core.Entity.Null && world.IsAlive(nav.TargetEntity) && nav.TargetEntity.Has<PositionComponent>())
                {
                    nav.TargetPos = nav.TargetEntity.Get<PositionComponent>().Value;
                }
            }

            // 请求解析完成后统一刷新当前/目标栅格坐标与重规划时间戳。
            float cellSize = EnemyFlowFieldRuntime.GetCellSizeOrDefault(DefaultCellSize);
            nav.CurrentCell = ToCell(position.Value, cellSize);
            nav.GoalCell = ToCell(nav.TargetPos, cellSize);
            nav.LastPathTick = (uint)Time.frameCount;
            dirty.Flags |= EnemyDirtyFlags.Navigation;
        }

        private static Vector2Int ToCell(in Vector3 pos, float cellSize)
        {
            return new Vector2Int(Mathf.FloorToInt(pos.x / cellSize), Mathf.FloorToInt(pos.z / cellSize));
        }
    }

    /// <summary>
    /// Flow Field 构建/复用系统。
    /// 组件作用：
    /// - EnemyNavRuntimeComponent：提供目标格子、上次规划时间、接收字段缓存ID与版本。
    /// - NavPolicyComponent：提供重规划频率（RepathTickInterval）。
    /// </summary>
    [System]
    
    [Preserve]
    public class EnemyFlowFieldBuildOrReuseSystem : UpdateSystem<EnemyNavRuntimeComponent, NavPolicyComponent>
    {
        protected override void Run(Arch.Core.Entity entity, ref EnemyNavRuntimeComponent nav, ref NavPolicyComponent policy)
        {
            // 无导航状态或显式停止时不构建路径场。
            if (nav.State == EnemyNavCommandType.None || nav.State == EnemyNavCommandType.Stop)
            {
                return;
            }

            uint now = (uint)Time.frameCount;
            if (now - nav.LastPathTick < policy.RepathTickInterval)
            {
                return;
            }

            // 复用同目标格子的 Flow Field，减少大规模实体重复构建成本。
            EnemyFlowFieldRuntime.BuildOrReuse(nav.GoalCell, nav.MoveMode, out int fieldId, out uint version);
            nav.FieldId = fieldId;
            nav.FieldVersion = version;
            nav.LastPathTick = now;
        }
    }

    /// <summary>
    /// Flow Field 采样系统。
    /// 组件作用：
    /// - EnemyNavRuntimeComponent：输入当前目标与模式，输出 PreferredDir 作为期望移动方向。
    /// - NavPolicyComponent：提供近距离直走阈值与保持距离阈值。
    /// - PositionComponent：提供当前位置用于方向计算。
    /// - EnemyTargetRuntimeComponent：兜底更新目标位置。
    /// </summary>
    [System]
    [Preserve]
    public class EnemyFlowFieldSampleSystem : UpdateSystem<EnemyNavRuntimeComponent, NavPolicyComponent, PositionComponent, EnemyTargetRuntimeComponent>
    {
        private const float DefaultCellSize = 0.5f;

        protected override void Run(Arch.Core.Entity entity, ref EnemyNavRuntimeComponent nav, ref NavPolicyComponent policy, ref PositionComponent position, ref EnemyTargetRuntimeComponent targetRuntime)
        {
            // 不处于有效导航状态时，输出零方向。
            if (nav.State == EnemyNavCommandType.None || nav.State == EnemyNavCommandType.Stop || nav.MoveMode == EnemyMoveMode.Stand)
            {
                nav.PreferredDir = Vector3.zero;
                return;
            }

            // 优先用导航目标实体位置刷新目标点，其次用锁敌目标位置兜底。
            float cellSize = EnemyFlowFieldRuntime.GetCellSizeOrDefault(DefaultCellSize);

            if (nav.TargetEntity != Arch.Core.Entity.Null && world.IsAlive(nav.TargetEntity) && nav.TargetEntity.Has<PositionComponent>())
            {
                nav.TargetPos = nav.TargetEntity.Get<PositionComponent>().Value;
                nav.GoalCell = ToCell(nav.TargetPos, cellSize);
            }
            else if (targetRuntime.CurrentTarget != Arch.Core.Entity.Null && world.IsAlive(targetRuntime.CurrentTarget) && targetRuntime.CurrentTarget.Has<PositionComponent>())
            {
                nav.TargetPos = targetRuntime.CurrentTarget.Get<PositionComponent>().Value;
                nav.GoalCell = ToCell(nav.TargetPos, cellSize);
            }

            Vector3 toTarget = nav.TargetPos - position.Value;
            toTarget.y = 0f;

            // KeepDistance 模式按距离区间决定前进/后退/停留。
            if (nav.MoveMode == EnemyMoveMode.KeepDistance)
            {
                float d = toTarget.magnitude;
                if (d > policy.KeepDistance + 0.5f)
                {
                    nav.PreferredDir = toTarget.normalized;
                }
                else if (d < Mathf.Max(0.1f, policy.KeepDistance - 0.5f))
                {
                    nav.PreferredDir = -toTarget.normalized;
                }
                else
                {
                    nav.PreferredDir = Vector3.zero;
                }
                return;
            }

            // 近距离直接朝目标走，减少栅格采样的抖动感。
            if (toTarget.sqrMagnitude <= policy.NearDirectDistance * policy.NearDirectDistance)
            {
                nav.PreferredDir = toTarget.sqrMagnitude > 1e-6f ? toTarget.normalized : Vector3.zero;
                return;
            }

            // 中远距离使用 Flow Field 采样方向。
            nav.PreferredDir = EnemyFlowFieldRuntime.SampleDirection(position.Value, nav.FieldId, nav.FieldVersion, nav.GoalCell, cellSize);
        }

        private static Vector2Int ToCell(in Vector3 pos, float cellSize)
        {
            return new Vector2Int(Mathf.FloorToInt(pos.x / cellSize), Mathf.FloorToInt(pos.z / cellSize));
        }
    }

    /// <summary>
    /// 导航意图输出系统。
    /// 组件作用：
    /// - EnemyNavRuntimeComponent：输入 PreferredDir。
    /// - NavTuningComponent：提供最大速度等调参。
    /// - EnemyStatModifierAggregateComponent：提供移速倍率。
    /// - EnemyAvoidanceComponent：输出 PreferredVelocity 给避障系统继续处理。
    /// </summary>
    [System]
    
    [Preserve]
    public class EnemyNavMoveIntentOutputSystem : UpdateSystem<EnemyNavRuntimeComponent, NavTuningComponent, EnemyStatModifierAggregateComponent, EnemyAvoidanceComponent>
    {
        protected override void Run(Arch.Core.Entity entity, ref EnemyNavRuntimeComponent nav, ref NavTuningComponent tuning, ref EnemyStatModifierAggregateComponent modifier, ref EnemyAvoidanceComponent avoidance)
        {
            float speedMul = Mathf.Max(0.1f, modifier.MoveSpeedMul);
            float maxSpeed = Mathf.Max(0f, tuning.MaxSpeed * speedMul);

            Vector3 dir = nav.PreferredDir;
            if (dir.sqrMagnitude > 1e-6f)
            {
                dir.Normalize();
            }

            // 仅输出“期望速度”，不直接写刚体速度，避免与避障系统职责重叠。
            avoidance.PreferredVelocity = dir * maxSpeed;
        }
    }

    /// <summary>
    /// 邻居粗筛系统（避障前置）。
    /// 组件作用：
    /// - PositionComponent：用于计算邻居相对位移。
    /// - EnemyAvoidanceComponent：输入半径/上限，输出 NeighborCount 与 Separation。
    /// - EnemyTag：限定查询范围为敌人实体。
    /// </summary>
    [System]
    
    [Preserve]
    public class EnemyAvoidBroadphaseSystem : UpdateSystem<EnemyTag, PositionComponent, EnemyAvoidanceComponent>
    {
        protected override void Run(Arch.Core.Entity entity, ref EnemyTag tag, ref PositionComponent position, ref EnemyAvoidanceComponent avoidance)
        {
            Vector3 separation = Vector3.zero;
            int neighbors = 0;
            float range = Mathf.Max(0.2f, avoidance.Radius * 2.5f);
            float rangeSqr = range * range;

            // 关键修复：避免在 lambda 中捕获 ref 形参，先拷贝到局部变量再闭包使用。
            int maxNeighbors = Mathf.Max(1, avoidance.MaxNeighbors);
            Vector3 selfPos = position.Value;

            QueryDescription query = new QueryDescription().WithAll<EnemyTag, PositionComponent, EnemyAvoidanceComponent>();
            world.Query(in query, (Arch.Core.Entity other, ref EnemyTag otherTag, ref PositionComponent otherPos, ref EnemyAvoidanceComponent otherAvoidance) =>
            {
                if (other == entity)
                {
                    return;
                }
                if (neighbors >= maxNeighbors)
                {
                    return;
                }

                Vector3 delta = selfPos - otherPos.Value;
                delta.y = 0f;
                float sqr = delta.sqrMagnitude;
                if (sqr <= 1e-6f || sqr > rangeSqr)
                {
                    return;
                }

                // 距离越近分离贡献越大（反比权重）。
                separation += delta.normalized / Mathf.Max(0.2f, Mathf.Sqrt(sqr));
                neighbors++;
            });

            avoidance.NeighborCount = (byte)Mathf.Clamp(neighbors, 0, byte.MaxValue);
            avoidance.Separation = separation;
        }
    }

    /// <summary>
    /// 避障求解系统。
    /// 组件作用：
    /// - EnemyAvoidanceComponent：输入 PreferredVelocity + Separation，输出 SolvedVelocity。
    /// </summary>
    [System]
    
    [Preserve]
    public class EnemyAvoidSolveSystem : UpdateSystem<EnemyAvoidanceComponent>
    {
        protected override void Run(Arch.Core.Entity entity, ref EnemyAvoidanceComponent avoidance)
        {
            Vector3 preferred = avoidance.PreferredVelocity;
            Vector3 separation = avoidance.Separation;
            if (separation.sqrMagnitude <= 1e-6f || avoidance.NeighborCount == 0)
            {
                avoidance.SolvedVelocity = preferred;
                return;
            }

            // 以邻居密度为强度系数，将分离向量叠加到期望速度上。
            float strength = Mathf.Clamp01(avoidance.NeighborCount / Mathf.Max(1f, avoidance.MaxNeighbors));
            Vector3 avoidDir = separation.normalized * preferred.magnitude * strength;
            avoidance.SolvedVelocity = preferred + avoidDir;
        }
    }

    /// <summary>
    /// 避障结果应用系统。
    /// 组件作用：
    /// - EnemyAvoidanceComponent：提供已求解速度。
    /// - KinematicVelocityComponent：写入 XZ 平面速度给后续物理/位移系统消费。
    /// - EnemyDirtyFlagsComponent：标记 Transform 脏位用于同步。
    /// </summary>
    [System]
    
    [Preserve]
    public class EnemyAvoidApplySystem : UpdateSystem<EnemyAvoidanceComponent, KinematicVelocityComponent, EnemyDirtyFlagsComponent>
    {
        protected override void Run(Arch.Core.Entity entity, ref EnemyAvoidanceComponent avoidance, ref KinematicVelocityComponent velocity, ref EnemyDirtyFlagsComponent dirty)
        {
            velocity.Velocity.x = avoidance.SolvedVelocity.x;
            velocity.Velocity.z = avoidance.SolvedVelocity.z;
            dirty.Flags |= EnemyDirtyFlags.Transform;
        }
    }
}
