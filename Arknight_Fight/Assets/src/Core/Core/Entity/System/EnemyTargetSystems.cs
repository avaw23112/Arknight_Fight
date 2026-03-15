using Arch;
using Arch.Core.Extensions;
using Arch.Tools.Pool;
using Core.Core.Entity.Enemy.Component;
using Core.Entity;
using UnityEngine;
using UnityEngine.Scripting;

namespace Core.Core.Entity.Enemy.System
{
    /// <summary>
    /// 锁敌感知粗筛系统。
    /// 组件作用：
    /// - PositionComponent/RotationComponent：构建感知扇形（距离 + 朝向）。
    /// - TargetPolicyComponent：提供感知半径、视角、LOS 等策略参数。
    /// - EnemyPerceptionRuntimeComponent：写入候选数/最优目标/最优分数。
    /// - EnemyTargetRuntimeComponent：写入最后已知目标位置。
    /// - EnemyLodComponent：控制感知刷新频率。
    /// </summary>
    [System]
    [Preserve]
    public class EnemyTargetSenseBroadphaseSystem : UpdateSystem<EnemyLodComponent, PositionComponent, RotationComponent, TargetPolicyComponent, EnemyPerceptionRuntimeComponent, EnemyTargetRuntimeComponent>
    {
        protected override void Run(Arch.Core.Entity entity, ref EnemyLodComponent lod, ref PositionComponent position, ref RotationComponent rotation, ref TargetPolicyComponent policy, ref EnemyPerceptionRuntimeComponent perception, ref EnemyTargetRuntimeComponent targetRuntime)
        {
            if (Time.frameCount < lod.NextUpdateTick)
            {
                return;
            }

            EnemySpatialHashRuntime.EnsureBuilt(world);

            Vector3 origin = position.Value;
            Vector3 forward = rotation.Value * Vector3.forward;
            float radius = Mathf.Max(1f, policy.SenseRadius);
            float radiusSqr = radius * radius;
            float cosHalf = Mathf.Cos(Mathf.Clamp(policy.SenseFovDeg, 1f, 179f) * 0.5f * Mathf.Deg2Rad);

            Vector3 min = origin + new Vector3(-radius, -2f, -radius);
            Vector3 max = origin + new Vector3(radius, 2f, radius);

            var candidates = ListPool<Arch.Core.Entity>.Get();
            EnemySpatialHashRuntime.QueryAabb(min, max, candidates);

            int maxCandidate = Mathf.Max(1, policy.MaxCandidate);
            int count = 0;
            float bestScore = float.MinValue;
            Arch.Core.Entity bestEntity = Arch.Core.Entity.Null;

            // 先做几何过滤，再做 LOS 过滤，最后按评分选最优目标。
            for (int i = 0; i < candidates.Count && count < maxCandidate; i++)
            {
                Arch.Core.Entity candidate = candidates[i];
                if (candidate == entity || !world.IsAlive(candidate))
                {
                    continue;
                }
                if (!candidate.Has<PositionComponent>())
                {
                    continue;
                }

                Vector3 candidatePos = candidate.Get<PositionComponent>().Value;
                Vector3 to = candidatePos - origin;
                float sqr = to.sqrMagnitude;
                if (sqr <= 1e-6f || sqr > radiusSqr)
                {
                    continue;
                }

                Vector3 dir = to.normalized;
                float dot = Vector3.Dot(forward, dir);
                if (dot < cosHalf)
                {
                    continue;
                }

                if (policy.NeedLosCheck && !HasLineOfSight(origin, candidatePos))
                {
                    continue;
                }

                count++;
                float distance = Mathf.Sqrt(sqr);
                float distScore = 1f - Mathf.Clamp01(distance / radius);
                float score = policy.DistWeight * distScore;
                if (score > bestScore)
                {
                    bestScore = score;
                    bestEntity = candidate;
                }
            }

            perception.CandidateCount = (byte)Mathf.Clamp(count, 0, byte.MaxValue);
            perception.BestToken = bestEntity;
            perception.BestScore = bestScore;
            perception.LastSenseTick = (uint)Time.frameCount;

            if (bestEntity != Arch.Core.Entity.Null && bestEntity.Has<PositionComponent>())
            {
                targetRuntime.LastKnownTargetPos = bestEntity.Get<PositionComponent>().Value;
            }

            ListPool<Arch.Core.Entity>.Release(candidates);
        }
        
        /// <summary>
        /// 判断两个世界坐标点之间是否存在“视线可达”。就是从起点看向终点，中间没有任何碰撞体挡住。
        /// </summary>
        /// <param name="origin"></param>
        /// <param name="target"></param>
        /// <returns></returns>
        private static bool HasLineOfSight(in Vector3 origin, in Vector3 target)
        {
            Vector3 from = origin + Vector3.up * 1.0f;
            Vector3 to = target + Vector3.up * 1.0f;
            return !Physics.Linecast(from, to);
        }
    }

