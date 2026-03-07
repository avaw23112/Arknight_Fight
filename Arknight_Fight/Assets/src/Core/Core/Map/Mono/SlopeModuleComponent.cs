using UnityEngine;

namespace Core.Core.Map.Mono
{
    public class SlopeModuleComponent : MapModuleBase
    {
        [SerializeField, Min(0f)] private float moveResistance = 1f;
        [SerializeField] private bool isWalkable = true;
        [SerializeField] private GroundHeightPolicy heightPolicy = GroundHeightPolicy.SampleFromCollider;
        [SerializeField, Min(0.0001f)] private float slopeHeightStep = 0.5f;

        public override MapModuleCategory Category => MapModuleCategory.Slope;

        public float MoveResistance => moveResistance;
        public bool IsWalkable => isWalkable;
        public GroundHeightPolicy HeightPolicy => heightPolicy;
        public float SlopeHeightStep => slopeHeightStep;
    }

}