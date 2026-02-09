using Core.InputSystem.CharacterControlEvent;
using LayerBase.Event.Delay;

namespace Core.Core.EventReceiver
{
    public interface EventDelayHandler
    {
        
    }
    
    /// <summary>
    /// 给角色状态机使用的事件延迟发布器
    /// </summary>
    public class CharacterEventDelayHandler : EventDelayHandler
    {
       public IDelayPublisher<LocalPlayerMoveEvent> OnPlayerMove;
       public IDelayPublisher<LocalPlayerLookEvent> OnPlayerLook;
       public IDelayPublisher<LocalPlayerJumpEvent> OnPlayerJump;
       public IDelayPublisher<LocalPlayerCrouchEvent> OnPlayerCrouch;
       public IDelayPublisher<LocalPlayerDodgeEvent> OnPlayerDodge;
    }
    
    /// <summary>
    /// 给武器状态机使用的事件延迟发布器
    /// </summary>
    public class WeaponEventDelayHandler : EventDelayHandler
    {
        public IDelayPublisher<LocalPlayerAttack1Event> OnPlayerAttack1;
        public IDelayPublisher<LocalPlayerChargeAttack1Event> OnPlayerChargeAttack1;
        public IDelayPublisher<LocalPlayerBlockingOrAimEvent> OnPlayerBlockingOrAim;
        public IDelayPublisher<LocalPlayerCounterattackEvent> OnPlayerCounterattack;
        public IDelayPublisher<LocalPlayerPrepareAttack1Event> OnPlayerPrepareAttack1;
        public IDelayPublisher<LocalPlayerSkill1Event> OnPlayerSkill1;
        public IDelayPublisher<LocalPlayerSkill2Event> OnPlayerSkill2;
    }
}