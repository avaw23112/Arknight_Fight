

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

}