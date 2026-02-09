namespace Core.Core.StateMachine
{
    public interface ICharacterAttackEvent
    {
        void OnAttack1();


        void OnChargeAttack1();


        void OnPrepareAttack();

        void OnBlockingOrAim();

        void OnCounterattack();

    }
}