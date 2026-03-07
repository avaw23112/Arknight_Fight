#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using Core.Core.Map;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

namespace Editor
{
    public sealed partial class MapEditorWindow
    {
        private bool UpdatePreview(bool hasHit, MapModuleBase hitModule, Collider hitCollider, Vector3 hitNormal)
        {
            currentPlacement = default;

            if (!centerValid)
            {
                HidePreviews();
                SetPreviewStatus(centerError);
                return false;
            }

            bool useClusterPreview = IsClusterCopyModeActive();
            GameObject previewRoot;
            if (useClusterPreview)
            {
                if (!EnsureClusterPreview())
                {
                    // Fallback to single-module preview when cluster preview cannot be built.
                    useClusterPreview = false;
                    SetPreviewStatus("Cluster preview build failed, fallback to single preview.");
                }
            }

            if (!useClusterPreview)
            {
                if (!EnsureSinglePreview())
                {
                    HidePreviews();
                    GameObject prefab = GetCurrentModulePrefabObject();
                    if (prefab == null)
                    {
                        SetPreviewStatus($"Current module {currentModuleType} prefab is not assigned.");
                    }
                    else if (GetPrefabModuleByType(currentModuleType, prefab) == null)
                    {
                        SetPreviewStatus($"Prefab {prefab.name} missing required component for {currentModuleType}.");
                    }
                    else
                    {
                        SetPreviewStatus("Single preview instantiation failed.");
                    }
                    return false;
                }
                DestroyClusterPreview();
                previewRoot = singlePreviewRoot;
            }
            else
            {
                DestroySinglePreview();
                previewRoot = clusterPreviewRoot;
            }

            if (!hasHit || hitCollider == null || previewRoot == null)
            {
                if (previewRoot != null)
                {
                    previewRoot.SetActive(false);
                }
                else
                {
                    SetPreviewStatus("Preview root is null.");
                }
                return false;
            }

            PlacementData placement;
            GameObject targetGo = hitCollider.gameObject;
            if (!TryComputePlacement(previewRoot, targetGo, hitModule, hitNormal, useClusterPreview, out placement, out string failReason))
            {
                previewRoot.SetActive(false);
                SetPreviewStatus(string.IsNullOrEmpty(failReason) ? "TryComputePlacement failed." : failReason);
                return false;
            }

            currentPlacement = placement;
            previewRoot.SetActive(true);
            SetPreviewMaterial(previewRoot, placement.isOverlap ? previewInvalidMaterial : previewValidMaterial);
            if (placement.isOverlap)
            {
                SetPreviewStatus("Preview valid, but overlap detected (red).");
            }
            else
            {
                SetPreviewStatus(string.Empty);
            }
            return true;
        }

        private bool TryComputePlacement(GameObject previewRoot, GameObject targetObject, MapModuleBase targetModule, Vector3 normal, bool isCluster, out PlacementData placement, out string failReason)
        {
            placement = default;
            failReason = string.Empty;
            if (previewRoot == null || targetObject == null)
            {
                failReason = "Preview root or target module is null.";
                return false;
            }

            if (!TryGetWorldBounds(targetObject, out Bounds targetBounds))
            {
                failReason = $"Target object {targetObject.name} has no valid bounds.";
                return false;
            }

            if (!TryGetWorldBounds(previewRoot, out Bounds previewBounds))
            {
                failReason = "Preview object has no renderer/collider bounds.";
                return false;
            }

            if (!isCluster)
            {
                Vector3 euler = previewRoot.transform.eulerAngles;
                euler.y = Mathf.Round(euler.y / 90f) * 90f;
                previewRoot.transform.rotation = Quaternion.Euler(euler);
                if (!TryGetWorldBounds(previewRoot, out previewBounds))
                {
                    failReason = "Preview bounds failed after rotation snap.";
                    return false;
                }
            }

            float targetExtent = AxisExtent(targetBounds, normal);
            float previewExtent = AxisExtent(previewBounds, normal);

            Vector3 targetFaceCenter = targetBounds.center + normal * targetExtent;
            Vector3 desiredBoundsCenter = targetFaceCenter + normal * (previewExtent + placementGap);

            Vector3 pivotToCenter = previewBounds.center - previewRoot.transform.position;
            Vector3 rootPos = desiredBoundsCenter - pivotToCenter;
            previewRoot.transform.position = rootPos;

            if (!TryGetWorldBounds(previewRoot, out previewBounds))
            {
                failReason = "Preview bounds failed after placement solve.";
                return false;
            }

            bool overlap = HasOverlap(previewBounds, targetModule, isCluster ? selectedModules : null);

            placement.hasPlacement = true;
            placement.isOverlap = overlap;
            placement.rootPosition = previewRoot.transform.position;
            placement.rootRotation = previewRoot.transform.rotation;
            return true;
        }

