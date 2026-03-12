using Arch;

namespace Core.Core.Entity.Component
{
    public enum MotionState
    {
        None,
        Idle,
        Move,
        Jump,
        Crouch,
        Dodge,
    }

    public enum CombatState
    {
        None,
        Idle,
        Block,
        BlockAttack,
        BlockPush,
        Prepare_1,
        Prepare_2,
        Prepare_3,
        Prepare_4,
        LightAttack_1,
        LightAttack_2,
        LightAttack_3,
        LightAttack_4,
        HeavyAttack_1,
        HeavyAttack_2,
        HeavyAttack_3,
        HeavyAttack_4,
    }
    
    public struct StateMachineComponent : IComponent
    {
        public MotionState motionState;
        public CombatState combatState;
    }
}