using UnityEngine;

namespace Core.Core.Map.Mono
{
    public class GroundModuleComponent : MapModuleBase
    {
        [SerializeField, Min(0f)] private float moveResistance = 1f;
        [SerializeField] private bool isWalkable = true;
        [SerializeField] private GroundHeightPolicy heightPolicy = GroundHeightPolicy.Flat;

        public override MapModuleCategory Category => MapModuleCategory.Ground;

        public float MoveResistance => moveResistance;
        public bool IsWalkable => isWalkable;
        public GroundHeightPolicy HeightPolicy => heightPolicy;
    }
}