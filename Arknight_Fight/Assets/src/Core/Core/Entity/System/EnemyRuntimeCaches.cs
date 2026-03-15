using System;
using System.Collections.Generic;
using Arch.Core;
using Arch.Core.Extensions;
using Core.Core.Entity.Boss.Component;
using Core.Core.Entity.Enemy.Component;
using Core.Core.Map;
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
        private const float DefaultCellSize = 0.5f;
        private const float HeightBlendRangeMultiplier = 4f;
        private const int UnreachableCost = int.MaxValue;

        private static readonly Vector2Int[] NeighborOffsets =
        {
            new Vector2Int(1, 0),
            new Vector2Int(-1, 0),
            new Vector2Int(0, 1),
            new Vector2Int(0, -1),
            new Vector2Int(1, 1),
            new Vector2Int(1, -1),
            new Vector2Int(-1, 1),
            new Vector2Int(-1, -1)
        };

        private static readonly Vector2[] NeighborDirections =
        {
            new Vector2(1f, 0f),
            new Vector2(-1f, 0f),
            new Vector2(0f, 1f),
            new Vector2(0f, -1f),
            new Vector2(1f, 1f).normalized,
            new Vector2(1f, -1f).normalized,
            new Vector2(-1f, 1f).normalized,
            new Vector2(-1f, -1f).normalized
        };

        private static readonly int[] NeighborStepMultiplier = { 1000, 1000, 1000, 1000, 1414, 1414, 1414, 1414 };
        private static readonly Dictionary<long, FlowFieldData> FieldsByKey = new Dictionary<long, FlowFieldData>(32);
        private static readonly Dictionary<int, FlowFieldData> FieldsById = new Dictionary<int, FlowFieldData>(32);

        private sealed class ActiveMapData
        {
            public float CellSize;
            public int OriginCellX;
            public int OriginCellY;
            public int Width;
            public int Height;
            public byte[] WalkableMask;
            public byte[] BlockedByWallMask;
            public ushort[] CostField;
            public float[] HeightField;
            public uint BakeVersion;

            public int Length => Width * Height;
        }

        private struct FlowFieldData
        {
            public int FieldId;
            public Vector2Int GoalCell;
            public Vector2Int ResolvedGoalCell;
            public uint Version;
            public uint BakeVersion;
            public int[] IntegrationField;
            public Vector2[] DirectionField;
        }

        private struct HeapNode
        {
            public int Index;
            public int Cost;
        }

        private struct CornerSample
        {
            public bool Valid;
            public float HorizontalWeight;
            public float Height;
            public Vector2 Direction;
        }

        private sealed class BinaryMinHeap
        {
            private HeapNode[] nodes;
            private int count;

            public BinaryMinHeap(int capacity)
            {
                nodes = new HeapNode[Mathf.Max(4, capacity)];
            }

            public int Count => count;

            public void Push(int index, int cost)
            {
                if (count == nodes.Length)
                {
                    Array.Resize(ref nodes, nodes.Length * 2);
                }

                int child = count++;
                nodes[child] = new HeapNode { Index = index, Cost = cost };

                while (child > 0)
                {
                    int parent = (child - 1) >> 1;
                    if (nodes[parent].Cost <= nodes[child].Cost)
                    {
                        break;
                    }

                    Swap(parent, child);
                    child = parent;
                }
            }

            public HeapNode Pop()
            {
                HeapNode root = nodes[0];
                count--;
                if (count > 0)
                {
                    nodes[0] = nodes[count];
                    SiftDown(0);
                }

                return root;
            }

            private void SiftDown(int index)
            {
                while (true)
                {
                    int left = (index << 1) + 1;
                    if (left >= count)
                    {
                        return;
                    }

                    int right = left + 1;
                    int smallest = right < count && nodes[right].Cost < nodes[left].Cost ? right : left;
                    if (nodes[index].Cost <= nodes[smallest].Cost)
                    {
                        return;
                    }

                    Swap(index, smallest);
                    index = smallest;
                }
            }

            private void Swap(int a, int b)
            {
                HeapNode temp = nodes[a];
                nodes[a] = nodes[b];
                nodes[b] = temp;
            }
        }

        private static ActiveMapData activeMap;
        private static int activeRootInstanceId;
        private static int lastMapResolveFrame = -1;
        private static int nextFieldId = 1;
        private static uint versionSeed = 1;

        public static float GetCellSizeOrDefault(float fallback = DefaultCellSize)
        {
            EnsureMapLoaded();
            return activeMap != null ? activeMap.CellSize : fallback;
        }

        public static void BuildOrReuse(in Vector2Int goalCell, EnemyMoveMode mode, out int fieldId, out uint version)
        {
            EnsureMapLoaded();
            if (activeMap == null || !TryResolveGoalCell(goalCell, out Vector2Int resolvedGoalCell, out int goalIndex))
            {
                fieldId = 0;
                version = 0;
                return;
            }

            long key = BuildKey(activeMap.BakeVersion, resolvedGoalCell, mode);
            if (FieldsByKey.TryGetValue(key, out var data))
            {
                fieldId = data.FieldId;
                version = data.Version;
                return;
            }

            data = BuildField(goalCell, resolvedGoalCell, goalIndex);
            FieldsByKey[key] = data;
            FieldsById[data.FieldId] = data;

            fieldId = data.FieldId;
            version = data.Version;
        }

        public static Vector3 SampleDirection(in Vector3 currentWorldPos, int fieldId, uint fieldVersion, in Vector2Int goalCell, float fallbackCellSize)
        {
            EnsureMapLoaded();
            if (fieldId != 0 &&
                fieldVersion != 0 &&
                FieldsById.TryGetValue(fieldId, out var data) &&
                data.Version == fieldVersion &&
                activeMap != null &&
                data.BakeVersion == activeMap.BakeVersion)
            {
                return SampleDirectionFromField(currentWorldPos, data, fallbackCellSize);
            }

            return SampleDirectFallback(currentWorldPos, goalCell, GetCellSizeOrDefault(fallbackCellSize));
        }

        private static FlowFieldData BuildField(in Vector2Int goalCell, in Vector2Int resolvedGoalCell, int goalIndex)
        {
            int len = activeMap.Length;
            int[] integration = new int[len];
            for (int i = 0; i < len; i++)
            {
                integration[i] = UnreachableCost;
            }

            var open = new BinaryMinHeap(Mathf.Min(len, 256));
            integration[goalIndex] = 0;
            open.Push(goalIndex, 0);

            while (open.Count > 0)
            {
                HeapNode current = open.Pop();
                if (current.Cost != integration[current.Index])
                {
                    continue;
                }

                int currentX = current.Index % activeMap.Width;
                int currentY = current.Index / activeMap.Width;
                for (int i = 0; i < NeighborOffsets.Length; i++)
                {
                    int nextX = currentX + NeighborOffsets[i].x;
                    int nextY = currentY + NeighborOffsets[i].y;
                    if (!TryGridToIndex(nextX, nextY, out int nextIndex) || !IsWalkableIndex(nextIndex))
                    {
                        continue;
                    }

                    int stepCost = Mathf.Max(1, activeMap.CostField[nextIndex]);
                    stepCost = (stepCost * NeighborStepMultiplier[i] + 999) / 1000;

                    long candidateCost = (long)current.Cost + stepCost;
                    if (candidateCost >= UnreachableCost || candidateCost >= integration[nextIndex])
                    {
                        continue;
                    }

                    integration[nextIndex] = (int)candidateCost;
                    open.Push(nextIndex, (int)candidateCost);
                }
            }

            return new FlowFieldData
            {
                FieldId = nextFieldId++,
                GoalCell = goalCell,
                ResolvedGoalCell = resolvedGoalCell,
                Version = versionSeed++,
                BakeVersion = activeMap.BakeVersion,
                IntegrationField = integration,
                DirectionField = BuildDirectionField(integration, goalIndex)
            };
        }

        private static Vector2[] BuildDirectionField(int[] integration, int goalIndex)
        {
            var directions = new Vector2[integration.Length];
            for (int index = 0; index < integration.Length; index++)
            {
                if (!IsWalkableIndex(index) || integration[index] == UnreachableCost || index == goalIndex)
                {
                    continue;
                }

                int currentX = index % activeMap.Width;
                int currentY = index / activeMap.Width;
                int bestCost = integration[index];
                Vector2 bestDirection = Vector2.zero;

                for (int i = 0; i < NeighborOffsets.Length; i++)
                {
                    int nextX = currentX + NeighborOffsets[i].x;
                    int nextY = currentY + NeighborOffsets[i].y;
                    if (!TryGridToIndex(nextX, nextY, out int nextIndex) || !IsWalkableIndex(nextIndex))
                    {
                        continue;
                    }

                    int nextCost = integration[nextIndex];
                    if (nextCost >= bestCost)
                    {
                        continue;
                    }

                    bestCost = nextCost;
                    bestDirection = NeighborDirections[i];
                }

                directions[index] = bestDirection;
            }

            return directions;
        }

        private static Vector3 SampleDirectionFromField(in Vector3 currentWorldPos, in FlowFieldData data, float fallbackCellSize)
        {
            float cellSize = GetCellSizeOrDefault(fallbackCellSize);
            Vector2Int currentCell = ToCell(currentWorldPos, cellSize);
            if (currentCell == data.ResolvedGoalCell)
            {
                return Vector3.zero;
            }

            if (TrySampleTrilinearDirection(currentWorldPos, data, cellSize, out Vector3 interpolated))
            {
                return interpolated;
            }

            if (TryCellToIndex(currentCell, out int currentIndex))
            {
                Vector3 sampled = SampleDirectionFromCell(currentCell, currentIndex, data);
                if (sampled.sqrMagnitude > 1e-6f)
                {
                    return sampled;
                }

                return Vector3.zero;
            }

            Vector2Int clampedCell = ClampCell(currentCell);
            if (TryCellToIndex(clampedCell, out int clampedIndex))
            {
                Vector3 sampled = SampleDirectionFromCell(clampedCell, clampedIndex, data);
                if (sampled.sqrMagnitude > 1e-6f || clampedCell == data.ResolvedGoalCell)
                {
                    return sampled;
                }
            }

            return SampleDirectFallback(currentWorldPos, data.ResolvedGoalCell, cellSize);
        }

        // HeightField is 2.5D, so the runtime uses it as a pseudo Y axis and
        // blends the 2x2 direction samples with x/z/y linear weights first.
        private static bool TrySampleTrilinearDirection(in Vector3 currentWorldPos, in FlowFieldData data, float cellSize, out Vector3 direction)
        {
            direction = Vector3.zero;
            if (activeMap == null)
            {
                return false;
            }

            GetSampleWindow(currentWorldPos, cellSize, out int cellX0, out int cellX1, out float tx, out int cellY0, out int cellY1, out float ty);

            CornerSample c00 = ReadCornerSample(cellX0, cellY0, (1f - tx) * (1f - ty), data);
            CornerSample c10 = ReadCornerSample(cellX1, cellY0, tx * (1f - ty), data);
            CornerSample c01 = ReadCornerSample(cellX0, cellY1, (1f - tx) * ty, data);
            CornerSample c11 = ReadCornerSample(cellX1, cellY1, tx * ty, data);

            if (TryBlendCornerSamples(currentWorldPos.y, cellSize, true, in c00, in c10, in c01, in c11, out direction))
            {
                return true;
            }

            return TryBlendCornerSamples(currentWorldPos.y, cellSize, false, in c00, in c10, in c01, in c11, out direction);
        }

        private static CornerSample ReadCornerSample(int cellX, int cellY, float horizontalWeight, in FlowFieldData data)
        {
            var sample = new CornerSample
            {
                HorizontalWeight = horizontalWeight
            };

            if (horizontalWeight <= 1e-4f ||
                !TryCellToIndex(cellX, cellY, out int index) ||
                !IsWalkableIndex(index) ||
                data.IntegrationField[index] == UnreachableCost)
            {
                return sample;
            }

            Vector2 direction = data.DirectionField[index];
            bool isGoalCell = cellX == data.ResolvedGoalCell.x && cellY == data.ResolvedGoalCell.y;
            if (direction.sqrMagnitude <= 1e-6f && !isGoalCell)
            {
                return sample;
            }

            sample.Valid = true;
            sample.Direction = direction;
            sample.Height = activeMap.HeightField != null && index < activeMap.HeightField.Length
                ? activeMap.HeightField[index]
                : 0f;
            return sample;
        }

        private static bool TryBlendCornerSamples(
            float worldY,
            float cellSize,
            bool useHeightAxis,
            in CornerSample c00,
            in CornerSample c10,
            in CornerSample c01,
            in CornerSample c11,
            out Vector3 direction)
        {
            direction = Vector3.zero;

            if (!TryGetHeightBounds(useHeightAxis, in c00, in c10, in c01, in c11, out float minHeight, out float maxHeight))
            {
                return false;
            }

            float heightBlendRange = Mathf.Max(cellSize * HeightBlendRangeMultiplier, (maxHeight - minHeight) + cellSize);
            Vector2 blended = Vector2.zero;
            bool hasContribution = false;

            AccumulateCorner(ref blended, ref hasContribution, worldY, heightBlendRange, useHeightAxis, in c00);
            AccumulateCorner(ref blended, ref hasContribution, worldY, heightBlendRange, useHeightAxis, in c10);
            AccumulateCorner(ref blended, ref hasContribution, worldY, heightBlendRange, useHeightAxis, in c01);
            AccumulateCorner(ref blended, ref hasContribution, worldY, heightBlendRange, useHeightAxis, in c11);

            if (!hasContribution || blended.sqrMagnitude <= 1e-6f)
            {
                return false;
            }

            direction = new Vector3(blended.x, 0f, blended.y).normalized;
            return true;
        }

        private static bool TryGetHeightBounds(
            bool useHeightAxis,
            in CornerSample c00,
            in CornerSample c10,
            in CornerSample c01,
            in CornerSample c11,
            out float minHeight,
            out float maxHeight)
        {
            minHeight = float.PositiveInfinity;
            maxHeight = float.NegativeInfinity;

            if (!useHeightAxis)
            {
                minHeight = 0f;
                maxHeight = 0f;
                return c00.Valid || c10.Valid || c01.Valid || c11.Valid;
            }

            bool hasHeight = false;
            IncludeHeight(in c00, ref minHeight, ref maxHeight, ref hasHeight);
            IncludeHeight(in c10, ref minHeight, ref maxHeight, ref hasHeight);
            IncludeHeight(in c01, ref minHeight, ref maxHeight, ref hasHeight);
            IncludeHeight(in c11, ref minHeight, ref maxHeight, ref hasHeight);
            return hasHeight;
        }

        private static void IncludeHeight(in CornerSample sample, ref float minHeight, ref float maxHeight, ref bool hasHeight)
        {
            if (!sample.Valid)
            {
                return;
            }

            minHeight = Mathf.Min(minHeight, sample.Height);
            maxHeight = Mathf.Max(maxHeight, sample.Height);
            hasHeight = true;
        }

        private static void AccumulateCorner(
            ref Vector2 blended,
            ref bool hasContribution,
            float worldY,
            float heightBlendRange,
            bool useHeightAxis,
            in CornerSample sample)
        {
            if (!sample.Valid || sample.HorizontalWeight <= 1e-4f)
            {
                return;
            }

            float weight = sample.HorizontalWeight;
            if (useHeightAxis)
            {
                float heightWeight = 1f - Mathf.Clamp01(Mathf.Abs(worldY - sample.Height) / heightBlendRange);
                if (heightWeight <= 1e-4f)
                {
                    return;
                }

                weight *= heightWeight;
            }

            if (sample.Direction.sqrMagnitude > 1e-6f)
            {
                blended += sample.Direction * weight;
            }

            hasContribution = true;
        }

        private static void GetSampleWindow(
            in Vector3 currentWorldPos,
            float cellSize,
            out int cellX0,
            out int cellX1,
            out float tx,
            out int cellY0,
            out int cellY1,
            out float ty)
        {
            float minCellX = activeMap.OriginCellX;
            float maxCellX = activeMap.OriginCellX + activeMap.Width - 1;
            float minCellY = activeMap.OriginCellY;
            float maxCellY = activeMap.OriginCellY + activeMap.Height - 1;

            float sampleCellX = Mathf.Clamp(currentWorldPos.x / cellSize - 0.5f, minCellX, maxCellX);
            float sampleCellY = Mathf.Clamp(currentWorldPos.z / cellSize - 0.5f, minCellY, maxCellY);

            cellX0 = Mathf.FloorToInt(sampleCellX);
            cellY0 = Mathf.FloorToInt(sampleCellY);
            cellX1 = Mathf.Min(cellX0 + 1, (int)maxCellX);
            cellY1 = Mathf.Min(cellY0 + 1, (int)maxCellY);
            tx = cellX1 > cellX0 ? sampleCellX - cellX0 : 0f;
            ty = cellY1 > cellY0 ? sampleCellY - cellY0 : 0f;
        }

        private static Vector3 SampleDirectionFromCell(in Vector2Int cell, int index, in FlowFieldData data)
        {
            if (IsWalkableIndex(index) && data.IntegrationField[index] != UnreachableCost)
            {
                Vector2 direction = data.DirectionField[index];
                if (direction.sqrMagnitude > 1e-6f)
                {
                    return new Vector3(direction.x, 0f, direction.y);
                }

                if (cell == data.ResolvedGoalCell)
                {
                    return Vector3.zero;
                }
            }

            return TrySampleNeighborDirection(cell, data, out Vector3 neighborDirection) ? neighborDirection : Vector3.zero;
        }

        private static bool TrySampleNeighborDirection(in Vector2Int cell, in FlowFieldData data, out Vector3 direction)
        {
            int bestCost = UnreachableCost;
            Vector2Int bestCell = cell;

            for (int i = 0; i < NeighborOffsets.Length; i++)
            {
                Vector2Int nextCell = cell + NeighborOffsets[i];
                if (!TryCellToIndex(nextCell, out int nextIndex) || !IsWalkableIndex(nextIndex))
                {
                    continue;
                }

                int nextCost = data.IntegrationField[nextIndex];
                if (nextCost >= bestCost)
                {
                    continue;
                }

                bestCost = nextCost;
                bestCell = nextCell;
            }

            if (bestCost == UnreachableCost)
            {
                direction = Vector3.zero;
                return false;
            }

            Vector3 toBest = new Vector3(bestCell.x - cell.x, 0f, bestCell.y - cell.y);
            direction = toBest.sqrMagnitude > 1e-6f ? toBest.normalized : Vector3.zero;
            return direction.sqrMagnitude > 1e-6f;
        }

        private static bool TryResolveGoalCell(in Vector2Int goalCell, out Vector2Int resolvedGoalCell, out int goalIndex)
        {
            if (TryCellToIndex(goalCell, out goalIndex) && IsWalkableIndex(goalIndex))
            {
                resolvedGoalCell = goalCell;
                return true;
            }

            Vector2Int clampedGoal = ClampCell(goalCell);
            if (TryCellToIndex(clampedGoal, out goalIndex) && IsWalkableIndex(goalIndex))
            {
                resolvedGoalCell = clampedGoal;
                return true;
            }

            resolvedGoalCell = clampedGoal;
            goalIndex = -1;
            int bestSqrDistance = int.MaxValue;
            int maxRadius = Mathf.Max(activeMap.Width, activeMap.Height);

            for (int radius = 1; radius <= maxRadius; radius++)
            {
                bool found = false;
                int minX = clampedGoal.x - radius;
                int maxX = clampedGoal.x + radius;
                int minY = clampedGoal.y - radius;
                int maxY = clampedGoal.y + radius;

                for (int y = minY; y <= maxY; y++)
                {
                    found |= TrySelectWalkableCell(minX, y, clampedGoal, ref resolvedGoalCell, ref goalIndex, ref bestSqrDistance);
                    found |= TrySelectWalkableCell(maxX, y, clampedGoal, ref resolvedGoalCell, ref goalIndex, ref bestSqrDistance);
                }

                for (int x = minX + 1; x < maxX; x++)
                {
                    found |= TrySelectWalkableCell(x, minY, clampedGoal, ref resolvedGoalCell, ref goalIndex, ref bestSqrDistance);
                    found |= TrySelectWalkableCell(x, maxY, clampedGoal, ref resolvedGoalCell, ref goalIndex, ref bestSqrDistance);
                }

                if (found)
                {
                    return true;
                }
            }

            return false;
        }

        private static bool TrySelectWalkableCell(int cellX, int cellY, in Vector2Int sourceCell, ref Vector2Int bestCell, ref int bestIndex, ref int bestSqrDistance)
        {
            if (!TryCellToIndex(cellX, cellY, out int index) || !IsWalkableIndex(index))
            {
                return false;
            }

            int dx = cellX - sourceCell.x;
            int dy = cellY - sourceCell.y;
            int sqrDistance = dx * dx + dy * dy;
            if (sqrDistance >= bestSqrDistance)
            {
                return true;
            }

            bestSqrDistance = sqrDistance;
            bestCell = new Vector2Int(cellX, cellY);
            bestIndex = index;
            return true;
        }

        private static bool TryCellToIndex(in Vector2Int cell, out int index)
        {
            return TryCellToIndex(cell.x, cell.y, out index);
        }

        private static bool TryCellToIndex(int cellX, int cellY, out int index)
        {
            if (activeMap == null)
            {
                index = -1;
                return false;
            }

            return TryGridToIndex(cellX - activeMap.OriginCellX, cellY - activeMap.OriginCellY, out index);
        }

        private static bool TryGridToIndex(int gridX, int gridY, out int index)
        {
            if (activeMap == null ||
                gridX < 0 ||
                gridX >= activeMap.Width ||
                gridY < 0 ||
                gridY >= activeMap.Height)
            {
                index = -1;
                return false;
            }

            index = gridY * activeMap.Width + gridX;
            return true;
        }

        private static bool IsWalkableIndex(int index)
        {
            return activeMap != null &&
                   index >= 0 &&
                   index < activeMap.Length &&
                   activeMap.WalkableMask[index] != 0 &&
                   activeMap.BlockedByWallMask[index] == 0;
        }

        private static Vector2Int ClampCell(in Vector2Int cell)
        {
            if (activeMap == null)
            {
                return cell;
            }

            int maxCellX = activeMap.OriginCellX + activeMap.Width - 1;
            int maxCellY = activeMap.OriginCellY + activeMap.Height - 1;
            return new Vector2Int(
                Mathf.Clamp(cell.x, activeMap.OriginCellX, maxCellX),
                Mathf.Clamp(cell.y, activeMap.OriginCellY, maxCellY));
        }

        private static void EnsureMapLoaded()
        {
            if (lastMapResolveFrame == Time.frameCount)
            {
                return;
            }

            lastMapResolveFrame = Time.frameCount;

            MapBundleRoot[] roots = UnityEngine.Object.FindObjectsByType<MapBundleRoot>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
            MapBundleRoot root = roots.Length > 0 ? roots[0] : null;
            if (root == null || !TryCreateActiveMap(root.FlowFieldBakeData, out ActiveMapData nextMap))
            {
                if (activeMap != null)
                {
                    activeMap = null;
                    activeRootInstanceId = 0;
                    ClearFields();
                }
                return;
            }

            int rootInstanceId = root.GetInstanceID();
            if (activeMap != null &&
                rootInstanceId == activeRootInstanceId &&
                activeMap.BakeVersion == nextMap.BakeVersion)
            {
                return;
            }

            activeMap = nextMap;
            activeRootInstanceId = rootInstanceId;
            ClearFields();
        }

        private static bool TryCreateActiveMap(FlowFieldBakeData bakeData, out ActiveMapData map)
        {
            map = null;
            if (bakeData == null)
            {
                return false;
            }

            int len = bakeData.Width > 0 && bakeData.Height > 0 ? bakeData.Width * bakeData.Height : 0;
            if (len <= 0 ||
                bakeData.WalkableMask == null ||
                bakeData.BlockedByWallMask == null ||
                bakeData.CostField == null ||
                bakeData.WalkableMask.Length < len ||
                bakeData.BlockedByWallMask.Length < len ||
                bakeData.CostField.Length < len)
            {
                return false;
            }

            map = new ActiveMapData
            {
                CellSize = bakeData.CellSize > 1e-4f ? bakeData.CellSize : DefaultCellSize,
                OriginCellX = bakeData.OriginCellX,
                OriginCellY = bakeData.OriginCellY,
                Width = bakeData.Width,
                Height = bakeData.Height,
                WalkableMask = bakeData.WalkableMask,
                BlockedByWallMask = bakeData.BlockedByWallMask,
                CostField = bakeData.CostField,
                HeightField = bakeData.HeightField != null && bakeData.HeightField.Length >= len ? bakeData.HeightField : null,
                BakeVersion = bakeData.BakeVersion
            };
            return true;
        }

        private static void ClearFields()
        {
            FieldsByKey.Clear();
            FieldsById.Clear();
            nextFieldId = 1;
        }

        private static Vector3 SampleDirectFallback(in Vector3 currentWorldPos, in Vector2Int goalCell, float cellSize)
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

        private static Vector2Int ToCell(in Vector3 pos, float cellSize)
        {
            return new Vector2Int(Mathf.FloorToInt(pos.x / cellSize), Mathf.FloorToInt(pos.z / cellSize));
        }

        private static long BuildKey(uint bakeVersion, in Vector2Int goalCell, EnemyMoveMode mode)
        {
            unchecked
            {
                long packedCell = ((long)goalCell.x << 32) ^ (uint)goalCell.y;
                long key = (packedCell * 397L) ^ (long)mode;
                return (key * 397L) ^ bakeVersion;
            }
        }
    }
}
