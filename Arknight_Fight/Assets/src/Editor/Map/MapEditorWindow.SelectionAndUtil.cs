#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using Core.Core.Map;
using Core.Core.Map.Mono;
using UnityEditor;
using UnityEngine;

namespace Editor
{
    public sealed partial class MapEditorWindow
    {
        private void HandleShiftSelection(MapModuleBase clicked)
        {
            if (clicked == null)
            {
                return;
            }

            if (shiftAnchor == null)
            {
                shiftAnchor = clicked;
                SetSelection(new[] { clicked });
                return;
            }

            List<MapModuleBase> selection = ComputeHorizontalRangeSelection(shiftAnchor, clicked);
            shiftAnchor = null;
            SetSelection(selection);
        }

        private List<MapModuleBase> ComputeHorizontalRangeSelection(MapModuleBase a, MapModuleBase b)
        {
            List<MapModuleBase> result = new List<MapModuleBase>();
            List<MapModuleBase> all = FindAllModules();
            HashSet<MapModuleBase> component = BuildHorizontalComponent(a, all);

            if (!component.Contains(b))
            {
                ShowNotification(new GUIContent("The two modules are not in the same horizontal connected domain."));
                result.Add(a);
                return result;
            }

            Vector3 ca = GetModuleCenter(a);
            Vector3 cb = GetModuleCenter(b);

            float xmin = Mathf.Min(ca.x, cb.x);
            float xmax = Mathf.Max(ca.x, cb.x);
            float zmin = Mathf.Min(ca.z, cb.z);
            float zmax = Mathf.Max(ca.z, cb.z);

            foreach (MapModuleBase module in component)
            {
                Vector3 c = GetModuleCenter(module);
                if (c.x >= xmin && c.x <= xmax && c.z >= zmin && c.z <= zmax)
                {
                    result.Add(module);
                }
            }

            if (result.Count == 0)
            {
                result.Add(a);
                result.Add(b);
            }

            return result;
        }

        private HashSet<MapModuleBase> BuildHorizontalComponent(MapModuleBase start, List<MapModuleBase> all)
        {
            HashSet<MapModuleBase> visited = new HashSet<MapModuleBase>();
            if (start == null)
            {
                return visited;
            }

            Queue<MapModuleBase> queue = new Queue<MapModuleBase>();
            queue.Enqueue(start);
            visited.Add(start);

            while (queue.Count > 0)
            {
                MapModuleBase cur = queue.Dequeue();
                for (int i = 0; i < all.Count; i++)
                {
                    MapModuleBase next = all[i];
                    if (next == null || visited.Contains(next) || next == cur)
                    {
                        continue;
                    }

                    if (IsHorizontalNeighbor(cur, next))
                    {
                        visited.Add(next);
                        queue.Enqueue(next);
                    }
                }
            }

            return visited;
        }

        private bool IsHorizontalNeighbor(MapModuleBase a, MapModuleBase b)
        {
            if (Mathf.Abs(a.transform.position.y - b.transform.position.y) > layerEpsilon)
            {
                return false;
            }

            if (!TryGetWorldBounds(a.gameObject, out Bounds ba) || !TryGetWorldBounds(b.gameObject, out Bounds bb))
            {
                return false;
            }

            float dx = Mathf.Max(0f, Mathf.Max(bb.min.x - ba.max.x, ba.min.x - bb.max.x));
            float dz = Mathf.Max(0f, Mathf.Max(bb.min.z - ba.max.z, ba.min.z - bb.max.z));
            return dx <= snapEpsilon && dz <= snapEpsilon;
        }

        private static Vector3 GetModuleCenter(MapModuleBase module)
        {
            if (module == null)
            {
                return Vector3.zero;
            }

            if (TryGetWorldBounds(module.gameObject, out Bounds bounds))
            {
                return bounds.center;
            }

            return module.transform.position;
        }

        private void SetSelection(IEnumerable<MapModuleBase> modules)
        {
            RestoreSelectionHighlight();
            selectedModules.Clear();

            if (modules != null)
            {
                foreach (MapModuleBase module in modules)
                {
                    if (module != null)
                    {
                        selectedModules.Add(module);
                    }
                }
            }

            ApplySelectionHighlight();
            clusterSelectionHash = int.MinValue;
            Repaint();
            SceneView.RepaintAll();
        }

        private void ClearSelection()
        {
            shiftAnchor = null;
            RestoreSelectionHighlight();
            selectedModules.Clear();
            clusterSelectionHash = int.MinValue;
            DestroyClusterPreview();
            Repaint();
            SceneView.RepaintAll();
        }

