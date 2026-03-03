using Arch.Core.Extensions;
using Core.Graph.PhysicsWrapper;

namespace Assets.HotFix.Test.CharacterTest.Character
{
    public static class CharacterPhysicsSystem
    {
        public static bool IsGrounded(this Core.Entity.Character character)
        {
            return character.Entity.Get<PhysicsContactComponent>().State.IsGrounded;
        }
    }
}