        private bool HasOverlap(Bounds previewBounds, MapModuleBase targetModule, HashSet<MapModuleBase> ignoreSet)
        {
            MapModuleBase[] allModules = FindObjectsByType<MapModuleBase>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
            for (int i = 0; i < allModules.Length; i++)
            {
                MapModuleBase module = allModules[i];
                if (module == null)
                {
                    continue;
                }

                if (ignoreSet != null && ignoreSet.Contains(module))
                {
                    continue;
                }

                if (module == targetModule)
                {
                    continue;
                }

                if (!TryGetWorldBounds(module.gameObject, out Bounds moduleBounds))
                {
                    continue;
                }

                if (IntersectsWithTolerance(previewBounds, moduleBounds, overlapTolerance))
                {
                    return true;
                }
            }

            return false;
        }

        private bool EnsureSinglePreview()
        {
            GameObject prefab = GetCurrentModulePrefabObject();
            if (prefab == null)
            {
                DestroySinglePreview();
                return false;
            }

            if (GetPrefabModuleByType(currentModuleType, prefab) == null)
            {
                DestroySinglePreview();
                return false;
            }

            if (singlePreviewRoot != null && singlePreviewSource == prefab)
            {
                return true;
            }

            DestroySinglePreview();
            singlePreviewSource = prefab;
            singlePreviewRoot = InstantiatePreviewObject(prefab, "__MapPreview_Single");
            if (singlePreviewRoot == null)
            {
                return false;
            }

            Vector3 euler = singlePreviewRoot.transform.eulerAngles;
            euler.y = Mathf.Round(euler.y / 90f) * 90f + singleRotationQuarterTurns * 90f;
            singlePreviewRoot.transform.rotation = Quaternion.Euler(euler);
            return true;
        }

        private bool EnsureClusterPreview()
        {
            List<MapModuleBase> validSelection = new List<MapModuleBase>(selectedModules.Count);
            foreach (MapModuleBase module in selectedModules)
            {
                if (module != null)
                {
                    validSelection.Add(module);
                }
            }

            if (validSelection.Count == 0)
            {
                DestroyClusterPreview();
                return false;
            }

            int hash = ComputeSelectionHash();
            if (clusterPreviewRoot != null && clusterSelectionHash == hash)
            {
                return true;
            }

            DestroyClusterPreview();

            clusterPreviewRoot = new GameObject("__MapPreview_Cluster");
            clusterPreviewRoot.hideFlags = HideFlags.HideAndDontSave;
            int ignoreRaycast = LayerMask.NameToLayer("Ignore Raycast");
            clusterPreviewRoot.layer = ignoreRaycast < 0 ? 2 : ignoreRaycast;
            clusterPreviewRoot.transform.position = Vector3.zero;
            clusterPreviewRoot.transform.rotation = Quaternion.identity;

            foreach (MapModuleBase module in validSelection)
            {
                GameObject clone = Object.Instantiate(module.gameObject);
                clone.name = module.gameObject.name + "_Preview";
                clone.transform.SetParent(clusterPreviewRoot.transform, true);
                PreparePreviewHierarchy(clone);
            }

            PreparePreviewHierarchy(clusterPreviewRoot);
            clusterSelectionHash = hash;
            return true;
        }

        private GameObject InstantiatePreviewObject(GameObject source, string previewName)
        {
            if (source == null)
            {
                return null;
            }

            GameObject preview = PrefabUtility.InstantiatePrefab(source) as GameObject;
            if (preview == null)
            {
                preview = Object.Instantiate(source);
            }

            preview.name = previewName;
            preview.hideFlags = HideFlags.HideAndDontSave;
            PreparePreviewHierarchy(preview);
            return preview;
        }

        private void PreparePreviewHierarchy(GameObject root)
        {
            if (root == null)
            {
                return;
            }

            int ignoreRaycast = LayerMask.NameToLayer("Ignore Raycast");
            if (ignoreRaycast < 0)
            {
                ignoreRaycast = 2;
            }

            Transform[] transforms = root.GetComponentsInChildren<Transform>(true);
            for (int i = 0; i < transforms.Length; i++)
            {
                transforms[i].gameObject.layer = ignoreRaycast;
            }

            Collider[] colliders = root.GetComponentsInChildren<Collider>(true);
            for (int i = 0; i < colliders.Length; i++)
            {
                colliders[i].enabled = false;
            }

            Rigidbody[] rigidbodies = root.GetComponentsInChildren<Rigidbody>(true);
            for (int i = 0; i < rigidbodies.Length; i++)
            {
                rigidbodies[i].isKinematic = true;
                rigidbodies[i].detectCollisions = false;
            }

            SetPreviewMaterial(root, previewValidMaterial);
        }

