using Core.Core.Manager;
using Core.InputSystem.CharacterControlEvent;
using LayerBase.Core.Event;
using LayerBase.DI;

namespace Core.Core.EventReceiver
{
    public class LocalPlayerEventReceiver
    {
        CharacterManager characterManager;
        IService layerContainer;
        
        public LocalPlayerEventReceiver(CharacterManager characterManager, IService layerContainer)
        {
            this.characterManager = characterManager;
            
            layerContainer.Subscribe<LocalPlayerMoveEvent>(OnLocalPlayerMove);
            layerContainer.Subscribe<LocalPlayerLookEvent>(OnLocalPlayerLook);
            layerContainer.Subscribe<LocalPlayerJumpEvent>(OnLocalPlayerJump);
            layerContainer.Subscribe<LocalPlayerCrouchEvent>(OnLocalPlayerCrouch);
            layerContainer.Subscribe<LocalPlayerDodgeEvent>(OnLocalPlayerDodge);
            layerContainer.Subscribe<LocalPlayerInteractEvent>(OnLocalPlayerInteract);
            layerContainer.Subscribe<LocalPlayerCallUIEvent>(OnLocalPlayerCallUIEvent);
            layerContainer.Subscribe<LocalPlayerAttack1Event>(OnLocalPlayerAttack1);
            layerContainer.Subscribe<LocalPlayerChargeAttack1Event>(OnLocalPlayerChargeAttack1);
            layerContainer.Subscribe<LocalPlayerBlockingOrAimEvent>(OnLocalPlayerBlockingOrAim);
            layerContainer.Subscribe<LocalPlayerCounterattackEvent>(OnLocalPlayerCounterattack);
            layerContainer.Subscribe<LocalPlayerPrepareAttack1Event>(OnLocalPlayerPrepareAttack1);
            layerContainer.Subscribe<LocalPlayerSkill1Event>(OnLocalPlayerSkill1);
            layerContainer.Subscribe<LocalPlayerSkill2Event>(OnLocalPlayerSkill2);
        }
        private EventHandledState OnLocalPlayerMove(in LocalPlayerMoveEvent eventData)
        {
            characterManager.LocalCharacter.StateMachineShell.CurrentStateMachine.OnMove(eventData.MoveVector,eventData.MoveAmount);
            return EventHandledState.Handled;
        }
        private EventHandledState OnLocalPlayerLook(in LocalPlayerLookEvent eventData)
        {
            characterManager.LocalCharacter.StateMachineShell.CurrentStateMachine.OnLook(eventData.LookDelta);
            return EventHandledState.Handled;
        }
        private EventHandledState OnLocalPlayerJump(in LocalPlayerJumpEvent eventData)
        {
            characterManager.LocalCharacter.StateMachineShell.CurrentStateMachine.OnJump();
            return EventHandledState.Handled;
        }
        private EventHandledState OnLocalPlayerCrouch(in LocalPlayerCrouchEvent eventData)
        {
            characterManager.LocalCharacter.StateMachineShell.CurrentStateMachine.OnCrouch();
            return EventHandledState.Handled;
        }
        private EventHandledState OnLocalPlayerDodge(in LocalPlayerDodgeEvent eventData)
        {
            characterManager.LocalCharacter.StateMachineShell.CurrentStateMachine.OnDodge(eventData.DodgeLocalDirection);
            return EventHandledState.Handled;
        }
        private EventHandledState OnLocalPlayerInteract(in LocalPlayerInteractEvent eventData)
        {
            characterManager.LocalCharacter.StateMachineShell.CurrentStateMachine.OnInteractive();
            return EventHandledState.Handled;
        }
        public EventHandledState OnLocalPlayerAttack1(in LocalPlayerAttack1Event eventData)
        {
            characterManager.LocalCharacter.StateMachineShell.CurrentStateMachine.OnAttack1();
            return EventHandledState.Handled;
        }
        private EventHandledState OnLocalPlayerChargeAttack1(in LocalPlayerChargeAttack1Event eventData)
        {
            characterManager.LocalCharacter.StateMachineShell.CurrentStateMachine.OnChargeAttack1();
            return EventHandledState.Handled;
        }
        private EventHandledState OnLocalPlayerBlockingOrAim(in LocalPlayerBlockingOrAimEvent eventData)
        {
            characterManager.LocalCharacter.StateMachineShell.CurrentStateMachine.OnBlockingOrAim();
            return EventHandledState.Handled;
        }
        private EventHandledState OnLocalPlayerCounterattack(in LocalPlayerCounterattackEvent eventData)
        {
            characterManager.LocalCharacter.StateMachineShell.CurrentStateMachine.OnCounterattack();
            return EventHandledState.Handled;
        }
        private EventHandledState OnLocalPlayerPrepareAttack1(in LocalPlayerPrepareAttack1Event eventData)
        {
            characterManager.LocalCharacter.StateMachineShell.CurrentStateMachine.OnPrepareAttack1();
            return EventHandledState.Handled;
        }
        private EventHandledState OnLocalPlayerCallUIEvent(in LocalPlayerCallUIEvent eventData)
        {
            characterManager.LocalCharacter.StateMachineShell.CurrentStateMachine.OnCallUI();
            return EventHandledState.Handled;
        }
        private EventHandledState OnLocalPlayerSkill1(in LocalPlayerSkill1Event eventData)
        {
            characterManager.LocalCharacter.StateMachineShell.CurrentStateMachine.OnSkill1();
            return EventHandledState.Handled;
        }
        private EventHandledState OnLocalPlayerSkill2(in LocalPlayerSkill2Event eventData)
        {
            characterManager.LocalCharacter.StateMachineShell.CurrentStateMachine.OnSkill2();
            return EventHandledState.Handled;
        }
    }
}