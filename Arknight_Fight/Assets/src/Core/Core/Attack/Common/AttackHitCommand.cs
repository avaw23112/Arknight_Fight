using Core.Core.Affect.Impact;
using Core.Core.Attack.Attack;
using System.Collections.Generic;
using UnityEngine;

namespace Core.Core.Attack.Common
{
    /// <summary>Shared hit command for local and network paths.</summary>
    public struct AttackHitCommand
    {
        public AttackCommandId CommandId;
        public AttackHitInfo HitInfo;

        /// <summary>
        /// Helper: auto-generate a unique command ID and ensure timestamp is set.
        /// Caller only needs to supply hit info and sender ID (attacker's net/entity ID).
        /// </summary>
        public AttackHitCommand(in AttackHitInfo hitInfo)
        {
            ulong senderId = hitInfo.Source.Value;
            var info = hitInfo;
            var ts = info.TimeStamp > 0 ? info.TimeStamp : Time.realtimeSinceStartup;
            info.TimeStamp = ts;
            
            CommandId = AttackCommandIdGenerator.Next(senderId, ts);
            HitInfo = info;
        }
    }

    /// <summary>Batch command for network packing / batch processing.</summary>
    public struct AttackHitBatchCommand
    {
        public List<AttackHitCommand> Commands;
    }
}
