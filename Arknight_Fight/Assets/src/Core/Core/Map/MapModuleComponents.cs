using System;
using UnityEngine;

namespace Core.Core.Map
{
    [Flags]
    public enum MapModuleBakeFlags
    {
        None = 0,
        IncludeRender = 1 << 0,
        IncludeCollision = 1 << 1,
        IncludeFlowField = 1 << 2,
        All = IncludeRender | IncludeCollision | IncludeFlowField
    }

    public enum MapModuleCategory : byte
    {
        Ground = 1,
        Slope = 2,
        Stair = 3,
        Wall = 4
    }

    public enum GroundHeightPolicy : byte
    {
        Flat = 0,
        SampleFromCollider = 1
    }

    public abstract class MapModuleBase : MonoBehaviour
    {
        [SerializeField] private string moduleId;
        [SerializeField] private Collider sourceCollider;
        [SerializeField] private Bounds localBounds;
        [SerializeField] private MapModuleBakeFlags bakeFlags = MapModuleBakeFlags.All;

        public abstract MapModuleCategory Category { get; }

        public string ModuleId => moduleId;
        public Collider SourceCollider => sourceCollider;
        public Bounds LocalBounds => localBounds;

        public MapModuleBakeFlags BakeFlags
        {
            get => bakeFlags;
            set => bakeFlags = value;
        }

        public void GenerateNewModuleId()
        {
            moduleId = Guid.NewGuid().ToString("N");
        }

        public void EnsureSourceCollider()
        {
            if (sourceCollider == null)
            {
                sourceCollider = GetComponentInChildren<Collider>(true);
            }
        }

        public void RefreshLocalBounds()
        {
            EnsureSourceCollider();
            if (sourceCollider == null)
            {
                localBounds = new Bounds(Vector3.zero, Vector3.zero);
                return;
            }

            Bounds worldBounds = sourceCollider.bounds;
            Vector3 worldCenter = worldBounds.center;
            Vector3 worldExtents = worldBounds.extents;

            Vector3 localCenter = transform.InverseTransformPoint(worldCenter);

            // Approximate by transforming world extents onto local axes.
            Vector3 right = transform.InverseTransformVector(new Vector3(worldExtents.x, 0f, 0f));
            Vector3 up = transform.InverseTransformVector(new Vector3(0f, worldExtents.y, 0f));
            Vector3 forward = transform.InverseTransformVector(new Vector3(0f, 0f, worldExtents.z));
            Vector3 localExtents = new Vector3(
                Mathf.Abs(right.x) + Mathf.Abs(up.x) + Mathf.Abs(forward.x),
                Mathf.Abs(right.y) + Mathf.Abs(up.y) + Mathf.Abs(forward.y),
                Mathf.Abs(right.z) + Mathf.Abs(up.z) + Mathf.Abs(forward.z));

            localBounds = new Bounds(localCenter, localExtents * 2f);
        }

        protected virtual void OnValidate()
        {
            if (string.IsNullOrEmpty(moduleId))
            {
                GenerateNewModuleId();
            }

            EnsureSourceCollider();
            RefreshLocalBounds();
        }
    }
}
