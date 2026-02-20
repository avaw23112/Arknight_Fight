using UnityEngine;

namespace Core.Core.StateMachine
{
    public interface ICharacterMoveEvent
    {
        void OnMove(Vector2 moveEvent, float MoveAmount);
     
        void OnJump();
     
        void OnDodge(Vector2 DodgeLocalDirection);
     
        void OnLook(Vector2 LookDelta);
     
        void OnCrouch();
    }
}