        private void ApplySelectionHighlight()
        {
            if (selectionMaterial == null)
            {
                return;
            }

            foreach (MapModuleBase module in selectedModules)
            {
                if (module == null)
                {
                    continue;
                }

                Renderer[] renderers = module.GetComponentsInChildren<Renderer>(true);
                for (int i = 0; i < renderers.Length; i++)
                {
                    Renderer renderer = renderers[i];
                    if (renderer == null || highlightedRenderers.ContainsKey(renderer))
                    {
                        continue;
                    }

                    if (preflightErrorRenderers.ContainsKey(renderer))
                    {
                        continue;
                    }

                    Material[] original = renderer.sharedMaterials;
                    highlightedRenderers[renderer] = original;

                    if (original == null || original.Length == 0)
                    {
                        continue;
                    }

                    Material[] overrideMats = new Material[original.Length];
                    for (int j = 0; j < overrideMats.Length; j++)
                    {
                        overrideMats[j] = selectionMaterial;
                    }

                    renderer.sharedMaterials = overrideMats;
                }
            }
        }

        private void RestoreSelectionHighlight()
        {
            foreach (KeyValuePair<Renderer, Material[]> pair in highlightedRenderers)
            {
                if (pair.Key != null)
                {
                    pair.Key.sharedMaterials = pair.Value;
                }
            }

            highlightedRenderers.Clear();
        }

        private void ApplyPreflightErrorHighlight(HashSet<MapModuleBase> errorModules)
        {
            RestoreSelectionHighlight();
            RestorePreflightErrorHighlight();

            if (errorModules != null && errorModules.Count > 0 && previewInvalidMaterial != null)
            {
                foreach (MapModuleBase module in errorModules)
                {
                    if (module == null)
                    {
                        continue;
                    }

                    Renderer[] renderers = module.GetComponentsInChildren<Renderer>(true);
                    for (int i = 0; i < renderers.Length; i++)
                    {
                        Renderer renderer = renderers[i];
                        if (renderer == null || preflightErrorRenderers.ContainsKey(renderer))
                        {
                            continue;
                        }

                        Material[] original = renderer.sharedMaterials;
                        preflightErrorRenderers[renderer] = original;
                        if (original == null || original.Length == 0)
                        {
                            continue;
                        }

                        Material[] overrideMats = new Material[original.Length];
                        for (int j = 0; j < overrideMats.Length; j++)
                        {
                            overrideMats[j] = previewInvalidMaterial;
                        }

                        renderer.sharedMaterials = overrideMats;
                    }
                }
            }

            ApplySelectionHighlight();
            Repaint();
            SceneView.RepaintAll();
        }

        private void RestorePreflightErrorHighlight()
        {
            foreach (KeyValuePair<Renderer, Material[]> pair in preflightErrorRenderers)
            {
                if (pair.Key != null)
                {
                    pair.Key.sharedMaterials = pair.Value;
                }
            }

            preflightErrorRenderers.Clear();
        }

        private bool TryGetHitTarget(Vector2 mousePos, out MapModuleBase module, out Collider hitCollider, out Vector3 normal, out RaycastHit hitInfo)
        {
            module = null;
            hitCollider = null;
            normal = Vector3.up;
            hitInfo = default;

            Ray ray = HandleUtility.GUIPointToWorldRay(mousePos);
            RaycastHit[] hits = Physics.RaycastAll(ray, 10000f, ~0, QueryTriggerInteraction.Ignore);
            if (hits == null || hits.Length == 0)
            {
                return false;
            }

            Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));
            for (int i = 0; i < hits.Length; i++)
            {
                RaycastHit hit = hits[i];
                if (hit.collider == null)
                {
                    continue;
                }

                if (IsPreviewTransform(hit.collider.transform))
                {
                    continue;
                }

                MapModuleBase m = hit.collider.GetComponentInParent<MapModuleBase>();
                if (m == null)
                {
                    // Fallback: allow placement on any non-preview collider (e.g., merged bundle mesh).
                    hitCollider = hit.collider;
                    normal = QuantizeNormal(hit.normal);
                    hitInfo = hit;
                    return true;
                }

                module = m;
                hitCollider = hit.collider;
                normal = QuantizeNormal(hit.normal);
                hitInfo = hit;
                return true;
            }

