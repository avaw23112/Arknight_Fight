using System.Collections.Generic;
using Arch.Core;
using Arch.Core.Extensions;
using Core.Core.Entity.Boss.Component;
using Core.Core.Entity.Enemy.Component;
using Core.Entity;
using UnityEngine;

namespace Core.Core.Entity.Enemy.System
{
    internal static class EnemySpatialHashRuntime
    {
        private const float DefaultCellSize = 4f;

        private static readonly Dictionary<long, List<Arch.Core.Entity>> Buckets = new Dictionary<long, List<Arch.Core.Entity>>(256);
        private static int builtFrame = -1;

        public static void EnsureBuilt(World world)
        {
            if (builtFrame == Time.frameCount)
            {
                return;
            }

            Clear();

            QueryDescription query = new QueryDescription().WithAll<PositionComponent, ViewComponent>();
            world.Query(in query, (Arch.Core.Entity entity, ref PositionComponent position, ref ViewComponent view) =>
            {
                if (!world.IsAlive(entity))
                {
                    return;
                }
                if (view.gameObject == null)
                {
                    return;
                }

                if (entity.Has<EnemyTag>() || entity.Has<BossTag>())
                {
                    return;
                }

                Vector2Int cell = ToCell(position.Value, DefaultCellSize);
                long key = Encode(cell.x, cell.y);
                if (!Buckets.TryGetValue(key, out var list))
                {
                    list = new List<Arch.Core.Entity>(8);
                    Buckets.Add(key, list);
                }
                list.Add(entity);
            });

            builtFrame = Time.frameCount;
        }

        public static void QueryAabb(Vector3 min, Vector3 max, List<Arch.Core.Entity> output)
        {
            output.Clear();
            Vector2Int minCell = ToCell(min, DefaultCellSize);
            Vector2Int maxCell = ToCell(max, DefaultCellSize);

            for (int y = minCell.y; y <= maxCell.y; y++)
            {
                for (int x = minCell.x; x <= maxCell.x; x++)
                {
                    long key = Encode(x, y);
                    if (!Buckets.TryGetValue(key, out var bucket))
                    {
                        continue;
                    }
                    for (int i = 0; i < bucket.Count; i++)
                    {
                        output.Add(bucket[i]);
                    }
                }
            }
        }

        private static Vector2Int ToCell(Vector3 pos, float cellSize)
        {
            int x = Mathf.FloorToInt(pos.x / cellSize);
            int y = Mathf.FloorToInt(pos.z / cellSize);
            return new Vector2Int(x, y);
        }

        private static long Encode(int x, int y)
        {
            unchecked
            {
                return ((long)x << 32) ^ (uint)y;
            }
        }

        private static void Clear()
        {
            foreach (var pair in Buckets)
            {
                pair.Value.Clear();
            }
        }
    }

    internal static class EnemyFlowFieldRuntime
    {
        private struct FlowFieldData
        {
            public Vector2Int GoalCell;
            public uint Version;
        }

        private static readonly Dictionary<long, FlowFieldData> Fields = new Dictionary<long, FlowFieldData>(32);
        private static uint versionSeed = 1;

        public static void BuildOrReuse(in Vector2Int goalCell, EnemyMoveMode mode, out int fieldId, out uint version)
        {
            long key = BuildKey(goalCell, mode);
            if (Fields.TryGetValue(key, out var data))
            {
                fieldId = (int)(key & 0x7FFFFFFF);
                version = data.Version;
                return;
            }

            data = new FlowFieldData
            {
                GoalCell = goalCell,
                Version = versionSeed++
            };
            Fields[key] = data;

            fieldId = (int)(key & 0x7FFFFFFF);
            version = data.Version;
        }

        public static Vector3 SampleDirection(in Vector3 currentWorldPos, in Vector2Int goalCell, float cellSize)
        {
            Vector3 goalPos = new Vector3((goalCell.x + 0.5f) * cellSize, currentWorldPos.y, (goalCell.y + 0.5f) * cellSize);
            Vector3 toGoal = goalPos - currentWorldPos;
            toGoal.y = 0f;
            if (toGoal.sqrMagnitude <= 1e-6f)
            {
                return Vector3.zero;
            }
            return toGoal.normalized;
        }

        private static long BuildKey(in Vector2Int goalCell, EnemyMoveMode mode)
        {
            unchecked
            {
                long packedCell = ((long)goalCell.x << 32) ^ (uint)goalCell.y;
                return (packedCell * 397L) ^ (long)mode;
            }
        }
    }
}

