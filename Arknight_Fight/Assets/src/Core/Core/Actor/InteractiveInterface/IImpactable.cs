using Core.Core.Actor.Event;

namespace Core.Core.Actor.InteractiveInterface
{
    public interface IImpactable
    {
        public void OnImpact(Arch.Core.Entity entity,HitInfo hitInfo);
    }
}