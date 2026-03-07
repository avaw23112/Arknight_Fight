#if UNITY_EDITOR
using Core.Core.Map;
using UnityEditor;
using UnityEngine;

namespace Editor
{
    [CustomEditor(typeof(MapBundleRoot))]
    public sealed class MapBundleRootEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            MapBundleRoot root = (MapBundleRoot)target;
            if (root == null)
            {
                return;
            }

            MapMetaData meta = root.MapMeta ?? new MapMetaData();
            FlowFieldBakeData flow = root.FlowFieldBakeData ?? new FlowFieldBakeData();
            MapLoadAnimationData anim = root.LoadAnimationData ?? new MapLoadAnimationData();

            EditorGUILayout.LabelField("Map Bundle", EditorStyles.boldLabel);
            EditorGUILayout.LabelField("Map Id", string.IsNullOrEmpty(meta.MapId) ? "<empty>" : meta.MapId);
            EditorGUILayout.LabelField("Version", meta.Version.ToString());
            EditorGUILayout.LabelField("Bake Version", meta.BakeVersion.ToString());
            EditorGUILayout.LabelField("Baked At (UTC)", string.IsNullOrEmpty(meta.BakedAtUtc) ? "<empty>" : meta.BakedAtUtc);
            EditorGUILayout.LabelField("Cell Size", meta.CellSize.ToString("0.###"));
            EditorGUILayout.Vector3Field("Center Local", meta.MapCenterLocalPosition);

            EditorGUILayout.Space(4f);
            EditorGUILayout.LabelField("Data Stats", EditorStyles.boldLabel);
            EditorGUILayout.LabelField("Module Records", (root.ModuleRecords?.Count ?? 0).ToString());
            EditorGUILayout.LabelField("Flow Grid", $"{flow.Width} x {flow.Height} ({flow.Length})");
            EditorGUILayout.LabelField("WalkableMask", flow.WalkableMask?.Length.ToString() ?? "0");
            EditorGUILayout.LabelField("BlockedByWallMask", flow.BlockedByWallMask?.Length.ToString() ?? "0");
            EditorGUILayout.LabelField("CostField", flow.CostField?.Length.ToString() ?? "0");
            EditorGUILayout.LabelField("HeightField", flow.HeightField?.Length.ToString() ?? "0");
            EditorGUILayout.LabelField("Animation Entries", (anim.Entries?.Count ?? 0).ToString());

            EditorGUILayout.Space(4f);
            EditorGUILayout.LabelField("Runtime Options", EditorStyles.boldLabel);
            EditorGUILayout.LabelField("Disable Ground/Wall Source Collider", root.DisableOriginalGroundWallColliders ? "True" : "False");
            EditorGUILayout.LabelField("Disable Slope/Stair Source Collider If Optimized", root.DisableOriginalSlopeStairCollidersIfOptimized ? "True" : "False");

            EditorGUILayout.HelpBox(
                "Large serialized arrays are hidden to prevent Inspector.InitOrRebuild stalls when opening bundle prefabs.",
                MessageType.Info);
        }
    }
}
#endif
