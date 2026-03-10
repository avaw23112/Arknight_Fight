using Core.Core.Attack;

namespace Core.Core.Actor.Event
{
    /// <summary>
    /// Unified target reference for Actor -> Entity interaction.
    /// </summary>
    public struct ActorTargetRef
    {
        public NetEntityToken EntityToken;

        public bool IsValid => EntityToken.IsValid;

        public static ActorTargetRef FromEntityToken(NetEntityToken token)
        {
            return new ActorTargetRef
            {
                EntityToken = token
            };
        }
        
    }
}
