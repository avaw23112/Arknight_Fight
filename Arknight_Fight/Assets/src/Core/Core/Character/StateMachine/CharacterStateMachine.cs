using Core.Core.Event;
using Core.Core.StateMachine.Collector;
using Core.Entity;
using LayerBase.LayerHub;
using Layers;
using UnityEngine;

namespace Core.Core.StateMachine
{
    public abstract class CharacterStateMachine:StateMachine,ICharacterEvent
    {
        public Character Character { get; set; } 
        
        protected void ChangeTo<T>() where T:CharacterStateMachine
        {
            if (Character == null)
            {
                return;
            }

            if (!Character.IsLocalCharacter)
            {
                return;
            }
            
            LayerHub.ResolveInstance<CoreLayer>().Bubble(new LocalCommend_ChangeCharacterState()
            {
                 changeToStateToken = StateMachineRegistrar.GetToken<T>(),
                 character = Character
            });
        }
        
        public virtual void OnAttack1()
        {
            
        }
        public virtual void OnChargeAttack1()
        {
        }

        public virtual void OnPrepareAttack1()
        {
        }

        public virtual void OnBlockingOrAim()
        {
        }

        public virtual void OnCounterattack()
        {
        }

        public virtual void OnInteractive()
        {
        }

        public virtual void OnMove(Vector2 moveEvent, float MoveAmount)
        {
        }

        public virtual void OnJump()
        {
        }

        public virtual void OnDodge(Vector2 DodgeLocalDirection)
        {
        }

        public virtual void OnLook(Vector2 LookDelta)
        {
        }

        public virtual void OnCrouch()
        {
        }

        public virtual void OnSkill1()
        {
        }

        public virtual void OnSkill2()
        {
        }

        public virtual void OnCallUI()
        {
        }
    }
}