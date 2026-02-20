

using UnityEngine;

namespace Core.InputSystem.CharacterControlEvent
{
    public struct LocalPlayerMoveEvent
    {
        public Vector2 MoveVector;
        public  float MoveAmount;
    }

    public struct LocalPlayerJumpEvent
    {
        
    }

    public struct LocalPlayerDodgeEvent
    {
        public Vector2 DodgeLocalDirection;
    }

    public struct LocalPlayerLookEvent
    {
        public Vector2 LookDelta;
    }

    public struct LocalPlayerCrouchEvent
    {
        
    }

    /// <summary>设置相机视角灵敏度（绝对值，建议 0.01 ~ 5）。</summary>
    public struct LocalPlayerSetSensitivityEvent
    {
        public float Sensitivity;
    }

    /// <summary>设置基础 FOV（绝对值，建议 30 ~ 120）。</summary>
    public struct LocalPlayerSetFovEvent
    {
        public float Fov;
        /// <summary>平滑时长，秒；0 为立即。</summary>
        public float BlendSeconds;
    }

}
