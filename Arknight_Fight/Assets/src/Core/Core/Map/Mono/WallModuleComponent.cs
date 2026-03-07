using UnityEngine;

namespace Core.Core.Map.Mono
{
    public class WallModuleComponent : MapModuleBase
    {
        [SerializeField] private bool usePseudoInfiniteHeight = true;
        [SerializeField, Min(0.1f)] private float pseudoInfiniteHeight = 1000f;

        public override MapModuleCategory Category => MapModuleCategory.Wall;

        public bool UsePseudoInfiniteHeight => usePseudoInfiniteHeight;
        public float PseudoInfiniteHeight => pseudoInfiniteHeight;
    }
}