        private void SetPreviewMaterial(GameObject root, Material material)
        {
            if (root == null || material == null)
            {
                return;
            }

            Renderer[] renderers = root.GetComponentsInChildren<Renderer>(true);
            for (int i = 0; i < renderers.Length; i++)
            {
                Renderer renderer = renderers[i];
                Material[] mats = renderer.sharedMaterials;
                if (mats == null || mats.Length == 0)
                {
                    continue;
                }

                Material[] overrideMats = new Material[mats.Length];
                for (int j = 0; j < overrideMats.Length; j++)
                {
                    overrideMats[j] = material;
                }

                renderer.sharedMaterials = overrideMats;
            }
        }

        private void HidePreviews()
        {
            if (singlePreviewRoot != null)
            {
                singlePreviewRoot.SetActive(false);
            }

            if (clusterPreviewRoot != null)
            {
                clusterPreviewRoot.SetActive(false);
            }
        }

        private void DestroyPreviewObjects()
        {
            DestroySinglePreview();
            DestroyClusterPreview();
        }

        private void DestroySinglePreview()
        {
            singlePreviewSource = null;
            if (singlePreviewRoot != null)
            {
                Object.DestroyImmediate(singlePreviewRoot);
                singlePreviewRoot = null;
            }
        }

        private void DestroyClusterPreview()
        {
            clusterSelectionHash = int.MinValue;
            if (clusterPreviewRoot != null)
            {
                Object.DestroyImmediate(clusterPreviewRoot);
                clusterPreviewRoot = null;
            }
        }

        private void EnsureMaterials()
        {
            if (previewValidMaterial == null)
            {
                previewValidMaterial = CreateTransparentMaterial(new Color(0f, 1f, 0f, 0.35f));
            }

            if (previewInvalidMaterial == null)
            {
                previewInvalidMaterial = CreateTransparentMaterial(new Color(1f, 0f, 0f, 0.35f));
            }

            if (selectionMaterial == null)
            {
                selectionMaterial = CreateTransparentMaterial(new Color(1f, 0.92f, 0.16f, 0.35f));
            }
        }

        private void DestroyMaterials()
        {
            if (previewValidMaterial != null)
            {
                Object.DestroyImmediate(previewValidMaterial);
                previewValidMaterial = null;
            }

            if (previewInvalidMaterial != null)
            {
                Object.DestroyImmediate(previewInvalidMaterial);
                previewInvalidMaterial = null;
            }

            if (selectionMaterial != null)
            {
                Object.DestroyImmediate(selectionMaterial);
                selectionMaterial = null;
            }
        }

        private static Material CreateTransparentMaterial(Color color)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            bool isUrp = shader != null;
            if (shader == null)
            {
                shader = Shader.Find("Standard");
            }
            if (shader == null)
            {
                shader = Shader.Find("Sprites/Default");
            }
            if (shader == null)
            {
                shader = Shader.Find("Hidden/Internal-Colored");
            }
            if (shader == null)
            {
                return null;
            }

            Material mat = new Material(shader);
            mat.hideFlags = HideFlags.HideAndDontSave;

            if (isUrp)
            {
                if (mat.HasProperty("_BaseColor"))
                {
                    mat.SetColor("_BaseColor", color);
                }
                mat.SetFloat("_Surface", 1f);
                mat.SetFloat("_Blend", 0f);
                mat.SetFloat("_ZWrite", 0f);
                mat.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
                mat.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
                mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
                mat.renderQueue = (int)RenderQueue.Transparent;
            }
            else if (mat.shader != null && mat.shader.name == "Standard")
            {
                mat.SetFloat("_Mode", 3f);
                mat.SetInt("_SrcBlend", (int)BlendMode.SrcAlpha);
                mat.SetInt("_DstBlend", (int)BlendMode.OneMinusSrcAlpha);
                mat.SetInt("_ZWrite", 0);
                mat.DisableKeyword("_ALPHATEST_ON");
                mat.EnableKeyword("_ALPHABLEND_ON");
                mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
                mat.renderQueue = (int)RenderQueue.Transparent;
                if (mat.HasProperty("_Color"))
                {
                    mat.SetColor("_Color", color);
                }
            }
            else if (mat.HasProperty("_Color"))
            {
                mat.SetColor("_Color", color);
            }

            return mat;
        }
    }
}
#endif
