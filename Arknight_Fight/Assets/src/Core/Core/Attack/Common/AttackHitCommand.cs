using Core.Core.Affect.Impact;
using Core.Core.Attack.Attack;
using System.Collections.Generic;

namespace Core.Core.Attack.Common
{
    /// <summary>网络/本地共用的攻击命中命令。</summary>
    public struct AttackHitCommand
    {
        public AttackCommandId CommandId;
        public AttackHitInfo HitInfo;
    }

    /// <summary>批量命令，用于网络打包/批处理。</summary>
    public struct AttackHitBatchCommand
    {
        public List<AttackHitCommand> Commands;
    }
}
