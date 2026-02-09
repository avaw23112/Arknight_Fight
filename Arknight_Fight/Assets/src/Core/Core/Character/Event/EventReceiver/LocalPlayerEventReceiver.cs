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
        CharacterEventDelayHandler eventDelayHandler;
        WeaponEventDelayHandler weaponEventDelayHandler;
        
        public LocalPlayerEventReceiver(CharacterManager characterManager, IService layerContainer,IServiceCollection serviceCollection)
        {
            this.characterManager = characterManager;
            
            layerContainer.Subscribe<LocalPlayerInteractEvent>(OnLocalPlayerInteract);
            layerContainer.Subscribe<LocalPlayerCallUIEvent>(OnLocalPlayerCallUIEvent);

            eventDelayHandler = new CharacterEventDelayHandler()
            {
                OnPlayerMove = layerContainer.SubscribeDelay<LocalPlayerMoveEvent>(),
                OnPlayerLook = layerContainer.SubscribeDelay<LocalPlayerLookEvent>(),
                OnPlayerJump = layerContainer.SubscribeDelay<LocalPlayerJumpEvent>(),
                OnPlayerCrouch = layerContainer.SubscribeDelay<LocalPlayerCrouchEvent>(),
                OnPlayerDodge = layerContainer.SubscribeDelay<LocalPlayerDodgeEvent>(),
                
            };
            weaponEventDelayHandler = new WeaponEventDelayHandler()
            {
                OnPlayerAttack1 = layerContainer.SubscribeDelay<LocalPlayerAttack1Event>(),
                OnPlayerChargeAttack1 = layerContainer.SubscribeDelay<LocalPlayerChargeAttack1Event>(),
                OnPlayerBlockingOrAim = layerContainer.SubscribeDelay<LocalPlayerBlockingOrAimEvent>(),
                OnPlayerCounterattack = layerContainer.SubscribeDelay<LocalPlayerCounterattackEvent>(),
                OnPlayerPrepareAttack1 = layerContainer.SubscribeDelay<LocalPlayerPrepareAttack1Event>(),
                OnPlayerSkill1 = layerContainer.SubscribeDelay<LocalPlayerSkill1Event>(),
                OnPlayerSkill2 = layerContainer.SubscribeDelay<LocalPlayerSkill2Event>()
            };

            serviceCollection.AddSingleton<CharacterEventDelayHandler>(eventDelayHandler);
            serviceCollection.AddSingleton<WeaponEventDelayHandler>(weaponEventDelayHandler);
        }
        private EventHandledState OnLocalPlayerCallUIEvent(in LocalPlayerCallUIEvent eventData)
        {
            //TODO:接上UI系统
            return EventHandledState.Handled;
        }
        private EventHandledState OnLocalPlayerInteract(in LocalPlayerInteractEvent eventData)
        {
            //TODO:接上交互系统，角色交互有如捡道具毫无影响的功能，或者也有使用关卡点直接锁死角色状态的功能。总之不需要暴露给角色状态机本身   
            return EventHandledState.Handled;
        }
    }
}