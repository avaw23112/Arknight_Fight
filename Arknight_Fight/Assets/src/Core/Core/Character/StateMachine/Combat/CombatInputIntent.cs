namespace Core.Core.StateMachine.Combat
{
    public enum CombatInputIntent : byte
    {
        None = 0,
        Prepare = 1,
        LightAttack = 2,
        HeavyAttack = 3,
        Block = 4,
        BlockAttack = 5,
    }
}
