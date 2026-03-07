using UnityEngine;

namespace Core.Core.Map.Mono
{
    public class MapCenterComponent : MonoBehaviour
    {
        [SerializeField] private Transform[] spawnPoints;

        public Transform[] SpawnPoints => spawnPoints;
    }
}