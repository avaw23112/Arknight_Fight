using Core.Core.Attack;
using Core.Net;

namespace Core.Core.Actor.Event
{
    /// <summary>
    /// Unified source reference for Character/Entity driven attacks.
    /// </summary>
    public struct ActorSourceRef
    {
        public NetworkIdentifyToken CharacterToken;
        public NetEntityToken EntityToken;

        public bool IsValid => CharacterToken.IsValid || EntityToken.IsValid;

        public static ActorSourceRef FromCharacter(NetworkIdentifyToken token)
        {
            return new ActorSourceRef
            {
                CharacterToken = token,
                EntityToken = NetEntityToken.None
            };
        }

        public static ActorSourceRef FromEntityToken(NetEntityToken token)
        {
            return new ActorSourceRef
            {
                CharacterToken = NetworkIdentifyToken.None,
                EntityToken = token
            };
        }
    }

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
