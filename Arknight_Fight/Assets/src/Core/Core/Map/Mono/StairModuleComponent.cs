using UnityEngine;

namespace Core.Core.Map.Mono
{
    public class StairModuleComponent : MapModuleBase
    {
        [SerializeField, Min(0.0001f)] private float stepHeight = 0.2f;
        [SerializeField, Min(0.0001f)] private float stepDepth = 0.3f;
        [SerializeField] private bool isWalkable = true;

        public override MapModuleCategory Category => MapModuleCategory.Stair;

        public float StepHeight => stepHeight;
        public float StepDepth => stepDepth;
        public bool IsWalkable => isWalkable;
    }
}