using Core.Core.Affect.Impact;
using Core.Core.Attack;
using UnityEngine;

namespace Core.Core.Attack.Attack
{ 
    /// <summary>
    /// 已判定命中的信息，包含来源/目标标识、命中点、数值与冲击信息。
    /// 伤害为修正后的最终伤害；冲击强度由 ImpactLevel + Direction 共同描述。
    /// </summary>
    public struct AttackHitInfo
    {
        public NetEntityToken Source;
        public NetEntityToken Target;

        public Vector3 HitPoint;     // 命中点（世界坐标）
        public Vector3 HitNormal;    // 命中表面法线（世界坐标）
        public string HitPart;       // 命中名/部位
        public double TimeStamp;     // 命中时间戳（秒）

        public float Damage;         // 修正后的最终伤害

        public ImpactLevel ImpactLevel;   // 冲击档位
        public Vector3 ImpactDirection;   // 冲击方向（世界坐标，建议归一化）
        public string MaterialTag;        // 质感标签（弱点/装甲/盾牌/肉体等）
    }
}

