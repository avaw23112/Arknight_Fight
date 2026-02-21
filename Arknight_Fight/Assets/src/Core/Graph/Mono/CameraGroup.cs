using Cinemachine;
using UnityEngine;

namespace Core.Graph.Camera.Mono
{
    public class CameraGroup : MonoBehaviour
    {
        public CinemachineVirtualCamera FirstPersonCam;
        public CinemachineVirtualCamera ThirdPersonCam;
        public CameraViewMode CameraViewMode;
    }
}