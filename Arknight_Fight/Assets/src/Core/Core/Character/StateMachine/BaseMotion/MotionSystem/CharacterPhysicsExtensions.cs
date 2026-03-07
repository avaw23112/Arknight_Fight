using Arch.Core.Extensions;
using Core.Entity;
using Core.Graph.PhysicsWrapper;

namespace Core.Core.StateMachine.BaseMotion
{
    public static class CharacterPhysicsExtensions
    {
        public static bool IsGrounded(this Character character)
        {
            return character.Entity.Get<PhysicsContactComponent>().State.IsGrounded;
        }
    }
}
