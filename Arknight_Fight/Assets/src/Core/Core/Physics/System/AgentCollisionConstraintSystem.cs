using System.Collections.Generic;
using Arch;
using Arch.Core;
using Arch.Core.Extensions;
using Attributes;
using UnityEngine;
using Core.Entity;
using Core.Core.Entity.Enemy.Component;
using Core.Core.Entity.Boss.Component;
using UnityEngine.Scripting;

namespace Core.Graph.PhysicsWrapper.System
{
    /// <summary>
    /// 标签驱动的角色间移动限制（力学版）：当指定标签组合即将重叠时施加外力，不直接改写位移。
    /// 规则：
    /// - Character ↔ Enemy：双方各自获得与自身速度反向的阻力，用来“刹车”避免穿插，不推动对方。
    /// - Boss ↔ Enemy：Boss 继续推开 Enemy（正向力）。
    /// </summary>
    [System]
    [Forget]
    [Preserve]
    public class AgentCollisionConstraintSystem : UpdateSystem
    {
        private static readonly List<Agent> processed = new List<Agent>(512);
        private static int lastFrameProcessed = -1;

        private const float MinVelSqr = 1e-6f;
        private const float ForceK = 200f; // N/米穿透，可按需要调整

        public override QueryDescription Filter()
        {
            return new QueryDescription()
                .WithAll<PositionComponent, KinematicDeltaComponent, PhysicsProbeComponent, CollisionToggleComponent>()
                .WithAny<CharacterTag, EnemyTag, BossTag>();
        }

        protected override void Run(Arch.Core.Entity entity)
        {
            // 每帧只清一次缓存，避免重复分配
            if (Time.frameCount != lastFrameProcessed)
            {
                processed.Clear();
                lastFrameProcessed = Time.frameCount;
            }

            TagKind kind = ResolveKind(entity);
            if (kind == TagKind.None)
            {
                return;
            }

            ref var toggle = ref entity.Get<CollisionToggleComponent>();
            if (!toggle.Enabled)
            {
                return;
            }

            ref var pos = ref entity.Get<PositionComponent>();
            ref var delta = ref entity.Get<KinematicDeltaComponent>();
            ref var probe = ref entity.Get<PhysicsProbeComponent>();
            Vector3 velocity = entity.Has<KinematicVelocityComponent>() ? entity.Get<KinematicVelocityComponent>().Velocity : Vector3.zero;
            bool hasBody = entity.Has<RigidbodyComponent>();

            Agent current = new Agent
            {
                Entity = entity,
                Kind = kind,
                Position = pos.Value,
                Delta = delta.Delta,
                Velocity = velocity,
                Radius = probe.Config.CapsuleRadius,
                HasBody = hasBody
            };

            // 与已处理列表逐一约束
            for (int i = 0; i < processed.Count; i++)
            {
                Agent other = processed[i];
                if (!ShouldConstrain(current.Kind, other.Kind))
                {
                    continue;
                }

                Vector3 nextA = current.Position + current.Delta;
                Vector3 nextB = other.Position + other.Delta;
                Vector3 diff = nextA - nextB;
                float dist = diff.magnitude;
                float target = current.Radius + other.Radius;

                if (dist >= target || dist < 1e-6f)
                {
                    continue;
                }

                Vector3 dir = dist > 1e-6f ? diff / dist : Vector3.forward; // 防止零向量
                float penetration = target - dist;

                ApplyForces(ref current, ref other, dir, penetration);

                // 更新缓存中的 other（仅保持快照）
                processed[i] = other;
            }

            // 回写当前实体的 delta（未被力学改写，这里保持原样）
            delta.Delta = current.Delta;
            processed.Add(current);
        }

        private static TagKind ResolveKind(Arch.Core.Entity entity)
        {
            if (entity.Has<CharacterTag>())
                return TagKind.Character;
            if (entity.Has<EnemyTag>())
                return TagKind.Enemy;
            if (entity.Has<BossTag>())
                return TagKind.Boss;
            return TagKind.None;
        }

        private static bool ShouldConstrain(TagKind a, TagKind b)
        {
            // 仅处理 Character-Enemy 和 Boss-Enemy
            if (a == TagKind.Character && b == TagKind.Enemy) return true;
            if (a == TagKind.Enemy && b == TagKind.Character) return true;

            if (a == TagKind.Boss && b == TagKind.Enemy) return true;
            if (a == TagKind.Enemy && b == TagKind.Boss) return true;

            return false;
        }

        private static void ApplyForces(ref Agent a, ref Agent b, Vector3 separationDir, float penetration)
        {
            // Character vs Enemy -> 双方各自阻力，方向与自身速度相反；不推动对方
            if (a.Kind == TagKind.Character && b.Kind == TagKind.Enemy)
            {
                ApplyDragForce(ref a, separationDir, penetration);
                ApplyDragForce(ref b, -separationDir, penetration);
                return;
            }
            if (a.Kind == TagKind.Enemy && b.Kind == TagKind.Character)
            {
                ApplyDragForce(ref b, -separationDir, penetration);
                ApplyDragForce(ref a, separationDir, penetration);
                return;
            }

            // Boss vs Enemy -> Boss 推 Enemy
            if (a.Kind == TagKind.Boss && b.Kind == TagKind.Enemy)
            {
                ApplyPushForce(ref  a, ref  b, separationDir, penetration);
                return;
            }
            if (a.Kind == TagKind.Enemy && b.Kind == TagKind.Boss)
            {
                ApplyPushForce(ref  b, ref  a, separationDir: -separationDir, penetration);
            }
        }

        /// <summary>给目标施加“刹车”力：与自身速度相反。如果速度极低则不施力，避免被动被推。</summary>
        private static void ApplyDragForce(ref Agent target, Vector3 separationDir, float penetration)
        {
            if (!target.HasBody) return;

            if (target.Velocity.sqrMagnitude <= MinVelSqr)
                return; // 静止时不被动受力

            Vector3 dir = -target.Velocity.normalized;
            Vector3 force = dir * (ForceK * penetration);
            ref var body = ref target.Entity.Get<RigidbodyComponent>();
            body.AccumulatedForce += force;
        }

        private static void ApplyPushForce(ref Agent pusher, ref Agent target, Vector3 separationDir, float penetration)
        {
            if (!target.HasBody) return;

            if (pusher.Velocity.sqrMagnitude <= MinVelSqr)
                return; // 静止的 Boss 不推人

            Vector3 dir = pusher.Velocity.normalized;
            Vector3 force = dir * (ForceK * penetration);
            ref var body = ref target.Entity.Get<RigidbodyComponent>();
            body.AccumulatedForce += force;
        }

        private enum TagKind : byte
        {
            None = 0,
            Character,
            Enemy,
            Boss
        }

        private struct Agent
        {
            public Arch.Core.Entity Entity;
            public TagKind Kind;
            public Vector3 Position;
            public Vector3 Delta;
            public Vector3 Velocity;
            public float Radius;
            public bool HasBody;
        }
    }
}
