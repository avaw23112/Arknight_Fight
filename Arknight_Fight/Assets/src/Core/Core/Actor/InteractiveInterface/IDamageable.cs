using Core.Core.Actor.Event;

namespace Core.Core.Actor.InteractiveInterface
{
    public interface IDamageable
    {
        public void OnDamage(Arch.Core.Entity entity,HitInfo hitInfo);
    }
}