namespace Core.Core.Attack.Common
{
    //视觉组件
    public interface IAttackReceiver
    {
        void OnAttackHit(in Attack.AttackHitInfo hitInfo);
    }
}
