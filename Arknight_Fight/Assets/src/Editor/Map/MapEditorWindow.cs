#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using Core.Core.Map;
using Core.Core.Map.Mono;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace Editor
{
    public sealed partial class MapEditorWindow : EditorWindow
    {
        private enum PlaceModuleType
        {
            Ground = 1,
            Slope = 2,
            Stair = 3,
            Wall = 4
        }

        private struct PlacementData
        {
            public bool hasPlacement;
            public bool isOverlap;
            public Vector3 rootPosition;
            public Quaternion rootRotation;
        }

        [SerializeField] private GameObject groundPrefab;
        [SerializeField] private GameObject slopePrefab;
        [SerializeField] private GameObject stairPrefab;
        [SerializeField] private GameObject wallPrefab;

        [SerializeField] private PlaceModuleType currentModuleType = PlaceModuleType.Ground;
        [SerializeField] private int singleRotationQuarterTurns;
        [SerializeField] private bool batchCopyMode;
        [SerializeField] private bool placementModeEnabled = true;
        [SerializeField] private bool showDiagnostics = true;
        [SerializeField, Min(0f)] private float placementGap = 0f;
        [SerializeField, Min(0.0001f)] private float gridSize = 0.5f;
        [SerializeField, Min(0f)] private float overlapTolerance = 0.01f;
        [SerializeField, Min(0f)] private float layerEpsilon = 0.05f;
        [SerializeField, Min(0f)] private float snapEpsilon = 0.05f;
        [SerializeField, Min(0f)] private float centerTolerance = 0.0001f;

        private readonly HashSet<MapModuleBase> selectedModules = new HashSet<MapModuleBase>();
        private readonly Dictionary<Renderer, Material[]> highlightedRenderers = new Dictionary<Renderer, Material[]>();
        private readonly Dictionary<Renderer, Material[]> preflightErrorRenderers = new Dictionary<Renderer, Material[]>();

        private MapModuleBase shiftAnchor;
        private bool centerValid;
        private string centerError = string.Empty;

        private GameObject singlePreviewRoot;
        private UnityEngine.Object singlePreviewSource;

        private GameObject clusterPreviewRoot;
        private int clusterSelectionHash;

        private Material previewValidMaterial;
        private Material previewInvalidMaterial;
        private Material selectionMaterial;

        private PlacementData currentPlacement;
        private string lastPreviewStatus = string.Empty;
        private string lastPlacementStatus = string.Empty;
        private double lastPlacementStatusAt;

        [MenuItem("Tools/Map/Map Editor", priority = 2100)]
        private static void Open()
        {
            GetWindow<MapEditorWindow>(false, "Map Editor", true);
        }

        private void OnEnable()
        {
            SceneView.duringSceneGui += OnSceneGUI;
            Undo.undoRedoPerformed += OnUndoRedo;
            clusterSelectionHash = int.MinValue;
            EnsureMaterials();
            ValidateMapCenter();
        }

        private void OnDisable()
        {
            SceneView.duringSceneGui -= OnSceneGUI;
            Undo.undoRedoPerformed -= OnUndoRedo;
            DestroyPreviewObjects();
            RestoreSelectionHighlight();
            RestorePreflightErrorHighlight();
            DestroyMaterials();
        }

        private void OnGUI()
        {
            HandleKeyboard(Event.current);

            EditorGUILayout.LabelField("Module Library", EditorStyles.boldLabel);
            groundPrefab = (GameObject)EditorGUILayout.ObjectField("1 Ground Prefab", groundPrefab, typeof(GameObject), false);
            slopePrefab = (GameObject)EditorGUILayout.ObjectField("2 Slope Prefab", slopePrefab, typeof(GameObject), false);
            stairPrefab = (GameObject)EditorGUILayout.ObjectField("3 Stair Prefab", stairPrefab, typeof(GameObject), false);
            wallPrefab = (GameObject)EditorGUILayout.ObjectField("4 Wall Prefab", wallPrefab, typeof(GameObject), false);

            EditorGUILayout.Space(6f);
            EditorGUILayout.LabelField("Placement", EditorStyles.boldLabel);
            batchCopyMode = EditorGUILayout.ToggleLeft("Batch Copy Mode (selection required)", batchCopyMode);
            placementGap = EditorGUILayout.FloatField("Placement Gap", placementGap);

            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("Clear Selection"))
                {
                    ClearSelection();
                }

                using (new EditorGUI.DisabledScope(selectedModules.Count == 0 || !centerValid))
                {
                    if (GUILayout.Button("Delete Selected"))
                    {
                        DeleteSelectedModules();
                    }
                }
            }

            EditorGUILayout.Space(6f);
            EditorGUILayout.LabelField("Validation", EditorStyles.boldLabel);

            ValidateMapCenter();
            if (centerValid)
            {
                EditorGUILayout.HelpBox("MapCenter valid: exactly one and at world origin.", MessageType.Info);
            }
            else
            {
                EditorGUILayout.HelpBox(centerError, MessageType.Error);
            }

            if (GUILayout.Button("Run Preflight"))
            {
                RunPreflight(true);
            }

            EditorGUILayout.Space(6f);
            string modeText = IsClusterCopyModeActive()
                ? "Batch Copy"
                : currentModuleType.ToString();
            if (!placementModeEnabled)
            {
                modeText = "Unity Tool";
            }
            EditorGUILayout.LabelField("Current Mode", modeText);
            EditorGUILayout.LabelField("Selected Count", GetValidSelectedModuleCount().ToString());
            EditorGUILayout.LabelField("Hotkeys", "1/2/3/4 enter placement, Q/W/E/R exit to Unity tool, Ctrl+R rotate Y 90, Shift+Click range select");
            DrawDiagnosticsSection();

            EditorGUILayout.Space(10f);
            DrawBundleSection();
        }

        private void HandleKeyboard(Event evt)
        {
            if (evt.type != EventType.KeyDown)
            {
                return;
            }

            bool hasCommandModifier = evt.control || evt.command;
            switch (evt.keyCode)
            {
                case KeyCode.Alpha1:
                    placementModeEnabled = true;
                    TrySetCurrentModule(PlaceModuleType.Ground);
                    evt.Use();
                    break;
                case KeyCode.Alpha2:
                    placementModeEnabled = true;
                    TrySetCurrentModule(PlaceModuleType.Slope);
                    evt.Use();
                    break;
                case KeyCode.Alpha3:
                    placementModeEnabled = true;
                    TrySetCurrentModule(PlaceModuleType.Stair);
                    evt.Use();
                    break;
                case KeyCode.Alpha4:
                    placementModeEnabled = true;
                    TrySetCurrentModule(PlaceModuleType.Wall);
                    evt.Use();
                    break;
                case KeyCode.Delete:
                    if (centerValid && selectedModules.Count > 0)
                    {
                        DeleteSelectedModules();
                        evt.Use();
                    }
                    break;
                case KeyCode.Q:
                case KeyCode.W:
                case KeyCode.E:
                    if (!hasCommandModifier)
                    {
                        CancelPlacementModeForUnityTool();
                    }
                    break;
                case KeyCode.R:
                    if (hasCommandModifier)
                    {
                        RotateCurrentModuleBy90();
                        evt.Use();
                    }
                    else
                    {
                        CancelPlacementModeForUnityTool();
                    }
                    break;
                case KeyCode.Escape:
                    ExitMultiSelectMode();
                    evt.Use();
                    break;
            }
        }

        private bool TrySetCurrentModule(PlaceModuleType type)
        {
            GameObject prefab = GetPrefabObjectByType(type);
            if (prefab == null)
            {
                ShowNotification(new GUIContent($"Module {type} prefab is not assigned."));
                return false;
            }

            MapModuleBase module = GetPrefabModuleByType(type, prefab);
            if (module == null)
            {
                ShowNotification(new GUIContent($"Prefab {prefab.name} is missing required module component for {type}."));
                return false;
            }

            // Switching module type should always return to single-module placement mode.
            if (selectedModules.Count > 0 || batchCopyMode)
            {
                ExitMultiSelectMode();
            }

            placementModeEnabled = true;
            currentModuleType = type;
            Repaint();
            return true;
        }

        private GameObject GetCurrentModulePrefabObject()
        {
            return GetPrefabObjectByType(currentModuleType);
        }

        private GameObject GetPrefabObjectByType(PlaceModuleType type)
        {
            switch (type)
            {
                case PlaceModuleType.Ground:
                    return groundPrefab;
                case PlaceModuleType.Slope:
                    return slopePrefab;
                case PlaceModuleType.Stair:
                    return stairPrefab;
                case PlaceModuleType.Wall:
                    return wallPrefab;
                default:
                    return null;
            }
        }

        private MapModuleBase GetPrefabModuleByType(PlaceModuleType type, GameObject prefab)
        {
            switch (type)
            {
                case PlaceModuleType.Ground:
                    return TryGetPrefabModule<GroundModuleComponent>(prefab);
                case PlaceModuleType.Slope:
                    return TryGetPrefabModule<SlopeModuleComponent>(prefab);
                case PlaceModuleType.Stair:
                    return TryGetPrefabModule<StairModuleComponent>(prefab);
                case PlaceModuleType.Wall:
                    return TryGetPrefabModule<WallModuleComponent>(prefab);
                default:
                    return null;
            }
        }

        private static T TryGetPrefabModule<T>(GameObject prefab) where T : MapModuleBase
        {
            if (prefab == null)
            {
                return null;
            }

            T module = prefab.GetComponent<T>();
            if (module != null)
            {
                return module;
            }

            return prefab.GetComponentInChildren<T>(true);
        }

        private bool IsClusterCopyModeActive()
        {
            int validCount = GetValidSelectedModuleCount();
            if (validCount > 1)
            {
                return true;
            }

            return batchCopyMode && validCount > 0;
        }

        private int GetValidSelectedModuleCount()
        {
            if (selectedModules.Count == 0)
            {
                return 0;
            }

            List<MapModuleBase> invalid = null;
            int count = 0;
            foreach (MapModuleBase module in selectedModules)
            {
                if (module != null)
                {
                    count++;
                    continue;
                }

                if (invalid == null)
                {
                    invalid = new List<MapModuleBase>(2);
                }
                invalid.Add(module);
            }

            if (invalid != null)
            {
                for (int i = 0; i < invalid.Count; i++)
                {
                    selectedModules.Remove(invalid[i]);
                }
            }

            return count;
        }

        private void RotateCurrentModuleBy90()
        {
            singleRotationQuarterTurns = (singleRotationQuarterTurns + 1) & 0x3;

            if (singlePreviewRoot != null)
            {
                Vector3 euler = singlePreviewRoot.transform.eulerAngles;
                euler.y = Mathf.Round(euler.y / 90f) * 90f + 90f;
                singlePreviewRoot.transform.rotation = Quaternion.Euler(euler);
            }

            Repaint();
            SceneView.RepaintAll();
        }

        private void ExitMultiSelectMode()
        {
            batchCopyMode = false;
            ClearSelection();
        }

        private void CancelPlacementModeForUnityTool()
        {
            if (!placementModeEnabled)
            {
                return;
            }

            placementModeEnabled = false;
            ExitMultiSelectMode();
            HidePreviews();
            SetPreviewStatus("Placement mode disabled. Press 1/2/3/4 to re-enter.");
            SetPlacementStatus("Unity tool mode.");
            Repaint();
            SceneView.RepaintAll();
        }

        private void DrawDiagnosticsSection()
        {
            EditorGUILayout.Space(6f);
            showDiagnostics = EditorGUILayout.ToggleLeft("Show Diagnostics", showDiagnostics);
            if (!showDiagnostics)
            {
                return;
            }

            string moduleName = currentModuleType.ToString();
            GameObject prefab = GetCurrentModulePrefabObject();
            string prefabState = prefab == null
                ? "Missing"
                : (GetPrefabModuleByType(currentModuleType, prefab) != null ? "OK" : "Missing Required Component");

            EditorGUILayout.LabelField("Diagnostics", EditorStyles.boldLabel);
            EditorGUILayout.LabelField("Module", moduleName);
            EditorGUILayout.LabelField("Prefab", prefab != null ? prefab.name : "<null>");
            EditorGUILayout.LabelField("Prefab Check", prefabState);
            EditorGUILayout.LabelField("Center Valid", centerValid ? "True" : "False");
            EditorGUILayout.LabelField("Has Placement", currentPlacement.hasPlacement ? "True" : "False");
            EditorGUILayout.LabelField("Placement Overlap", currentPlacement.isOverlap ? "True" : "False");
            EditorGUILayout.LabelField("Preview Status", string.IsNullOrEmpty(lastPreviewStatus) ? "Ready" : lastPreviewStatus);
            EditorGUILayout.LabelField("Placement Status", string.IsNullOrEmpty(lastPlacementStatus) ? "Ready" : lastPlacementStatus);
        }

        private void SetPreviewStatus(string status)
        {
            lastPreviewStatus = status ?? string.Empty;
            if (showDiagnostics)
            {
                Repaint();
            }
        }

        private void SetPlacementStatus(string status)
        {
            lastPlacementStatus = status ?? string.Empty;
            if (showDiagnostics)
            {
                Repaint();
            }
        }

        private void NotifyPlacementBlocked(string status)
        {
            SetPlacementStatus(status);
            double now = EditorApplication.timeSinceStartup;
            if (now - lastPlacementStatusAt > 0.2d)
            {
                ShowNotification(new GUIContent(status));
                lastPlacementStatusAt = now;
            }
        }
    }
}
#endif