            return false;
        }

        private bool IsPreviewTransform(Transform t)
        {
            if (t == null)
            {
                return false;
            }

            if (singlePreviewRoot != null && t.IsChildOf(singlePreviewRoot.transform))
            {
                return true;
            }

            if (clusterPreviewRoot != null && t.IsChildOf(clusterPreviewRoot.transform))
            {
                return true;
            }

            return false;
        }

        private static Vector3 QuantizeNormal(Vector3 normal)
        {
            Vector3 n = normal.normalized;
            float ax = Mathf.Abs(n.x);
            float ay = Mathf.Abs(n.y);
            float az = Mathf.Abs(n.z);

            if (ax >= ay && ax >= az)
            {
                return new Vector3(Mathf.Sign(n.x), 0f, 0f);
            }

            if (ay >= ax && ay >= az)
            {
                return new Vector3(0f, Mathf.Sign(n.y), 0f);
            }

            return new Vector3(0f, 0f, Mathf.Sign(n.z));
        }

        private static float AxisExtent(Bounds bounds, Vector3 axis)
        {
            Vector3 a = new Vector3(Mathf.Abs(axis.x), Mathf.Abs(axis.y), Mathf.Abs(axis.z));
            return Vector3.Dot(bounds.extents, a);
        }

        private static bool TryGetWorldBounds(GameObject go, out Bounds bounds)
        {
            Renderer[] renderers = go.GetComponentsInChildren<Renderer>(true);
            bool hasBounds = false;
            bounds = new Bounds();

            for (int i = 0; i < renderers.Length; i++)
            {
                Renderer renderer = renderers[i];
                if (!renderer.enabled)
                {
                    continue;
                }

                if (!hasBounds)
                {
                    bounds = renderer.bounds;
                    hasBounds = true;
                }
                else
                {
                    bounds.Encapsulate(renderer.bounds);
                }
            }

            if (!hasBounds)
            {
                Collider[] colliders = go.GetComponentsInChildren<Collider>(true);
                for (int i = 0; i < colliders.Length; i++)
                {
                    Collider col = colliders[i];
                    if (!col.enabled)
                    {
                        continue;
                    }

                    if (!hasBounds)
                    {
                        bounds = col.bounds;
                        hasBounds = true;
                    }
                    else
                    {
                        bounds.Encapsulate(col.bounds);
                    }
                }
            }

            return hasBounds;
        }

        private static bool IntersectsWithTolerance(Bounds a, Bounds b, float tolerance)
        {
            bool x = a.min.x < b.max.x - tolerance && a.max.x > b.min.x + tolerance;
            bool y = a.min.y < b.max.y - tolerance && a.max.y > b.min.y + tolerance;
            bool z = a.min.z < b.max.z - tolerance && a.max.z > b.min.z + tolerance;
            return x && y && z;
        }

        private List<MapModuleBase> FindAllModules()
        {
            MapModuleBase[] modules = FindObjectsByType<MapModuleBase>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
            List<MapModuleBase> result = new List<MapModuleBase>(modules.Length);
            for (int i = 0; i < modules.Length; i++)
            {
                MapModuleBase module = modules[i];
                if (module == null)
                {
                    continue;
                }

                if (module.GetComponent<MapCenterComponent>() != null)
                {
                    continue;
                }

                if (IsPreviewTransform(module.transform))
                {
                    continue;
                }

                result.Add(module);
            }

            return result;
        }

        private static bool ContainsMapCenter(IEnumerable<MapModuleBase> modules)
        {
            foreach (MapModuleBase module in modules)
            {
                if (module != null && module.GetComponent<MapCenterComponent>() != null)
                {
                    return true;
                }
            }

            return false;
        }

        private int ComputeSelectionHash()
        {
            int hash = 17;
            foreach (MapModuleBase module in selectedModules)
            {
                if (module == null)
                {
                    continue;
                }

                hash = hash * 31 + module.GetInstanceID();
            }
            return hash;
        }

        private Transform GetOrCreateModulesRoot()
        {
            GameObject root = GameObject.Find("MapEditingRoot");
            if (root == null)
            {
                root = new GameObject("MapEditingRoot");
                Undo.RegisterCreatedObjectUndo(root, "Create MapEditingRoot");
            }

            Transform modules = root.transform.Find("Modules");
            if (modules == null)
            {
                GameObject modulesObj = new GameObject("Modules");
                Undo.RegisterCreatedObjectUndo(modulesObj, "Create Modules Root");
                modulesObj.transform.SetParent(root.transform, false);
                modules = modulesObj.transform;
            }

            return modules;
        }

        private void NormalizePlacedObject(GameObject obj)
        {
            if (obj == null)
            {
                return;
            }

            MapModuleBase module = obj.GetComponent<MapModuleBase>();
            if (module == null)
            {
                module = obj.GetComponentInChildren<MapModuleBase>(true);
            }

            if (module == null)
            {
                return;
            }

            Transform t = obj.transform;
            Vector3 p = t.position;
            p.x = Quantize(p.x, gridSize);
            p.z = Quantize(p.z, gridSize);

            if (module is GroundModuleComponent || module is WallModuleComponent)
            {
                p.y = Quantize(p.y, gridSize);
            }
            else if (module is StairModuleComponent stair)
            {
                p.y = Quantize(p.y, Mathf.Max(0.0001f, stair.StepHeight));
            }
            else if (module is SlopeModuleComponent slope)
            {
                p.y = Quantize(p.y, Mathf.Max(0.0001f, slope.SlopeHeightStep));
            }

            t.position = p;

            Vector3 euler = t.eulerAngles;
            euler.y = Mathf.Round(euler.y / 90f) * 90f;
            t.rotation = Quaternion.Euler(euler);

            module.EnsureSourceCollider();
            module.RefreshLocalBounds();
        }

        private static bool HasInvalidScale(Vector3 s)
        {
            if (Mathf.Sign(s.x) < 0f || Mathf.Sign(s.y) < 0f || Mathf.Sign(s.z) < 0f)
            {
                return true;
            }

            return false;
        }

        private static float Quantize(float value, float step)
        {
            if (step <= 0f)
            {
                return value;
            }

            return Mathf.Round(value / step) * step;
        }

        private void RegenerateModuleIds(GameObject root)
        {
            if (root == null)
            {
                return;
            }

            MapModuleBase[] modules = root.GetComponentsInChildren<MapModuleBase>(true);
            for (int i = 0; i < modules.Length; i++)
            {
                modules[i].GenerateNewModuleId();
                modules[i].EnsureSourceCollider();
                modules[i].RefreshLocalBounds();
            }
        }

        private void DrawSceneOverlay(string text, MessageType type)
        {
            Handles.BeginGUI();
            GUILayout.BeginArea(new Rect(12f, 12f, 560f, 64f), GUI.skin.box);
            EditorGUILayout.HelpBox(text, type);
            GUILayout.EndArea();
            Handles.EndGUI();
        }

        private bool RunPreflight(bool notify)
        {
            ValidateMapCenter();
            List<MapModuleBase> modules = FindAllModules();
            HashSet<MapModuleBase> errorModules = new HashSet<MapModuleBase>();
            Dictionary<string, List<MapModuleBase>> idMap = new Dictionary<string, List<MapModuleBase>>(StringComparer.Ordinal);
            bool ok = centerValid;
            string fail = centerError;

            void AddError(MapModuleBase module, string message)
            {
                if (module != null)
                {
                    errorModules.Add(module);
                }

                if (ok)
                {
                    ok = false;
                    fail = message;
                }
            }

            for (int i = 0; i < modules.Count; i++)
            {
                MapModuleBase module = modules[i];
                if (module == null)
                {
                    continue;
                }

                string id = module.ModuleId;
                if (string.IsNullOrEmpty(id))
                {
                    AddError(module, "Preflight failed: ModuleId is missing or duplicated.");
                    continue;
                }

                if (!idMap.TryGetValue(id, out List<MapModuleBase> list))
                {
                    list = new List<MapModuleBase>(1);
                    idMap.Add(id, list);
                }
                list.Add(module);
            }

            foreach (KeyValuePair<string, List<MapModuleBase>> pair in idMap)
            {
                List<MapModuleBase> list = pair.Value;
                if (list.Count <= 1)
                {
                    continue;
                }

                for (int i = 0; i < list.Count; i++)
                {
                    AddError(list[i], "Preflight failed: ModuleId is missing or duplicated.");
                }
            }

            for (int i = 0; i < modules.Count; i++)
            {
                MapModuleBase module = modules[i];
                if (module == null)
                {
                    continue;
                }

                if (module.SourceCollider == null)
                {
                    AddError(module, "Preflight failed: module collider is missing.");
                    continue;
                }

                Vector3 p = module.transform.position;
                if (!Mathf.Approximately(Quantize(p.x, gridSize), p.x) || !Mathf.Approximately(Quantize(p.z, gridSize), p.z))
                {
                    AddError(module, "Preflight failed: module x/z is not aligned to 0.5 grid.");
                }

                Vector3 euler = module.transform.eulerAngles;
                float snappedYaw = Mathf.Round(euler.y / 90f) * 90f;
                if (Mathf.Abs(Mathf.DeltaAngle(euler.y, snappedYaw)) > 0.01f)
                {
                    AddError(module, "Preflight failed: module yaw is not snapped to 90 degrees.");
                }

                if (HasInvalidScale(module.transform.localScale))
                {
                    AddError(module, "Preflight failed: module scale is invalid.");
                }
            }

            ApplyPreflightErrorHighlight(errorModules);

            if (notify)
            {
                ShowNotification(new GUIContent(ok ? "Preflight passed." : fail));
            }

            return ok;
        }
    }
}
#endif
