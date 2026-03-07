#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Core.Core.Map;
using Core.Core.Map.Mono;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Editor
{
    public sealed partial class MapEditorWindow
    {
        [Serializable]
        private struct CellRect
        {
            public int minX;
            public int maxX;
            public int minZ;
            public int maxZ;
        }

        private struct MinMaxRange
        {
            public bool initialized;
            public float min;
            public float max;

            public void Encapsulate(float vMin, float vMax)
            {
                if (!initialized)
                {
                    initialized = true;
                    min = vMin;
                    max = vMax;
                    return;
                }

                if (vMin < min) min = vMin;
                if (vMax > max) max = vMax;
            }
        }

        private sealed class GroundLayerBuildData
        {
            public readonly Dictionary<Vector2Int, MinMaxRange> cellHeight = new Dictionary<Vector2Int, MinMaxRange>(256);
            public readonly HashSet<MapModuleBase> modules = new HashSet<MapModuleBase>();
        }

        private enum WallPlaneAxis : byte
        {
            X = 1,
            Z = 2
        }

        private readonly struct WallMergeKey : IEquatable<WallMergeKey>
        {
            public readonly WallPlaneAxis axis;
            public readonly int planeCell;
            public readonly int yaw90;

            public WallMergeKey(WallPlaneAxis axis, int planeCell, int yaw90)
            {
                this.axis = axis;
                this.planeCell = planeCell;
                this.yaw90 = yaw90;
            }

            public bool Equals(WallMergeKey other)
            {
                return axis == other.axis && planeCell == other.planeCell && yaw90 == other.yaw90;
            }

            public override bool Equals(object obj)
            {
                return obj is WallMergeKey other && Equals(other);
            }

            public override int GetHashCode()
            {
                unchecked
                {
                    int hash = (int)axis;
                    hash = (hash * 397) ^ planeCell;
                    hash = (hash * 397) ^ yaw90;
                    return hash;
                }
            }
        }

        private sealed class WallMergeGroup
        {
            public readonly HashSet<Vector2Int> longYCells = new HashSet<Vector2Int>();
            public readonly HashSet<MapModuleBase> modules = new HashSet<MapModuleBase>();
            public float normalMin = float.MaxValue;
            public float normalMax = float.MinValue;
        }

        private readonly struct VertexKey : IEquatable<VertexKey>
        {
            private readonly int x;
            private readonly int y;
            private readonly int z;

            public VertexKey(Vector3 v, float epsilon)
            {
                float inv = epsilon <= 0f ? 10000f : 1f / epsilon;
                x = Mathf.RoundToInt(v.x * inv);
                y = Mathf.RoundToInt(v.y * inv);
                z = Mathf.RoundToInt(v.z * inv);
            }

            public bool Equals(VertexKey other)
            {
                return x == other.x && y == other.y && z == other.z;
            }

            public override bool Equals(object obj)
            {
                return obj is VertexKey other && Equals(other);
            }

            public override int GetHashCode()
            {
                unchecked
                {
                    int hash = x;
                    hash = (hash * 397) ^ y;
                    hash = (hash * 397) ^ z;
                    return hash;
                }
            }
        }

        private readonly struct FaceKey : IEquatable<FaceKey>
        {
            private readonly int a;
            private readonly int b;
            private readonly int c;

            public FaceKey(int i0, int i1, int i2)
            {
                a = i0;
                b = i1;
                c = i2;
            }

            public bool Equals(FaceKey other)
            {
                return a == other.a && b == other.b && c == other.c;
            }

            public override bool Equals(object obj)
            {
                return obj is FaceKey other && Equals(other);
            }

            public override int GetHashCode()
            {
                unchecked
                {
                    int hash = a;
                    hash = (hash * 397) ^ b;
                    hash = (hash * 397) ^ c;
                    return hash;
                }
            }
        }

        [Serializable]
        private class MapBundleJsonDump
        {
            public MapMetaData mapMeta;
            public List<MapBundleModuleRecord> moduleRecords;
            public FlowFieldBakeData flowFieldBakeData;
            public MapLoadAnimationData loadAnimationData;
        }

        [SerializeField] private string bundleMapId = "Map_001";
        [SerializeField] private string bundleOutputFolder = "Assets/Data/MapBundles";
        [SerializeField] private int bundleVersion = 1;
        [SerializeField] private bool bundleExportJson = true;

        [SerializeField, Min(0.0001f)] private float bundleCellSize = 0.5f;
        [SerializeField, Min(0f)] private float bundleDelaySpan = 1.2f;
        [SerializeField, Min(0f)] private float bundleBaseRiseHeight = 2f;
        [SerializeField, Min(0.01f)] private float bundleMinDuration = 0.28f;
        [SerializeField, Min(0.01f)] private float bundleMaxDuration = 0.65f;

        [SerializeField, Min(0f)] private float bundleGroundRiseOffset;
        [SerializeField, Min(0f)] private float bundleSlopeRiseOffset = 0.1f;
        [SerializeField, Min(0f)] private float bundleStairRiseOffset = 0.2f;
        [SerializeField, Min(0f)] private float bundleWallRiseOffset = 0.05f;

        private void DrawBundleSection()
        {
            EditorGUILayout.LabelField("Bundle & Optimize", EditorStyles.boldLabel);
            bundleMapId = EditorGUILayout.TextField("Map Id", bundleMapId);
            bundleOutputFolder = EditorGUILayout.TextField("Output Folder", bundleOutputFolder);
            bundleVersion = EditorGUILayout.IntField("Version", bundleVersion);
            bundleExportJson = EditorGUILayout.ToggleLeft("Export JSON Sidecar", bundleExportJson);

            bundleCellSize = EditorGUILayout.FloatField("Cell Size", bundleCellSize);
            bundleDelaySpan = EditorGUILayout.FloatField("Anim Delay Span", bundleDelaySpan);
            bundleBaseRiseHeight = EditorGUILayout.FloatField("Anim Base Rise", bundleBaseRiseHeight);
            bundleMinDuration = EditorGUILayout.FloatField("Anim Min Duration", bundleMinDuration);
            bundleMaxDuration = EditorGUILayout.FloatField("Anim Max Duration", bundleMaxDuration);

            using (new EditorGUILayout.HorizontalScope())
            {
                bundleGroundRiseOffset = EditorGUILayout.FloatField("Ground Offset", bundleGroundRiseOffset);
                bundleSlopeRiseOffset = EditorGUILayout.FloatField("Slope Offset", bundleSlopeRiseOffset);
            }
            using (new EditorGUILayout.HorizontalScope())
            {
                bundleStairRiseOffset = EditorGUILayout.FloatField("Stair Offset", bundleStairRiseOffset);
                bundleWallRiseOffset = EditorGUILayout.FloatField("Wall Offset", bundleWallRiseOffset);
            }

            using (new EditorGUI.DisabledScope(!centerValid))
            {
                if (GUILayout.Button("Build Bundle Prefab"))
                {
                    BuildBundlePrefab();
                }
            }
        }

        private void BuildBundlePrefab()
        {
            if (!RunPreflight(true))
            {
                return;
            }

            if (string.IsNullOrWhiteSpace(bundleMapId))
            {
                ShowNotification(new GUIContent("Bundle failed: Map Id is empty."));
                return;
            }

            if (bundleCellSize <= 0f)
            {
                ShowNotification(new GUIContent("Bundle failed: Cell Size must be > 0."));
                return;
            }

            MapCenterComponent[] centers = FindObjectsByType<MapCenterComponent>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
            if (centers.Length != 1)
            {
                ShowNotification(new GUIContent("Bundle failed: MapCenter invalid."));
                return;
            }

            MapCenterComponent mapCenter = centers[0];
            List<MapModuleBase> sourceModules = FindAllModules();
            if (sourceModules.Count == 0)
            {
                ShowNotification(new GUIContent("Bundle failed: no map modules found."));
                return;
            }

            string folder = NormalizeAssetFolder(bundleOutputFolder);
            if (!EnsureAssetFolder(folder))
            {
                ShowNotification(new GUIContent("Bundle failed: output folder is invalid."));
                return;
            }

            string prefabPath = $"{folder}/{bundleMapId}.prefab";
            string jsonPath = $"{folder}/{bundleMapId}.json";
            string renderMeshPath = $"{folder}/{bundleMapId}_RenderMesh.asset";
            string collisionMeshPath = $"{folder}/{bundleMapId}_CollisionMesh.asset";
            uint bakeVersion = unchecked((uint)DateTime.UtcNow.Ticks);

            GameObject bundleRootGo = new GameObject(bundleMapId);
            MapBundleRoot bundleRoot = bundleRootGo.AddComponent<MapBundleRoot>();

            List<MapBundleModuleRecord> moduleRecords = BuildModuleRecords(sourceModules, bundleRootGo.transform);
            FlowFieldBakeData flowField = BuildFlowFieldBakeData(sourceModules, bundleCellSize, bakeVersion);
            MapLoadAnimationData animationData = BuildLoadAnimationData(sourceModules, mapCenter.transform.position);

            if (!TryBuildMergedRenderMesh(sourceModules, out Mesh renderMesh, out Material renderMaterial))
            {
                UnityEngine.Object.DestroyImmediate(bundleRootGo);
                ShowNotification(new GUIContent("Bundle failed: no render mesh found in modules."));
                return;
            }

            if (!TryBuildMergedCollisionMesh(sourceModules, out Mesh collisionMesh))
            {
                UnityEngine.Object.DestroyImmediate(bundleRootGo);
                UnityEngine.Object.DestroyImmediate(renderMesh);
                ShowNotification(new GUIContent("Bundle failed: no collision mesh could be generated."));
                return;
            }

            Mesh renderMeshAsset = SaveMeshAsset(renderMeshPath, renderMesh);
            Mesh collisionMeshAsset = SaveMeshAsset(collisionMeshPath, collisionMesh);
            ConfigureBundledRootGeometry(bundleRootGo, renderMeshAsset, renderMaterial, collisionMeshAsset);

            MapMetaData meta = new MapMetaData
            {
                MapId = bundleMapId,
                Version = bundleVersion,
                BakeVersion = bakeVersion,
                BakedAtUtc = DateTime.UtcNow.ToString("O"),
                CellSize = bundleCellSize,
                MapCenterLocalPosition = bundleRootGo.transform.InverseTransformPoint(mapCenter.transform.position)
            };

            bundleRoot.SetMeta(meta);
            bundleRoot.SetModuleRecords(moduleRecords);
            bundleRoot.SetFlowField(flowField);
            bundleRoot.SetLoadAnimation(animationData);

            GameObject saved = PrefabUtility.SaveAsPrefabAsset(bundleRootGo, prefabPath, out bool success);
            UnityEngine.Object.DestroyImmediate(bundleRootGo);
            if (!success || saved == null)
            {
                ShowNotification(new GUIContent("Bundle failed: prefab save failed."));
                return;
            }

            if (bundleExportJson)
            {
                ExportBundleJson(jsonPath, meta, moduleRecords, flowField, animationData);
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            ShowNotification(new GUIContent($"Bundle complete: {prefabPath}"));
        }

        private void ConfigureBundledRootGeometry(GameObject root, Mesh renderMesh, Material renderMaterial, Mesh collisionMesh)
        {
            MeshFilter filter = root.GetComponent<MeshFilter>();
            if (filter == null)
            {
                filter = root.AddComponent<MeshFilter>();
            }
            filter.sharedMesh = renderMesh;

            MeshRenderer renderer = root.GetComponent<MeshRenderer>();
            if (renderer == null)
            {
                renderer = root.AddComponent<MeshRenderer>();
            }

            Material mat = renderMaterial != null ? renderMaterial : GetFallbackMaterial();
            renderer.sharedMaterials = mat != null ? new[] { mat } : Array.Empty<Material>();

            MeshCollider collider = root.GetComponent<MeshCollider>();
            if (collider == null)
            {
                collider = root.AddComponent<MeshCollider>();
            }
            collider.sharedMesh = collisionMesh;
            collider.cookingOptions = MeshColliderCookingOptions.EnableMeshCleaning |
                                      MeshColliderCookingOptions.WeldColocatedVertices |
                                      MeshColliderCookingOptions.CookForFasterSimulation;
        }

        private static Material GetFallbackMaterial()
        {
            Material builtIn = AssetDatabase.GetBuiltinExtraResource<Material>("Default-Material.mat");
            return builtIn;
        }

        private Mesh SaveMeshAsset(string meshAssetPath, Mesh mesh)
        {
            if (mesh == null)
            {
                return null;
            }

            string normalized = meshAssetPath.Replace('\\', '/');
            Mesh existing = AssetDatabase.LoadAssetAtPath<Mesh>(normalized);
            if (existing != null)
            {
                EditorUtility.CopySerialized(mesh, existing);
                UnityEngine.Object.DestroyImmediate(mesh);
                EditorUtility.SetDirty(existing);
                return existing;
            }

            mesh.name = Path.GetFileNameWithoutExtension(normalized);
            AssetDatabase.CreateAsset(mesh, normalized);
            return mesh;
        }

        private bool TryBuildMergedRenderMesh(List<MapModuleBase> modules, out Mesh mergedMesh, out Material firstMaterial)
        {
            mergedMesh = null;
            firstMaterial = null;

            List<Vector3> vertices = new List<Vector3>(8192);
            List<int> triangles = new List<int>(12288);
            HashSet<MapModuleBase> optimizedModules = new HashSet<MapModuleBase>();

            AppendOptimizedGroundGeometry(modules, bundleCellSize, vertices, triangles, optimizedModules);
            AppendOptimizedWallGeometry(modules, bundleCellSize, vertices, triangles, optimizedModules);

            for (int i = 0; i < modules.Count; i++)
            {
                MapModuleBase module = modules[i];
                if (module == null)
                {
                    continue;
                }

                if (optimizedModules.Contains(module))
                {
                    continue;
                }

                MeshFilter[] filters = module.GetComponentsInChildren<MeshFilter>(true);
                for (int j = 0; j < filters.Length; j++)
                {
                    MeshFilter filter = filters[j];
                    if (filter == null || filter.sharedMesh == null)
                    {
                        continue;
                    }

                    Renderer renderer = filter.GetComponent<Renderer>();
                    if (firstMaterial == null && renderer != null)
                    {
                        firstMaterial = renderer.sharedMaterial;
                    }

                    AppendMesh(filter.sharedMesh, filter.transform.localToWorldMatrix, vertices, triangles);
                }
            }

            if (triangles.Count < 3)
            {
                return false;
            }

            OptimizeRawGeometry(vertices, triangles, 0.0001f);
            mergedMesh = CreateMeshFromRaw(vertices, triangles, $"{bundleMapId}_RenderMesh");
            return mergedMesh != null;
        }

        private void AppendOptimizedGroundGeometry(List<MapModuleBase> modules, float cellSize, List<Vector3> vertices, List<int> triangles, HashSet<MapModuleBase> optimizedModules)
        {
            Dictionary<int, GroundLayerBuildData> layers = new Dictionary<int, GroundLayerBuildData>(16);
            for (int i = 0; i < modules.Count; i++)
            {
                if (!(modules[i] is GroundModuleComponent ground))
                {
                    continue;
                }

                if (!TryGetWorldBounds(ground.gameObject, out Bounds bounds))
                {
                    continue;
                }

                int layer = Mathf.RoundToInt(bounds.center.y / cellSize);
                if (!layers.TryGetValue(layer, out GroundLayerBuildData layerData))
                {
                    layerData = new GroundLayerBuildData();
                    layers.Add(layer, layerData);
                }

                layerData.modules.Add(ground);

                int minX = Mathf.FloorToInt(bounds.min.x / cellSize);
                int maxX = Mathf.CeilToInt(bounds.max.x / cellSize) - 1;
                int minZ = Mathf.FloorToInt(bounds.min.z / cellSize);
                int maxZ = Mathf.CeilToInt(bounds.max.z / cellSize) - 1;
                for (int z = minZ; z <= maxZ; z++)
                {
                    for (int x = minX; x <= maxX; x++)
                    {
                        Vector2Int key = new Vector2Int(x, z);
                        if (!layerData.cellHeight.TryGetValue(key, out MinMaxRange range))
                        {
                            range = default;
                        }

                        range.Encapsulate(bounds.min.y, bounds.max.y);
                        layerData.cellHeight[key] = range;
                    }
                }
            }

            foreach (KeyValuePair<int, GroundLayerBuildData> pair in layers)
            {
                Dictionary<Vector2Int, MinMaxRange> cellHeight = pair.Value.cellHeight;
                if (cellHeight.Count == 0)
                {
                    continue;
                }

                HashSet<Vector2Int> cells = new HashSet<Vector2Int>(cellHeight.Keys);
                List<CellRect> rects = DecomposeCells(cells);
                for (int i = 0; i < rects.Count; i++)
                {
                    CellRect rect = rects[i];
                    float minY = float.MaxValue;
                    float maxY = float.MinValue;

                    for (int z = rect.minZ; z <= rect.maxZ; z++)
                    {
                        for (int x = rect.minX; x <= rect.maxX; x++)
                        {
                            if (!cellHeight.TryGetValue(new Vector2Int(x, z), out MinMaxRange range) || !range.initialized)
                            {
                                continue;
                            }

                            if (range.min < minY) minY = range.min;
                            if (range.max > maxY) maxY = range.max;
                        }
                    }

                    if (!(minY < maxY))
                    {
                        minY = pair.Key * cellSize - cellSize * 0.5f;
                        maxY = pair.Key * cellSize + cellSize * 0.5f;
                    }

                    float xMin = rect.minX * cellSize;
                    float xMax = (rect.maxX + 1) * cellSize;
                    float zMin = rect.minZ * cellSize;
                    float zMax = (rect.maxZ + 1) * cellSize;
                    AppendBoxMinMax(xMin, xMax, minY, maxY, zMin, zMax, vertices, triangles);
                }

                foreach (MapModuleBase module in pair.Value.modules)
                {
                    optimizedModules.Add(module);
                }
            }
        }

        private void AppendOptimizedWallGeometry(List<MapModuleBase> modules, float cellSize, List<Vector3> vertices, List<int> triangles, HashSet<MapModuleBase> optimizedModules)
        {
            Dictionary<WallMergeKey, WallMergeGroup> groups = new Dictionary<WallMergeKey, WallMergeGroup>(32);
            for (int i = 0; i < modules.Count; i++)
            {
                if (!(modules[i] is WallModuleComponent wall))
                {
                    continue;
                }

                if (!TryGetWorldBounds(wall.gameObject, out Bounds bounds))
                {
                    continue;
                }

                Vector3 ext = bounds.extents;
                WallPlaneAxis axis = ext.x <= ext.z ? WallPlaneAxis.X : WallPlaneAxis.Z;
                float planeCoord = axis == WallPlaneAxis.X ? bounds.center.x : bounds.center.z;
                int planeCell = Mathf.RoundToInt(planeCoord / cellSize);
                int yaw90 = Mathf.RoundToInt(Mathf.Repeat(wall.transform.eulerAngles.y, 360f) / 90f) & 0x3;

                WallMergeKey key = new WallMergeKey(axis, planeCell, yaw90);
                if (!groups.TryGetValue(key, out WallMergeGroup group))
                {
                    group = new WallMergeGroup();
                    groups.Add(key, group);
                }

                group.modules.Add(wall);
                float normalMin = axis == WallPlaneAxis.X ? bounds.min.x : bounds.min.z;
                float normalMax = axis == WallPlaneAxis.X ? bounds.max.x : bounds.max.z;
                if (normalMin < group.normalMin) group.normalMin = normalMin;
                if (normalMax > group.normalMax) group.normalMax = normalMax;

                float longMin = axis == WallPlaneAxis.X ? bounds.min.z : bounds.min.x;
                float longMax = axis == WallPlaneAxis.X ? bounds.max.z : bounds.max.x;
                int minLong = Mathf.FloorToInt(longMin / cellSize);
                int maxLong = Mathf.CeilToInt(longMax / cellSize) - 1;
                int minY = Mathf.FloorToInt(bounds.min.y / cellSize);
                int maxY = Mathf.CeilToInt(bounds.max.y / cellSize) - 1;

                for (int y = minY; y <= maxY; y++)
                {
                    for (int l = minLong; l <= maxLong; l++)
                    {
                        group.longYCells.Add(new Vector2Int(l, y));
                    }
                }
            }

            foreach (KeyValuePair<WallMergeKey, WallMergeGroup> pair in groups)
            {
                WallMergeKey key = pair.Key;
                WallMergeGroup group = pair.Value;
                if (group.longYCells.Count == 0 || group.normalMin >= group.normalMax)
                {
                    continue;
                }

                List<CellRect> rects = DecomposeCells(group.longYCells);
                for (int i = 0; i < rects.Count; i++)
                {
                    CellRect rect = rects[i];
                    float yMin = rect.minZ * cellSize;
                    float yMax = (rect.maxZ + 1) * cellSize;
                    float longMin = rect.minX * cellSize;
                    float longMax = (rect.maxX + 1) * cellSize;

                    if (key.axis == WallPlaneAxis.X)
                    {
                        AppendBoxMinMax(group.normalMin, group.normalMax, yMin, yMax, longMin, longMax, vertices, triangles);
                    }
                    else
                    {
                        AppendBoxMinMax(longMin, longMax, yMin, yMax, group.normalMin, group.normalMax, vertices, triangles);
                    }
                }

                foreach (MapModuleBase module in group.modules)
                {
                    optimizedModules.Add(module);
                }
            }
        }

        private void AppendOptimizedSlopeGeometry(List<MapModuleBase> modules, float cellSize, List<Vector3> vertices, List<int> triangles, HashSet<MapModuleBase> optimizedModules)
        {
            List<SlopeModuleComponent> slopes = new List<SlopeModuleComponent>(64);
            for (int i = 0; i < modules.Count; i++)
            {
                if (modules[i] is SlopeModuleComponent slope)
                {
                    slopes.Add(slope);
                }
            }

            if (slopes.Count == 0)
            {
                return;
            }

            bool[] visited = new bool[slopes.Count];
            Dictionary<SlopeModuleComponent, HashSet<VertexKey>> vertexCache = new Dictionary<SlopeModuleComponent, HashSet<VertexKey>>(slopes.Count);
            for (int i = 0; i < slopes.Count; i++)
            {
                if (visited[i])
                {
                    continue;
                }

                List<SlopeModuleComponent> group = new List<SlopeModuleComponent>(8);
                Queue<int> q = new Queue<int>();
                q.Enqueue(i);
                visited[i] = true;

                while (q.Count > 0)
                {
                    int idx = q.Dequeue();
                    SlopeModuleComponent current = slopes[idx];
                    if (current == null)
                    {
                        continue;
                    }

                    group.Add(current);
                    for (int j = 0; j < slopes.Count; j++)
                    {
                        if (visited[j] || j == idx)
                        {
                            continue;
                        }

                        SlopeModuleComponent next = slopes[j];
                        if (next == null)
                        {
                            continue;
                        }

                        if (IsSlopeMergeNeighbor(current, next, vertexCache))
                        {
                            visited[j] = true;
                            q.Enqueue(j);
                        }
                    }
                }

                if (group.Count < 2)
                {
                    continue;
                }

                if (!TryAppendSlopeGroupAsPrism(group, cellSize, vertices, triangles))
                {
                    continue;
                }

                for (int k = 0; k < group.Count; k++)
                {
                    optimizedModules.Add(group[k]);
                }
            }
        }

        private bool IsSlopeMergeNeighbor(SlopeModuleComponent a, SlopeModuleComponent b, Dictionary<SlopeModuleComponent, HashSet<VertexKey>> vertexCache)
        {
            if (a == null || b == null)
            {
                return false;
            }

            if (Mathf.Abs(a.SlopeHeightStep - b.SlopeHeightStep) > 0.0001f)
            {
                return false;
            }

            Vector3 af = Vector3.ProjectOnPlane(a.transform.forward, Vector3.up).normalized;
            Vector3 bf = Vector3.ProjectOnPlane(b.transform.forward, Vector3.up).normalized;
            if (af.sqrMagnitude < 0.25f || bf.sqrMagnitude < 0.25f)
            {
                return false;
            }

            if (Vector3.Dot(af, bf) < 0.999f)
            {
                return false;
            }

            Vector3 delta = b.transform.position - a.transform.position;
            float along = Vector3.Dot(delta, af);
            float expectedRise = Mathf.Round(along / Mathf.Max(bundleCellSize, 0.0001f)) * a.SlopeHeightStep;
            float rise = b.transform.position.y - a.transform.position.y;
            float tolerance = Mathf.Max(0.05f, layerEpsilon * 2f);
            if (Mathf.Abs(rise - expectedRise) > tolerance && Mathf.Abs(rise) > tolerance)
            {
                return false;
            }

            HashSet<VertexKey> va = GetModuleVertexKeys(a, 0.01f, vertexCache);
            HashSet<VertexKey> vb = GetModuleVertexKeys(b, 0.01f, vertexCache);
            if (va.Count == 0 || vb.Count == 0)
            {
                return false;
            }

            HashSet<VertexKey> small = va.Count <= vb.Count ? va : vb;
            HashSet<VertexKey> large = va.Count <= vb.Count ? vb : va;
            foreach (VertexKey key in small)
            {
                if (large.Contains(key))
                {
                    return true;
                }
            }

            return false;
        }

        private HashSet<VertexKey> GetModuleVertexKeys(SlopeModuleComponent module, float epsilon, Dictionary<SlopeModuleComponent, HashSet<VertexKey>> cache)
        {
            if (cache.TryGetValue(module, out HashSet<VertexKey> keys))
            {
                return keys;
            }

            keys = new HashSet<VertexKey>();
            MeshFilter[] filters = module.GetComponentsInChildren<MeshFilter>(true);
            for (int i = 0; i < filters.Length; i++)
            {
                MeshFilter filter = filters[i];
                if (filter == null || filter.sharedMesh == null)
                {
                    continue;
                }

                Vector3[] verts = filter.sharedMesh.vertices;
                Matrix4x4 l2w = filter.transform.localToWorldMatrix;
                for (int v = 0; v < verts.Length; v++)
                {
                    keys.Add(new VertexKey(l2w.MultiplyPoint3x4(verts[v]), epsilon));
                }
            }

            cache[module] = keys;
            return keys;
        }

        private bool TryAppendSlopeGroupAsPrism(List<SlopeModuleComponent> group, float cellSize, List<Vector3> vertices, List<int> triangles)
        {
            if (group == null || group.Count < 2)
            {
                return false;
            }

            Vector3 forward = Vector3.ProjectOnPlane(group[0].transform.forward, Vector3.up).normalized;
            if (forward.sqrMagnitude < 0.25f)
            {
                return false;
            }
            Vector3 right = Vector3.Cross(Vector3.up, forward).normalized;

            float minR = float.MaxValue;
            float maxR = float.MinValue;
            float minF = float.MaxValue;
            float maxF = float.MinValue;
            float minY = float.MaxValue;
            float topStart = float.MinValue;
            float topEnd = float.MinValue;

            HashSet<Vector2Int> footprintCells = new HashSet<Vector2Int>();
            for (int i = 0; i < group.Count; i++)
            {
                if (!TryGetWorldBounds(group[i].gameObject, out Bounds b))
                {
                    return false;
                }

                Vector3[] corners = GetBoundsCorners(b);
                float moduleMinR = float.MaxValue;
                float moduleMaxR = float.MinValue;
                float moduleMinF = float.MaxValue;
                float moduleMaxF = float.MinValue;
                for (int c = 0; c < corners.Length; c++)
                {
                    Vector3 p = corners[c];
                    float r = Vector3.Dot(p, right);
                    float f = Vector3.Dot(p, forward);
                    if (r < minR) minR = r;
                    if (r > maxR) maxR = r;
                    if (f < minF) minF = f;
                    if (f > maxF) maxF = f;
                    if (r < moduleMinR) moduleMinR = r;
                    if (r > moduleMaxR) moduleMaxR = r;
                    if (f < moduleMinF) moduleMinF = f;
                    if (f > moduleMaxF) moduleMaxF = f;
                    if (p.y < minY) minY = p.y;
                }

                int minCellR = Mathf.FloorToInt(moduleMinR / cellSize);
                int maxCellR = Mathf.CeilToInt(moduleMaxR / cellSize) - 1;
                int minCellF = Mathf.FloorToInt(moduleMinF / cellSize);
                int maxCellF = Mathf.CeilToInt(moduleMaxF / cellSize) - 1;
                for (int f = minCellF; f <= maxCellF; f++)
                {
                    for (int r = minCellR; r <= maxCellR; r++)
                    {
                        footprintCells.Add(new Vector2Int(r, f));
                    }
                }
            }

            // Non-rectangular footprint falls back to original mesh merge.
            List<CellRect> footprintRects = DecomposeCells(footprintCells);
            if (footprintRects.Count != 1)
            {
                return false;
            }

            float fStartEpsilon = Mathf.Max(0.01f, cellSize * 0.35f);
            float fEndEpsilon = fStartEpsilon;
            for (int i = 0; i < group.Count; i++)
            {
                MeshFilter[] filters = group[i].GetComponentsInChildren<MeshFilter>(true);
                for (int j = 0; j < filters.Length; j++)
                {
                    MeshFilter filter = filters[j];
                    if (filter == null || filter.sharedMesh == null)
                    {
                        continue;
                    }

                    Vector3[] verts = filter.sharedMesh.vertices;
                    Matrix4x4 l2w = filter.transform.localToWorldMatrix;
                    for (int v = 0; v < verts.Length; v++)
                    {
                        Vector3 wp = l2w.MultiplyPoint3x4(verts[v]);
                        float f = Vector3.Dot(wp, forward);
                        if (Mathf.Abs(f - minF) <= fStartEpsilon && wp.y > topStart)
                        {
                            topStart = wp.y;
                        }
                        if (Mathf.Abs(f - maxF) <= fEndEpsilon && wp.y > topEnd)
                        {
                            topEnd = wp.y;
                        }
                    }
                }
            }

            if (!(topStart > minY + 0.001f) || !(topEnd > minY + 0.001f))
            {
                return false;
            }

            Vector3 b00 = right * minR + forward * minF + Vector3.up * minY;
            Vector3 b10 = right * maxR + forward * minF + Vector3.up * minY;
            Vector3 b11 = right * maxR + forward * maxF + Vector3.up * minY;
            Vector3 b01 = right * minR + forward * maxF + Vector3.up * minY;

            Vector3 t00 = right * minR + forward * minF + Vector3.up * topStart;
            Vector3 t10 = right * maxR + forward * minF + Vector3.up * topStart;
            Vector3 t11 = right * maxR + forward * maxF + Vector3.up * topEnd;
            Vector3 t01 = right * minR + forward * maxF + Vector3.up * topEnd;

            AppendQuad(t00, t10, t11, t01, vertices, triangles); // sloped top
            AppendQuad(b00, b01, b11, b10, vertices, triangles); // bottom
            AppendQuad(b00, t00, t01, b01, vertices, triangles); // left
            AppendQuad(b10, b11, t11, t10, vertices, triangles); // right
            AppendQuad(b00, b10, t10, t00, vertices, triangles); // start
            AppendQuad(b01, t01, t11, b11, vertices, triangles); // end
            return true;
        }

        private bool TryBuildMergedCollisionMesh(List<MapModuleBase> modules, out Mesh mergedMesh)
        {
            mergedMesh = null;

            List<Vector3> vertices = new List<Vector3>(8192);
            List<int> triangles = new List<int>(12288);
            HashSet<MapModuleBase> optimizedModules = new HashSet<MapModuleBase>();

            AppendOptimizedGroundGeometry(modules, bundleCellSize, vertices, triangles, optimizedModules);
            AppendOptimizedWallGeometry(modules, bundleCellSize, vertices, triangles, optimizedModules);

            for (int i = 0; i < modules.Count; i++)
            {
                MapModuleBase module = modules[i];
                if (module == null)
                {
                    continue;
                }

                if (optimizedModules.Contains(module))
                {
                    continue;
                }

                Collider source = module.SourceCollider;
                if (source == null)
                {
                    if (TryGetWorldBounds(module.gameObject, out Bounds fallbackBounds))
                    {
                        AppendBoxFromBounds(fallbackBounds, vertices, triangles);
                    }
                    continue;
                }

                if (source is MeshCollider meshCollider && meshCollider.sharedMesh != null)
                {
                    AppendMesh(meshCollider.sharedMesh, meshCollider.transform.localToWorldMatrix, vertices, triangles);
                }
                else if (source is BoxCollider box)
                {
                    AppendBoxCollider(box, vertices, triangles);
                }
                else
                {
                    Bounds b = source.bounds;
                    AppendBoxFromBounds(b, vertices, triangles);
                }
            }

            if (triangles.Count < 3)
            {
                return false;
            }

            OptimizeRawGeometry(vertices, triangles, 0.0001f);
            mergedMesh = CreateMeshFromRaw(vertices, triangles, $"{bundleMapId}_CollisionMesh");
            return mergedMesh != null;
        }

        private static Mesh CreateMeshFromRaw(List<Vector3> vertices, List<int> triangles, string meshName)
        {
            if (vertices == null || triangles == null || triangles.Count < 3)
            {
                return null;
            }

            Mesh mesh = new Mesh
            {
                name = meshName,
                indexFormat = vertices.Count > ushort.MaxValue ? IndexFormat.UInt32 : IndexFormat.UInt16
            };

            mesh.SetVertices(vertices);
            mesh.SetTriangles(triangles, 0, true);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            MeshUtility.Optimize(mesh);
            mesh.UploadMeshData(false);
            return mesh;
        }

        private static void OptimizeRawGeometry(List<Vector3> vertices, List<int> triangles, float weldEpsilon)
        {
            Dictionary<VertexKey, int> unique = new Dictionary<VertexKey, int>(vertices.Count);
            List<Vector3> newVertices = new List<Vector3>(vertices.Count);
            int[] remap = new int[vertices.Count];

            for (int i = 0; i < vertices.Count; i++)
            {
                VertexKey key = new VertexKey(vertices[i], weldEpsilon);
                if (!unique.TryGetValue(key, out int idx))
                {
                    idx = newVertices.Count;
                    newVertices.Add(vertices[i]);
                    unique.Add(key, idx);
                }

                remap[i] = idx;
            }

            HashSet<FaceKey> faces = new HashSet<FaceKey>(triangles.Count / 3);
            List<int> newTriangles = new List<int>(triangles.Count);
            for (int i = 0; i + 2 < triangles.Count; i += 3)
            {
                int a = remap[triangles[i]];
                int b = remap[triangles[i + 1]];
                int c = remap[triangles[i + 2]];
                if (a == b || b == c || a == c)
                {
                    continue;
                }

                FaceKey face = new FaceKey(a, b, c);
                if (!faces.Add(face))
                {
                    continue;
                }

                newTriangles.Add(a);
                newTriangles.Add(b);
                newTriangles.Add(c);
            }

            vertices.Clear();
            vertices.AddRange(newVertices);
            triangles.Clear();
            triangles.AddRange(newTriangles);
        }

        private static void AppendMesh(Mesh mesh, Matrix4x4 l2w, List<Vector3> vertices, List<int> triangles)
        {
            if (mesh == null)
            {
                return;
            }

            Vector3[] srcVertices = mesh.vertices;
            int vertexStart = vertices.Count;
            for (int i = 0; i < srcVertices.Length; i++)
            {
                vertices.Add(l2w.MultiplyPoint3x4(srcVertices[i]));
            }

            int subMeshCount = mesh.subMeshCount;
            for (int s = 0; s < subMeshCount; s++)
            {
                int[] srcTriangles = mesh.GetTriangles(s);
                for (int i = 0; i < srcTriangles.Length; i++)
                {
                    triangles.Add(vertexStart + srcTriangles[i]);
                }
            }
        }

        private static void AppendBoxFromBounds(Bounds b, List<Vector3> vertices, List<int> triangles)
        {
            Vector3 c = b.center;
            Vector3 e = b.extents;
            Vector3[] corners =
            {
                new Vector3(c.x - e.x, c.y - e.y, c.z - e.z),
                new Vector3(c.x + e.x, c.y - e.y, c.z - e.z),
                new Vector3(c.x + e.x, c.y + e.y, c.z - e.z),
                new Vector3(c.x - e.x, c.y + e.y, c.z - e.z),
                new Vector3(c.x - e.x, c.y - e.y, c.z + e.z),
                new Vector3(c.x + e.x, c.y - e.y, c.z + e.z),
                new Vector3(c.x + e.x, c.y + e.y, c.z + e.z),
                new Vector3(c.x - e.x, c.y + e.y, c.z + e.z)
            };
            AppendBoxByVertices(corners, vertices, triangles);
        }

        private static void AppendBoxCollider(BoxCollider box, List<Vector3> vertices, List<int> triangles)
        {
            Transform t = box.transform;
            Vector3 c = box.center;
            Vector3 e = box.size * 0.5f;
            Vector3[] corners =
            {
                t.TransformPoint(new Vector3(c.x - e.x, c.y - e.y, c.z - e.z)),
                t.TransformPoint(new Vector3(c.x + e.x, c.y - e.y, c.z - e.z)),
                t.TransformPoint(new Vector3(c.x + e.x, c.y + e.y, c.z - e.z)),
                t.TransformPoint(new Vector3(c.x - e.x, c.y + e.y, c.z - e.z)),
                t.TransformPoint(new Vector3(c.x - e.x, c.y - e.y, c.z + e.z)),
                t.TransformPoint(new Vector3(c.x + e.x, c.y - e.y, c.z + e.z)),
                t.TransformPoint(new Vector3(c.x + e.x, c.y + e.y, c.z + e.z)),
                t.TransformPoint(new Vector3(c.x - e.x, c.y + e.y, c.z + e.z))
            };
            AppendBoxByVertices(corners, vertices, triangles);
        }

        private static void AppendBoxByVertices(Vector3[] corners, List<Vector3> vertices, List<int> triangles)
        {
            int start = vertices.Count;
            for (int i = 0; i < corners.Length; i++)
            {
                vertices.Add(corners[i]);
            }

            int[] idx =
            {
                0, 2, 1, 0, 3, 2, // back
                4, 5, 6, 4, 6, 7, // front
                0, 1, 5, 0, 5, 4, // bottom
                2, 3, 7, 2, 7, 6, // top
                1, 2, 6, 1, 6, 5, // right
                0, 4, 7, 0, 7, 3  // left
            };
            for (int i = 0; i < idx.Length; i++)
            {
                triangles.Add(start + idx[i]);
            }
        }

        private static void AppendBoxMinMax(float xMin, float xMax, float yMin, float yMax, float zMin, float zMax, List<Vector3> vertices, List<int> triangles)
        {
            Vector3[] corners =
            {
                new Vector3(xMin, yMin, zMin),
                new Vector3(xMax, yMin, zMin),
                new Vector3(xMax, yMax, zMin),
                new Vector3(xMin, yMax, zMin),
                new Vector3(xMin, yMin, zMax),
                new Vector3(xMax, yMin, zMax),
                new Vector3(xMax, yMax, zMax),
                new Vector3(xMin, yMax, zMax)
            };
            AppendBoxByVertices(corners, vertices, triangles);
        }

        private static void AppendQuad(Vector3 a, Vector3 b, Vector3 c, Vector3 d, List<Vector3> vertices, List<int> triangles)
        {
            int start = vertices.Count;
            vertices.Add(a);
            vertices.Add(b);
            vertices.Add(c);
            vertices.Add(d);

            triangles.Add(start + 0);
            triangles.Add(start + 1);
            triangles.Add(start + 2);
            triangles.Add(start + 0);
            triangles.Add(start + 2);
            triangles.Add(start + 3);
        }

        private static Vector3[] GetBoundsCorners(Bounds b)
        {
            Vector3 c = b.center;
            Vector3 e = b.extents;
            return new[]
            {
                new Vector3(c.x - e.x, c.y - e.y, c.z - e.z),
                new Vector3(c.x + e.x, c.y - e.y, c.z - e.z),
                new Vector3(c.x + e.x, c.y + e.y, c.z - e.z),
                new Vector3(c.x - e.x, c.y + e.y, c.z - e.z),
                new Vector3(c.x - e.x, c.y - e.y, c.z + e.z),
                new Vector3(c.x + e.x, c.y - e.y, c.z + e.z),
                new Vector3(c.x + e.x, c.y + e.y, c.z + e.z),
                new Vector3(c.x - e.x, c.y + e.y, c.z + e.z)
            };
        }

        private List<MapModuleBase> CopyModulesToBundle(List<MapModuleBase> sourceModules, Transform modulesParent)
        {
            List<MapModuleBase> copied = new List<MapModuleBase>(sourceModules.Count);
            for (int i = 0; i < sourceModules.Count; i++)
            {
                MapModuleBase source = sourceModules[i];
                if (source == null)
                {
                    continue;
                }

                GameObject clone = PrefabUtility.InstantiatePrefab(source.gameObject) as GameObject;
                if (clone == null)
                {
                    clone = UnityEngine.Object.Instantiate(source.gameObject);
                }

                clone.name = source.gameObject.name;
                clone.transform.SetParent(modulesParent, true);
                clone.transform.position = source.transform.position;
                clone.transform.rotation = source.transform.rotation;
                clone.transform.localScale = source.transform.localScale;

                MapModuleBase copiedModule = clone.GetComponent<MapModuleBase>();
                if (copiedModule == null)
                {
                    copiedModule = clone.GetComponentInChildren<MapModuleBase>(true);
                }

                if (copiedModule == null)
                {
                    UnityEngine.Object.DestroyImmediate(clone);
                    continue;
                }

                if (string.IsNullOrEmpty(copiedModule.ModuleId))
                {
                    copiedModule.GenerateNewModuleId();
                }
                copiedModule.EnsureSourceCollider();
                copiedModule.RefreshLocalBounds();
                copied.Add(copiedModule);
            }

            return copied;
        }

        private static void CopyMapCenterToBundle(MapCenterComponent source, Transform spawnParent)
        {
            if (source == null || spawnParent == null)
            {
                return;
            }

            GameObject clone = UnityEngine.Object.Instantiate(source.gameObject);
            clone.name = source.gameObject.name;
            clone.transform.SetParent(spawnParent, true);
            clone.transform.position = source.transform.position;
            clone.transform.rotation = source.transform.rotation;
            clone.transform.localScale = source.transform.localScale;
        }

        private List<MapBundleModuleRecord> BuildModuleRecords(List<MapModuleBase> copiedModules, Transform bundleRoot)
        {
            List<MapBundleModuleRecord> records = new List<MapBundleModuleRecord>(copiedModules.Count);
            for (int i = 0; i < copiedModules.Count; i++)
            {
                MapModuleBase module = copiedModules[i];
                if (module == null)
                {
                    continue;
                }

                float resistance = 1f;
                bool isWalkable = true;
                float stepHeight = 0f;
                float stepDepth = 0f;
                float slopeStep = 0f;
                float wallHeight = 0f;

                if (module is GroundModuleComponent ground)
                {
                    resistance = Mathf.Max(0f, ground.MoveResistance);
                    isWalkable = ground.IsWalkable;
                }
                else if (module is SlopeModuleComponent slope)
                {
                    resistance = Mathf.Max(0f, slope.MoveResistance);
                    isWalkable = slope.IsWalkable;
                    slopeStep = slope.SlopeHeightStep;
                }
                else if (module is StairModuleComponent stair)
                {
                    isWalkable = stair.IsWalkable;
                    stepHeight = stair.StepHeight;
                    stepDepth = stair.StepDepth;
                }
                else if (module is WallModuleComponent wall)
                {
                    isWalkable = false;
                    wallHeight = wall.PseudoInfiniteHeight;
                }

                MapBundleModuleRecord record = new MapBundleModuleRecord
                {
                    ModuleId = module.ModuleId,
                    Category = module.Category,
                    LocalPosition = bundleRoot.InverseTransformPoint(module.transform.position),
                    LocalEulerAngles = module.transform.eulerAngles,
                    LocalScale = module.transform.localScale,
                    MoveResistance = resistance,
                    IsWalkable = isWalkable,
                    StepHeight = stepHeight,
                    StepDepth = stepDepth,
                    SlopeHeightStep = slopeStep,
                    WallPseudoInfiniteHeight = wallHeight
                };
                records.Add(record);
            }

            return records;
        }

        private MapLoadAnimationData BuildLoadAnimationData(List<MapModuleBase> copiedModules, Vector3 centerWorldPos)
        {
            MapLoadAnimationData data = new MapLoadAnimationData
            {
                DelaySpan = bundleDelaySpan,
                BaseRiseHeight = bundleBaseRiseHeight,
                MinDuration = Mathf.Max(0.01f, bundleMinDuration),
                MaxDuration = Mathf.Max(bundleMinDuration, bundleMaxDuration),
                Entries = new List<MapLoadAnimationEntry>(copiedModules.Count)
            };

            float maxDistance = 0f;
            for (int i = 0; i < copiedModules.Count; i++)
            {
                if (copiedModules[i] == null)
                {
                    continue;
                }

                Vector3 c = copiedModules[i].transform.position;
                float d = Vector2.Distance(new Vector2(c.x, c.z), new Vector2(centerWorldPos.x, centerWorldPos.z));
                if (d > maxDistance)
                {
                    maxDistance = d;
                }
            }

            for (int i = 0; i < copiedModules.Count; i++)
            {
                MapModuleBase module = copiedModules[i];
                if (module == null)
                {
                    continue;
                }

                Vector3 c = module.transform.position;
                float d = Vector2.Distance(new Vector2(c.x, c.z), new Vector2(centerWorldPos.x, centerWorldPos.z));
                float distance01 = maxDistance > 1e-6f ? Mathf.Clamp01(d / maxDistance) : 0f;
                float delay = (1f - distance01) * bundleDelaySpan;
                float duration = Mathf.Lerp(bundleMaxDuration, bundleMinDuration, distance01);
                float rise = -(bundleBaseRiseHeight + GetRiseOffset(module.Category));

                data.Entries.Add(new MapLoadAnimationEntry
                {
                    ModuleId = module.ModuleId,
                    Category = module.Category,
                    Delay = delay,
                    RiseFromY = rise,
                    Duration = duration,
                    DistanceToCenter = d
                });
            }

            data.Entries.Sort((a, b) => a.Delay.CompareTo(b.Delay));
            return data;
        }

        private float GetRiseOffset(MapModuleCategory category)
        {
            switch (category)
            {
                case MapModuleCategory.Ground:
                    return bundleGroundRiseOffset;
                case MapModuleCategory.Slope:
                    return bundleSlopeRiseOffset;
                case MapModuleCategory.Stair:
                    return bundleStairRiseOffset;
                case MapModuleCategory.Wall:
                    return bundleWallRiseOffset;
                default:
                    return 0f;
            }
        }

        private FlowFieldBakeData BuildFlowFieldBakeData(List<MapModuleBase> modules, float cellSize, uint bakeVersion)
        {
            Bounds totalBounds = new Bounds(Vector3.zero, Vector3.one);
            bool hasBounds = false;

            for (int i = 0; i < modules.Count; i++)
            {
                if (modules[i] == null)
                {
                    continue;
                }

                if (!TryGetWorldBounds(modules[i].gameObject, out Bounds b))
                {
                    continue;
                }

                if (!hasBounds)
                {
                    totalBounds = b;
                    hasBounds = true;
                }
                else
                {
                    totalBounds.Encapsulate(b);
                }
            }

            float margin = cellSize;
            int originX = Mathf.FloorToInt((totalBounds.min.x - margin) / cellSize);
            int originY = Mathf.FloorToInt((totalBounds.min.z - margin) / cellSize);
            int maxCellX = Mathf.CeilToInt((totalBounds.max.x + margin) / cellSize) - 1;
            int maxCellY = Mathf.CeilToInt((totalBounds.max.z + margin) / cellSize) - 1;
            int width = Mathf.Max(1, maxCellX - originX + 1);
            int height = Mathf.Max(1, maxCellY - originY + 1);

            int len = width * height;
            byte[] walkable = new byte[len];
            byte[] blocked = new byte[len];
            ushort[] cost = new ushort[len];
            float[] heights = new float[len];
            for (int i = 0; i < len; i++)
            {
                cost[i] = 1000;
            }

            for (int i = 0; i < modules.Count; i++)
            {
                MapModuleBase module = modules[i];
                if (module == null)
                {
                    continue;
                }

                if (!TryGetWorldBounds(module.gameObject, out Bounds bounds))
                {
                    continue;
                }

                bool isWall = module is WallModuleComponent;
                bool isWalkableModule = false;
                float resistance = 1f;

                if (!isWall)
                {
                    if (module is GroundModuleComponent ground)
                    {
                        isWalkableModule = ground.IsWalkable;
                        resistance = Mathf.Max(1f, ground.MoveResistance);
                    }
                    else if (module is SlopeModuleComponent slope)
                    {
                        isWalkableModule = slope.IsWalkable;
                        resistance = Mathf.Max(1f, slope.MoveResistance);
                    }
                    else if (module is StairModuleComponent stair)
                    {
                        isWalkableModule = stair.IsWalkable;
                    }
                }

                int minX = Mathf.FloorToInt(bounds.min.x / cellSize);
                int maxX = Mathf.CeilToInt(bounds.max.x / cellSize) - 1;
                int minY = Mathf.FloorToInt(bounds.min.z / cellSize);
                int maxY = Mathf.CeilToInt(bounds.max.z / cellSize) - 1;
                for (int y = minY; y <= maxY; y++)
                {
                    for (int x = minX; x <= maxX; x++)
                    {
                        int index = ToGridIndex(x, y, originX, originY, width, height);
                        if (index < 0)
                        {
                            continue;
                        }

                        if (isWall)
                        {
                            blocked[index] = 1;
                            walkable[index] = 0;
                            continue;
                        }

                        if (!isWalkableModule)
                        {
                            continue;
                        }

                        walkable[index] = 1;
                        ushort moduleCost = (ushort)Mathf.Clamp(Mathf.RoundToInt(resistance * 1000f), 1000, ushort.MaxValue);
                        if (moduleCost > cost[index])
                        {
                            cost[index] = moduleCost;
                        }
                        if (bounds.center.y > heights[index])
                        {
                            heights[index] = bounds.center.y;
                        }
                    }
                }
            }

            for (int i = 0; i < len; i++)
            {
                if (blocked[i] != 0)
                {
                    walkable[i] = 0;
                }
            }

            return new FlowFieldBakeData
            {
                CellSize = cellSize,
                OriginCellX = originX,
                OriginCellY = originY,
                Width = width,
                Height = height,
                WalkableMask = walkable,
                BlockedByWallMask = blocked,
                CostField = cost,
                HeightField = heights,
                BakeVersion = bakeVersion
            };
        }

        private int ToGridIndex(int cellX, int cellY, int originX, int originY, int width, int height)
        {
            int x = cellX - originX;
            int y = cellY - originY;
            if (x < 0 || x >= width || y < 0 || y >= height)
            {
                return -1;
            }
            return y * width + x;
        }

        private void BuildOptimizedCollision(Transform optimizedRoot, List<MapModuleBase> sourceModules, float cellSize)
        {
            List<MapModuleBase> groundModules = new List<MapModuleBase>(64);
            List<MapModuleBase> wallModules = new List<MapModuleBase>(64);
            List<MapModuleBase> slopeModules = new List<MapModuleBase>(64);
            List<MapModuleBase> stairModules = new List<MapModuleBase>(64);

            for (int i = 0; i < sourceModules.Count; i++)
            {
                MapModuleBase module = sourceModules[i];
                if (module == null)
                {
                    continue;
                }

                if (module is GroundModuleComponent)
                {
                    groundModules.Add(module);
                }
                else if (module is WallModuleComponent)
                {
                    wallModules.Add(module);
                }
                else if (module is SlopeModuleComponent)
                {
                    slopeModules.Add(module);
                }
                else if (module is StairModuleComponent)
                {
                    stairModules.Add(module);
                }
            }

            BuildGroundOrWallOptimized("Ground", optimizedRoot, groundModules, cellSize, false);
            BuildGroundOrWallOptimized("Wall", optimizedRoot, wallModules, cellSize, true);
            BuildContinuousOptimized("Slope", optimizedRoot, slopeModules, false);
            BuildContinuousOptimized("Stair", optimizedRoot, stairModules, true);
        }

        private void BuildContinuousOptimized(string groupName, Transform root, List<MapModuleBase> modules, bool isStair)
        {
            if (modules.Count == 0)
            {
                return;
            }

            GameObject groupNode = new GameObject(groupName + "_Optimized");
            groupNode.transform.SetParent(root, false);

            bool[] visited = new bool[modules.Count];
            int optimizedIndex = 0;
            for (int i = 0; i < modules.Count; i++)
            {
                if (visited[i] || modules[i] == null)
                {
                    continue;
                }

                List<MapModuleBase> component = new List<MapModuleBase>(8);
                Queue<int> q = new Queue<int>();
                q.Enqueue(i);
                visited[i] = true;

                while (q.Count > 0)
                {
                    int cur = q.Dequeue();
                    MapModuleBase curModule = modules[cur];
                    if (curModule == null)
                    {
                        continue;
                    }

                    component.Add(curModule);
                    for (int j = 0; j < modules.Count; j++)
                    {
                        if (visited[j] || modules[j] == null || j == cur)
                        {
                            continue;
                        }

                        if (IsContinuousNeighbor(curModule, modules[j], isStair))
                        {
                            visited[j] = true;
                            q.Enqueue(j);
                        }
                    }
                }

                // Only optimize continuous groups with more than one module.
                if (component.Count < 2)
                {
                    continue;
                }

                bool has = false;
                Bounds merged = new Bounds();
                for (int k = 0; k < component.Count; k++)
                {
                    if (!TryGetWorldBounds(component[k].gameObject, out Bounds b))
                    {
                        continue;
                    }

                    if (!has)
                    {
                        merged = b;
                        has = true;
                    }
                    else
                    {
                        merged.Encapsulate(b);
                    }
                }

                if (!has)
                {
                    continue;
                }

                GameObject boxGo = new GameObject($"{groupName}_Continuous_{optimizedIndex++}");
                boxGo.transform.SetParent(groupNode.transform, false);
                boxGo.transform.position = merged.center;
                BoxCollider box = boxGo.AddComponent<BoxCollider>();
                box.size = merged.size;
                box.center = Vector3.zero;
            }
        }

        private bool IsContinuousNeighbor(MapModuleBase a, MapModuleBase b, bool isStair)
        {
            if (a == null || b == null)
            {
                return false;
            }

            if (!TryGetWorldBounds(a.gameObject, out Bounds ba) || !TryGetWorldBounds(b.gameObject, out Bounds bb))
            {
                return false;
            }

            float dx = Mathf.Max(0f, Mathf.Max(bb.min.x - ba.max.x, ba.min.x - bb.max.x));
            float dz = Mathf.Max(0f, Mathf.Max(bb.min.z - ba.max.z, ba.min.z - bb.max.z));
            bool touchXZ = dx <= snapEpsilon && dz <= snapEpsilon;
            if (!touchXZ)
            {
                return false;
            }

            if (Mathf.Abs(a.transform.position.y - b.transform.position.y) > Mathf.Max(layerEpsilon, bundleCellSize))
            {
                return false;
            }

            if (isStair)
            {
                StairModuleComponent sa = a as StairModuleComponent;
                StairModuleComponent sb = b as StairModuleComponent;
                if (sa == null || sb == null)
                {
                    return false;
                }
                if (Mathf.Abs(sa.StepHeight - sb.StepHeight) > 0.01f)
                {
                    return false;
                }
                return Vector3.Dot(sa.transform.forward.normalized, sb.transform.forward.normalized) >= 0.95f;
            }

            return Vector3.Dot(a.transform.up.normalized, b.transform.up.normalized) >= 0.98f;
        }

        private void BuildGroundOrWallOptimized(string groupName, Transform root, List<MapModuleBase> modules, float cellSize, bool isWall)
        {
            if (modules.Count == 0)
            {
                return;
            }

            GameObject group = new GameObject(groupName + "_Optimized");
            group.transform.SetParent(root, false);

            Dictionary<int, HashSet<Vector2Int>> layerCells = new Dictionary<int, HashSet<Vector2Int>>(32);
            float maxWallHeight = 1000f;

            for (int i = 0; i < modules.Count; i++)
            {
                MapModuleBase module = modules[i];
                if (module == null || !TryGetWorldBounds(module.gameObject, out Bounds bounds))
                {
                    continue;
                }

                int layer = Mathf.RoundToInt(bounds.center.y / cellSize);
                if (!layerCells.TryGetValue(layer, out HashSet<Vector2Int> cells))
                {
                    cells = new HashSet<Vector2Int>();
                    layerCells.Add(layer, cells);
                }

                int minX = Mathf.FloorToInt(bounds.min.x / cellSize);
                int maxX = Mathf.CeilToInt(bounds.max.x / cellSize) - 1;
                int minZ = Mathf.FloorToInt(bounds.min.z / cellSize);
                int maxZ = Mathf.CeilToInt(bounds.max.z / cellSize) - 1;
                for (int z = minZ; z <= maxZ; z++)
                {
                    for (int x = minX; x <= maxX; x++)
                    {
                        cells.Add(new Vector2Int(x, z));
                    }
                }

                if (isWall && module is WallModuleComponent wall && wall.PseudoInfiniteHeight > maxWallHeight)
                {
                    maxWallHeight = wall.PseudoInfiniteHeight;
                }
            }

            int rectIndex = 0;
            foreach (KeyValuePair<int, HashSet<Vector2Int>> pair in layerCells)
            {
                int layer = pair.Key;
                List<CellRect> rects = DecomposeCells(pair.Value);
                for (int i = 0; i < rects.Count; i++)
                {
                    CellRect r = rects[i];
                    float sizeX = (r.maxX - r.minX + 1) * cellSize;
                    float sizeZ = (r.maxZ - r.minZ + 1) * cellSize;
                    float centerX = (r.minX + r.maxX + 1) * 0.5f * cellSize;
                    float centerZ = (r.minZ + r.maxZ + 1) * 0.5f * cellSize;

                    float sizeY = isWall ? maxWallHeight : cellSize;
                    float centerY = isWall
                        ? layer * cellSize + (sizeY * 0.5f)
                        : layer * cellSize;

                    GameObject boxGo = new GameObject($"{groupName}_Rect_{rectIndex++}");
                    boxGo.transform.SetParent(group.transform, false);
                    boxGo.transform.position = new Vector3(centerX, centerY, centerZ);
                    BoxCollider box = boxGo.AddComponent<BoxCollider>();
                    box.size = new Vector3(sizeX, sizeY, sizeZ);
                    box.center = Vector3.zero;
                }
            }
        }

        private List<CellRect> DecomposeCells(HashSet<Vector2Int> inputCells)
        {
            List<CellRect> output = new List<CellRect>(64);
            if (inputCells == null || inputCells.Count == 0)
            {
                return output;
            }

            int minX = int.MaxValue;
            int maxX = int.MinValue;
            int minZ = int.MaxValue;
            int maxZ = int.MinValue;
            foreach (Vector2Int cell in inputCells)
            {
                if (cell.x < minX) minX = cell.x;
                if (cell.x > maxX) maxX = cell.x;
                if (cell.y < minZ) minZ = cell.y;
                if (cell.y > maxZ) maxZ = cell.y;
            }

            int width = maxX - minX + 1;
            int height = maxZ - minZ + 1;
            bool[,] grid = new bool[height, width];
            foreach (Vector2Int cell in inputCells)
            {
                grid[cell.y - minZ, cell.x - minX] = true;
            }

            for (int z = 0; z < height; z++)
            {
                for (int x = 0; x < width; x++)
                {
                    if (!grid[z, x])
                    {
                        continue;
                    }

                    int rectWidth = 1;
                    while (x + rectWidth < width && grid[z, x + rectWidth])
                    {
                        rectWidth++;
                    }

                    int rectHeight = 1;
                    bool canGrow = true;
                    while (z + rectHeight < height && canGrow)
                    {
                        for (int k = 0; k < rectWidth; k++)
                        {
                            if (!grid[z + rectHeight, x + k])
                            {
                                canGrow = false;
                                break;
                            }
                        }
                        if (canGrow)
                        {
                            rectHeight++;
                        }
                    }

                    for (int dz = 0; dz < rectHeight; dz++)
                    {
                        for (int dx = 0; dx < rectWidth; dx++)
                        {
                            grid[z + dz, x + dx] = false;
                        }
                    }

                    output.Add(new CellRect
                    {
                        minX = minX + x,
                        maxX = minX + x + rectWidth - 1,
                        minZ = minZ + z,
                        maxZ = minZ + z + rectHeight - 1
                    });
                }
            }

            return output;
        }

        private string NormalizeAssetFolder(string folderAssetPath)
        {
            string folder = string.IsNullOrWhiteSpace(folderAssetPath) ? "Assets/Data/MapBundles" : folderAssetPath.Trim();
            folder = folder.Replace('\\', '/');
            while (folder.EndsWith("/", StringComparison.Ordinal))
            {
                folder = folder.Substring(0, folder.Length - 1);
            }
            if (!folder.StartsWith("Assets", StringComparison.Ordinal))
            {
                folder = "Assets/Data/MapBundles";
            }
            return folder;
        }

        private bool EnsureAssetFolder(string folderAssetPath)
        {
            string normalized = NormalizeAssetFolder(folderAssetPath);
            if (!normalized.StartsWith("Assets", StringComparison.Ordinal))
            {
                return false;
            }

            string[] parts = normalized.Split('/');
            string current = "Assets";
            for (int i = 1; i < parts.Length; i++)
            {
                string next = $"{current}/{parts[i]}";
                if (!AssetDatabase.IsValidFolder(next))
                {
                    AssetDatabase.CreateFolder(current, parts[i]);
                }
                current = next;
            }
            return true;
        }

        private static string AssetPathToAbsolutePath(string assetPath)
        {
            string projectRoot = Path.GetFullPath(Path.Combine(Application.dataPath, ".."));
            string relative = assetPath.Replace('/', Path.DirectorySeparatorChar);
            return Path.Combine(projectRoot, relative);
        }

        private void ExportBundleJson(string jsonAssetPath, MapMetaData meta, List<MapBundleModuleRecord> records, FlowFieldBakeData flowField, MapLoadAnimationData loadAnimation)
        {
            MapBundleJsonDump dump = new MapBundleJsonDump
            {
                mapMeta = meta,
                moduleRecords = records,
                flowFieldBakeData = flowField,
                loadAnimationData = loadAnimation
            };

            string json = JsonUtility.ToJson(dump, true);
            string absolutePath = AssetPathToAbsolutePath(jsonAssetPath);
            string dir = Path.GetDirectoryName(absolutePath);
            if (!Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }
            File.WriteAllText(absolutePath, json, new UTF8Encoding(false));
            AssetDatabase.ImportAsset(jsonAssetPath);
        }
    }
}
#endif
