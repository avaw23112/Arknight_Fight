#if UNITY_EDITOR
using System.Collections.Generic;
using Core.Core.Map;
using Core.Core.Map.Mono;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Editor
{
    public sealed partial class MapEditorWindow
    {
        private void OnSceneGUI(SceneView sceneView)
        {
            Event evt = Event.current;
            HandleKeyboard(evt);

            ValidateMapCenter();
            if (!centerValid)
            {
                HidePreviews();
                SetPreviewStatus(centerError);
                SetPlacementStatus(centerError);
                DrawSceneOverlay(centerError, MessageType.Error);
                return;
            }

            if (!placementModeEnabled)
            {
                HidePreviews();
                if (showDiagnostics)
                {
                    DrawSceneOverlay("Unity tool mode (Q/W/E/R). Press 1/2/3/4 to enable placement.", MessageType.Info);
                }
                return;
            }

            MapModuleBase hitModule;
            Collider hitCollider;
            Vector3 hitNormal;
            RaycastHit hitInfo;
            bool hasHit = TryGetHitTarget(evt.mousePosition, out hitModule, out hitCollider, out hitNormal, out hitInfo);
            if (!hasHit)
            {
                SetPreviewStatus(BuildNoHitDiagnosticMessage());
            }

            bool hasPreview = UpdatePreview(hasHit, hitModule, hitCollider, hitNormal);
            if (showDiagnostics && !hasPreview && !string.IsNullOrEmpty(lastPreviewStatus))
            {
                DrawSceneOverlay(lastPreviewStatus, MessageType.Warning);
            }

            if (evt.type == EventType.MouseDown && evt.button == 0 && !evt.alt)
            {
                if (evt.shift)
                {
                    if (hasHit && hitModule != null)
                    {
                        HandleShiftSelection(hitModule);
                        evt.Use();
                    }
                    else if (hasHit)
                    {
                        NotifyPlacementBlocked("Shift multi-select requires hitting a MapModule.");
                    }
                    return;
                }

                if (!hasPreview || !currentPlacement.hasPlacement)
                {
                    string reason = string.IsNullOrEmpty(lastPreviewStatus)
                        ? "Placement blocked: no valid preview."
                        : $"Placement blocked: {lastPreviewStatus}";
                    NotifyPlacementBlocked(reason);
                    return;
                }

                if (currentPlacement.isOverlap)
                {
                    NotifyPlacementBlocked("Placement blocked by overlap.");
                    evt.Use();
                    return;
                }

                if (IsClusterCopyModeActive())
                {
                    PlaceClusterCopy();
                }
                else
                {
                    PlaceSingleModule();
                }

                SetPlacementStatus("Placed successfully.");
                evt.Use();
                return;
            }

            if (evt.type == EventType.MouseMove)
            {
                sceneView.Repaint();
            }
        }

        private void ValidateMapCenter()
        {
            MapCenterComponent[] centers = FindObjectsByType<MapCenterComponent>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
            if (centers.Length != 1)
            {
                centerValid = false;
                centerError = "MapCenter validation failed: exactly one MapCenterComponent is required.";
                return;
            }

            Vector3 pos = centers[0].transform.position;
            if (pos.sqrMagnitude > centerTolerance * centerTolerance)
            {
                centerValid = false;
                centerError = "MapCenter validation failed: MapCenter must be at world origin (0,0,0).";
                return;
            }

            centerValid = true;
            centerError = string.Empty;
        }

        private void PlaceSingleModule()
        {
            GameObject prefab = GetCurrentModulePrefabObject();
            if (prefab == null)
            {
                ShowNotification(new GUIContent("No module prefab assigned for current mode."));
                return;
            }

            if (GetPrefabModuleByType(currentModuleType, prefab) == null)
            {
                ShowNotification(new GUIContent($"Prefab {prefab.name} is missing required module component for {currentModuleType}."));
                return;
            }

            Transform modulesRoot = GetOrCreateModulesRoot();

            GameObject instance = PrefabUtility.InstantiatePrefab(prefab) as GameObject;
            if (instance == null)
            {
                instance = Object.Instantiate(prefab);
            }

            Undo.RegisterCreatedObjectUndo(instance, "Place Map Module");
            instance.transform.SetParent(modulesRoot, true);
            instance.transform.position = currentPlacement.rootPosition;
            instance.transform.rotation = currentPlacement.rootRotation;

            NormalizePlacedObject(instance);
            RegenerateModuleIds(instance);

            Selection.activeGameObject = instance;
            EditorSceneManager.MarkSceneDirty(instance.scene);
        }

        private void PlaceClusterCopy()
        {
            if (selectedModules.Count == 0)
            {
                return;
            }

            if (ContainsMapCenter(selectedModules))
            {
                ShowNotification(new GUIContent("MapCenter cannot be copied or deleted."));
                return;
            }

            Transform modulesRoot = GetOrCreateModulesRoot();
            Vector3 delta = currentPlacement.rootPosition;

            List<MapModuleBase> newSelection = new List<MapModuleBase>();

            int group = Undo.GetCurrentGroup();
            Undo.SetCurrentGroupName("Copy Map Cluster");

            foreach (MapModuleBase source in selectedModules)
            {
                if (source == null)
                {
                    continue;
                }

                GameObject copy = Object.Instantiate(source.gameObject);
                copy.name = source.gameObject.name;
                Undo.RegisterCreatedObjectUndo(copy, "Copy Map Cluster");

                copy.transform.SetParent(modulesRoot, true);
                copy.transform.position = source.transform.position + delta;
                copy.transform.rotation = source.transform.rotation;
                copy.transform.localScale = source.transform.localScale;

                NormalizePlacedObject(copy);
                RegenerateModuleIds(copy);

                MapModuleBase module = copy.GetComponent<MapModuleBase>();
                if (module != null)
                {
                    newSelection.Add(module);
                }
            }

            Undo.CollapseUndoOperations(group);
            SetSelection(newSelection);
            DestroyClusterPreview();

            if (newSelection.Count > 0)
            {
                EditorSceneManager.MarkSceneDirty(newSelection[0].gameObject.scene);
            }
        }

        private void DeleteSelectedModules()
        {
            if (selectedModules.Count == 0)
            {
                return;
            }

            if (ContainsMapCenter(selectedModules))
            {
                ShowNotification(new GUIContent("MapCenter cannot be copied or deleted."));
                return;
            }

            int group = Undo.GetCurrentGroup();
            Undo.SetCurrentGroupName("Delete Map Modules");

            List<MapModuleBase> cache = new List<MapModuleBase>(selectedModules);
            for (int i = 0; i < cache.Count; i++)
            {
                if (cache[i] != null)
                {
                    Undo.DestroyObjectImmediate(cache[i].gameObject);
                }
            }

            Undo.CollapseUndoOperations(group);
            ClearSelection();
        }

        private void OnUndoRedo()
        {
            ValidateMapCenter();
            clusterSelectionHash = int.MinValue;
            Repaint();
            SceneView.RepaintAll();
        }

        private string BuildNoHitDiagnosticMessage()
        {
            MapModuleBase[] modules = FindObjectsByType<MapModuleBase>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
            if (modules == null || modules.Length == 0)
            {
                Collider[] colliders = FindObjectsByType<Collider>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
                if (colliders == null || colliders.Length == 0)
                {
                    return "No map modules or colliders found in scene.";
                }

                return "No MapModule found; placement will use generic colliders. Move mouse onto a collider surface.";
            }

            int colliderCount = 0;
            for (int i = 0; i < modules.Length; i++)
            {
                MapModuleBase module = modules[i];
                if (module == null || module.GetComponent<MapCenterComponent>() != null)
                {
                    continue;
                }

                Collider[] colliders = module.GetComponentsInChildren<Collider>(true);
                for (int j = 0; j < colliders.Length; j++)
                {
                    if (colliders[j] != null && colliders[j].enabled)
                    {
                        colliderCount++;
                        break;
                    }
                }
            }

            if (colliderCount == 0)
            {
                return "No enabled collider found on map modules.";
            }

            return "Mouse ray did not hit any map module collider.";
        }
    }
}
#endif
