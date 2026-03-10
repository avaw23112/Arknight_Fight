using System;
using UnityEngine;

namespace Core.Core.Actor.Event
{
    public struct LocalCommend_AttackEvent
    {
        public ActorSourceRef Source;
        public ActorTargetRef Target;
        public bool SuppressNetBroadcast;
        public byte InterruptLevel;
        public Vector3 Force;
        public Vector3 HitPoint;
        public uint Flags;

        [Obsolete("Use Target(EntityToken) instead of direct Entity.")]
        public Arch.Core.Entity Entity;

        [Obsolete("Use Source(CharacterToken/EntityToken) instead of direct Entity.")]
        public Arch.Core.Entity SourceEntity;

        public HitInfo HitInfo;
    }
}
