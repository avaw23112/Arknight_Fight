using System;
using System.Collections.Generic;
using UnityEngine;

namespace Core.Core.Map
{
    [Serializable]
    public class MapMetaData
    {
        public string MapId;
        public int Version;
        public uint BakeVersion;
        public string BakedAtUtc;
        public float CellSize = 0.5f;
        public Vector3 MapCenterLocalPosition;
    }

    [Serializable]
    public class MapBundleModuleRecord
    {
        public string ModuleId;
        public MapModuleCategory Category;
        public Vector3 LocalPosition;
        public Vector3 LocalEulerAngles;
        public Vector3 LocalScale = Vector3.one;
        public float MoveResistance = 1f;
        public bool IsWalkable = true;
        public float StepHeight;
        public float StepDepth;
        public float SlopeHeightStep;
        public float WallPseudoInfiniteHeight;
    }

    [Serializable]
    public class FlowFieldBakeData
    {
        public float CellSize = 0.5f;
        public int OriginCellX;
        public int OriginCellY;
        public int Width;
        public int Height;
        public byte[] WalkableMask = Array.Empty<byte>();
        public byte[] BlockedByWallMask = Array.Empty<byte>();
        public ushort[] CostField = Array.Empty<ushort>();
        public float[] HeightField = Array.Empty<float>();
        public uint BakeVersion;

        public int Length => Width > 0 && Height > 0 ? Width * Height : 0;
    }

    [Serializable]
    public class MapLoadAnimationEntry
    {
        public string ModuleId;
        public MapModuleCategory Category;
        public float Delay;
        public float RiseFromY;
        public float Duration;
        public float DistanceToCenter;
    }

    [Serializable]
    public class MapLoadAnimationData
    {
        public float DelaySpan = 1.2f;
        public float BaseRiseHeight = 2f;
        public float MinDuration = 0.28f;
        public float MaxDuration = 0.65f;
        public List<MapLoadAnimationEntry> Entries = new List<MapLoadAnimationEntry>(128);
    }

    /// <summary>
    /// Unified runtime entry of map bundle prefab.
    /// </summary>
    public class MapBundleRoot : MonoBehaviour
    {
        [SerializeField, HideInInspector] private MapMetaData mapMeta = new MapMetaData();
        [SerializeField, HideInInspector] private List<MapBundleModuleRecord> moduleRecords = new List<MapBundleModuleRecord>(256);
        [SerializeField, HideInInspector] private FlowFieldBakeData flowFieldBakeData = new FlowFieldBakeData();
        [SerializeField, HideInInspector] private MapLoadAnimationData loadAnimationData = new MapLoadAnimationData();

        [SerializeField] private bool disableOriginalGroundWallColliders = true;
        [SerializeField] private bool disableOriginalSlopeStairCollidersIfOptimized;

        public MapMetaData MapMeta => mapMeta;
        public List<MapBundleModuleRecord> ModuleRecords => moduleRecords;
        public FlowFieldBakeData FlowFieldBakeData => flowFieldBakeData;
        public MapLoadAnimationData LoadAnimationData => loadAnimationData;
        public bool DisableOriginalGroundWallColliders => disableOriginalGroundWallColliders;
        public bool DisableOriginalSlopeStairCollidersIfOptimized => disableOriginalSlopeStairCollidersIfOptimized;

        public void SetMeta(MapMetaData data)
        {
            mapMeta = data ?? new MapMetaData();
        }

        public void SetModuleRecords(List<MapBundleModuleRecord> records)
        {
            moduleRecords = records ?? new List<MapBundleModuleRecord>(0);
        }

        public void SetFlowField(FlowFieldBakeData data)
        {
            flowFieldBakeData = data ?? new FlowFieldBakeData();
        }

        public void SetLoadAnimation(MapLoadAnimationData data)
        {
            loadAnimationData = data ?? new MapLoadAnimationData();
        }
    }
}
