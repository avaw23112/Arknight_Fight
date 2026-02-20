using UnityEngine;

namespace Core.Graph.Camera.Mono
{
    public enum LimbType
    {
        Head,
        Body
    }
    public class BodyTag : MonoBehaviour
    {
        public LimbType LimbType;
    }
}   