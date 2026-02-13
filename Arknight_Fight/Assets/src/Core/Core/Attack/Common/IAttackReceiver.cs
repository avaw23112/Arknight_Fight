namespace Core.Core.Attack.Common
{
    //视觉组件
    public interface IAttackReceiver
    {
        void OnAttackReceived(in Attack.AttackHitInfo hitInfo);
    }
}