    /// <summary>
    /// 锁敌评分落地系统。
    /// 组件作用：
    /// - EnemyPerceptionRuntimeComponent：输入粗筛结果。
    /// - TargetPolicyComponent：输入评分参数。
    /// - EnemyBlackboardComponent：输出 threat 分数，供业务 AI 读取。
    /// </summary>
    [System]
    [Preserve]
    public class EnemyTargetScoreSystem : UpdateSystem<EnemyPerceptionRuntimeComponent, TargetPolicyComponent, EnemyBlackboardComponent>
    {
        protected override void Run(Arch.Core.Entity entity, ref EnemyPerceptionRuntimeComponent perception, ref TargetPolicyComponent policy, ref EnemyBlackboardComponent blackboard)
        {
            if (perception.BestToken == Arch.Core.Entity.Null || perception.CandidateCount == 0)
            {
                blackboard.ThreatScore = 0f;
                return;
            }

            // 当前版本采用距离分主导，仇恨系数预留给业务层扩展。
            blackboard.ThreatScore = perception.BestScore * Mathf.Max(0f, policy.DistWeight);
        }
    }

    /// <summary>
    /// 锁敌提交系统。
    /// 组件作用：
    /// - EnemyTargetRequestComponent：处理强制锁定/解锁请求。
    /// - EnemyPerceptionRuntimeComponent：用于自动锁定最优目标。
    /// - EnemyTargetRuntimeComponent：维护当前目标与重选冷却窗口。
    /// - EnemyBlackboardComponent：同步主目标。
    /// - EnemyDirtyFlagsComponent：目标变化时标记脏位。
    /// </summary>
    [System]
    [Preserve]
    public class EnemyTargetCommitSystem : UpdateSystem<EnemyTargetRequestComponent, EnemyPerceptionRuntimeComponent, EnemyTargetRuntimeComponent, EnemyBlackboardComponent, TargetPolicyComponent, EnemyDirtyFlagsComponent>
    {
        protected override void Run(Arch.Core.Entity entity, ref EnemyTargetRequestComponent request, ref EnemyPerceptionRuntimeComponent perception, ref EnemyTargetRuntimeComponent runtime, ref EnemyBlackboardComponent blackboard, ref TargetPolicyComponent policy, ref EnemyDirtyFlagsComponent dirty)
        {
            Arch.Core.Entity oldTarget = runtime.CurrentTarget;
            uint now = (uint)Time.frameCount;

            // 优先消费外部显式请求（强解锁/强锁定）。
            if (request.HasRequest)
            {
                if (request.ForceUnlock)
                {
                    runtime.CurrentTarget = Arch.Core.Entity.Null;
                }
                else if (request.ForceTarget != Arch.Core.Entity.Null && world.IsAlive(request.ForceTarget))
                {
                    runtime.CurrentTarget = request.ForceTarget;
                    runtime.LockStartTick = now;
                    runtime.RetargetBlockUntil = now + policy.RetargetCooldownTick;
                }
                request.HasRequest = false;
            }

            // 若无锁定目标，自动锁定感知最优目标。
            if (runtime.CurrentTarget == Arch.Core.Entity.Null && perception.BestToken != Arch.Core.Entity.Null)
            {
                runtime.CurrentTarget = perception.BestToken;
                runtime.LockStartTick = now;
                runtime.RetargetBlockUntil = now + policy.RetargetCooldownTick;
            }
            // 冷却结束后允许切换到更优目标。
            else if (runtime.CurrentTarget != Arch.Core.Entity.Null &&
                     now >= runtime.RetargetBlockUntil &&
                     perception.BestToken != Arch.Core.Entity.Null &&
                     perception.BestToken != runtime.CurrentTarget)
            {
                runtime.CurrentTarget = perception.BestToken;
                runtime.LockStartTick = now;
                runtime.RetargetBlockUntil = now + policy.RetargetCooldownTick;
            }

            blackboard.PrimaryTarget = runtime.CurrentTarget;

            if (runtime.CurrentTarget != oldTarget)
            {
                dirty.Flags |= EnemyDirtyFlags.Target | EnemyDirtyFlags.State;
            }
        }
    }

    /// <summary>
    /// 锁定丢失检测系统。
    /// 组件作用：
    /// - EnemyTargetRuntimeComponent：维护当前锁定目标与最后已知位置。
    /// - TargetPolicyComponent：提供丢失半径。
    /// - PositionComponent：提供自身位置。
    /// - EnemyDirtyFlagsComponent：在目标丢失时标记同步脏位。
    /// </summary>
    [System]
    [Preserve]
    public class EnemyTargetLostSystem : UpdateSystem<EnemyTargetRuntimeComponent, TargetPolicyComponent, PositionComponent, EnemyDirtyFlagsComponent>
    {
        protected override void Run(Arch.Core.Entity entity, ref EnemyTargetRuntimeComponent runtime, ref TargetPolicyComponent policy, ref PositionComponent position, ref EnemyDirtyFlagsComponent dirty)
        {
            if (runtime.CurrentTarget == Arch.Core.Entity.Null)
            {
                return;
            }

            if (!world.IsAlive(runtime.CurrentTarget) || !runtime.CurrentTarget.Has<PositionComponent>())
            {
                runtime.CurrentTarget = Arch.Core.Entity.Null;
                dirty.Flags |= EnemyDirtyFlags.Target;
                return;
            }

            Vector3 targetPos = runtime.CurrentTarget.Get<PositionComponent>().Value;
            float distance = Vector3.Distance(position.Value, targetPos);
            if (distance > Mathf.Max(policy.LoseRadius, policy.SenseRadius))
            {
                runtime.CurrentTarget = Arch.Core.Entity.Null;
                dirty.Flags |= EnemyDirtyFlags.Target;
                return;
            }

            runtime.LastKnownTargetPos = targetPos;
        }
    }
}
