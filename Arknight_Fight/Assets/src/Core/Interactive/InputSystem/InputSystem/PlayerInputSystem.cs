using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Core.InputSystem
{
    /// <summary>
    /// 构建一个事件式的输入系统
    /// </summary>
    public class PlayerInputSystem : PlayerController.IPlayerActions, IDisposable
    {
        PlayerController playerController;
        
        public float HoldThreshold = 0.35f; // Long press threshold in seconds
        public float InputPersistenceTime = 0.35f;//输入暂留
        
        

        Vector2 moveVector;
        float moveAmount;
        Vector2 lookDelta;

        bool attack1Pressed;
        bool attack2Pressed;
        bool interactPressed;
        bool crouchPressed;
        bool jumpPressed;
        bool skill1Pressed;
        bool skill2Pressed;

        bool attack1Released;
        bool attack2Released;
        
        bool attack1ShortPressed;
        bool attack1LongPressed;
        bool attack2ShortPressed;
        bool attack2LongPressed;
        bool interactShortPressed;
        bool interactLongPressed;
        bool crouchShortPressed;
        bool crouchLongPressed;
        bool jumpShortPressed;
        bool jumpLongPressed;
        bool skill1ShortPressed;
        bool skill1LongPressed;
        bool skill2ShortPressed;
        bool skill2LongPressed;

        bool attack1AfterAttack2;
        bool attack2AfterAttack1;
        bool isCallUI;

        float attack1PressedTime = -1f;
        float attack2PressedTime = -1f;
        float interactPressedTime = -1f;
        float crouchPressedTime = -1f;
        float jumpPressedTime = -1f;
        float skill1PressedTime = -1f;
        float skill2PressedTime = -1f;
        
        public PlayerInputSystem(PlayerController PlayerController)
        {
            playerController = PlayerController;
            playerController.Player.SetCallbacks(this);
        }
        public void Enable()
        {
            playerController.Player.Enable();
        }
        public void Dispose()
        {
            playerController.Player.Disable();
        }

        public Vector2 MoveVector => moveVector;
        public float MoveAmount => moveAmount;
        public Vector2 LookDelta => lookDelta;

        public bool IsAttack1Pressed => attack1Pressed;
        public bool IsAttack2Pressed => attack2Pressed;
        public bool IsInteractPressed => interactPressed;
        public bool IsCrouchPressed => crouchPressed;
        public bool IsJumpPressed => jumpPressed;
        public bool IsSkill1Pressed => skill1Pressed;
        public bool IsSkill2Pressed => skill2Pressed;

        public bool IsCallUI => isCallUI;
        
        public bool IsAttack1Released => attack1Released;
        public bool IsAttack2Released => attack2Released;
        

        public bool IsAttack1ShortPressed => attack1ShortPressed;
        public bool IsAttack1LongPressed => attack1LongPressed;
        public bool IsAttack2ShortPressed => attack2ShortPressed;
        public bool IsAttack2LongPressed => attack2LongPressed;
        public bool IsInteractShortPressed => interactShortPressed;
        public bool IsInteractLongPressed => interactLongPressed;
        public bool IsCrouchShortPressed => crouchShortPressed;
        public bool IsCrouchLongPressed => crouchLongPressed;
        public bool IsJumpShortPressed => jumpShortPressed;
        public bool IsJumpLongPressed => jumpLongPressed;
        public bool IsSkill1ShortPressed => skill1ShortPressed;
        public bool IsSkill1LongPressed => skill1LongPressed;
        public bool IsSkill2ShortPressed => skill2ShortPressed;
        public bool IsSkill2LongPressed => skill2LongPressed;

        public bool IsAttack1AfterAttack2 => attack1AfterAttack2;
        public bool IsAttack2AfterAttack1 => attack2AfterAttack1;
        
        /// <summary>
        /// Clear per-frame short/long/release flags while keeping held state.
        /// </summary>
        public void Reset()
        {
            moveVector = Vector2.zero;
            moveAmount = 0f;
            lookDelta = Vector2.zero;

            attack1Released = false;
            attack2Released = false;
            
            attack1ShortPressed = false;
            attack1LongPressed = false;
            attack2ShortPressed = false;
            attack2LongPressed = false;
            attack1Released = false;
            attack2Released = false;
            interactShortPressed = false;
            interactLongPressed = false;
            crouchShortPressed = false;
            crouchLongPressed = false;
            jumpShortPressed = false;
            jumpLongPressed = false;
            skill1ShortPressed = false;
            skill1LongPressed = false;
            skill2ShortPressed = false;
            skill2LongPressed = false;

            attack1AfterAttack2 = false;
            attack2AfterAttack1 = false;
            
            isCallUI = false;
        }

        public void OnMove(InputAction.CallbackContext context)
        {
            if (context.canceled)
            {
                moveVector = Vector2.zero;
                moveAmount = 0f;
                return;
            }

            var value = context.ReadValue<Vector2>();
            moveVector = value;
            moveAmount = Mathf.Clamp01(value.magnitude);
        }

        public void OnLook(InputAction.CallbackContext context)
        {
            lookDelta = context.canceled ? Vector2.zero : context.ReadValue<Vector2>();
        }
        public void OnCallUI(InputAction.CallbackContext context)
        {
            isCallUI = true;
        }
        public void OnAttack1(InputAction.CallbackContext context)
        {
            if (context.started && attack2PressedTime >= 0f)
            {
                attack1AfterAttack2 = true;
            }
            HandlePress(context, ref attack1Pressed, ref attack1ShortPressed, ref attack1LongPressed, ref attack1Released, ref attack1PressedTime);
        }

        public void OnAttack2(InputAction.CallbackContext context)
        {
            if (context.started && attack1PressedTime >= 0f)
            {
                attack2AfterAttack1 = true;
            }
            HandlePress(context, ref attack2Pressed, ref attack2ShortPressed, ref attack2LongPressed, ref attack2Released, ref attack2PressedTime);
        }

        public void OnInteract(InputAction.CallbackContext context)
        {
            HandlePress(context, ref interactPressed, ref interactShortPressed, ref interactLongPressed, ref interactPressedTime);
        }

        public void OnCrouch(InputAction.CallbackContext context)
        {
            HandlePress(context, ref crouchPressed, ref crouchShortPressed, ref crouchLongPressed, ref crouchPressedTime);
        }

        public void OnJump(InputAction.CallbackContext context)
        {
            HandlePress(context, ref jumpPressed, ref jumpShortPressed, ref jumpLongPressed, ref jumpPressedTime);
        }

        public void OnSkill2(InputAction.CallbackContext context)
        {
            HandlePress(context, ref skill2Pressed, ref skill2ShortPressed, ref skill2LongPressed, ref skill2PressedTime);
        }

        public void OnSkill1(InputAction.CallbackContext context)
        {
            HandlePress(context, ref skill1Pressed, ref skill1ShortPressed, ref skill1LongPressed, ref skill1PressedTime);
        }



        // Overload for inputs that don't need a release flag
        void HandlePress(InputAction.CallbackContext context,
                         ref bool isPressed,
                         ref bool shortPressed,
                         ref bool longPressed,
                         ref float pressedTime)
        {
            bool released = false;
            HandlePress(context, ref isPressed, ref shortPressed, ref longPressed, ref released, ref pressedTime);
        }

        void HandlePress(InputAction.CallbackContext context,
                         ref bool isPressed,
                         ref bool shortPressed,
                         ref bool longPressed,
                         ref bool released,
                         ref float pressedTime)
        {
            // Pressed: initialize
            isPressed = true;
            if (context.started)
            {
                pressedTime = Time.time;
                released = false;
                return;
            }

            // Only on release decide tap vs hold (default to long)
            if (context.canceled)
            {
                released = true;
                isPressed = false;
                float duration = pressedTime < 0f ? 0f : Time.time - pressedTime;
                if (duration < HoldThreshold)
                {
                    shortPressed = true;
                }
                else
                {
                    longPressed = true;
                }
                pressedTime = -1f;
            }
        }
    }
}
