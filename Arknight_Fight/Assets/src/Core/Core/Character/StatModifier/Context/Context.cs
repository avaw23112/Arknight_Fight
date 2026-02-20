using System;
using System.Collections.Generic;
using Arch.Tools;
using Core.Core.StatModifier.Modifier;

namespace Core.Core.StatModifier.Context
{
    /// <summary>
    /// 数值上下文：承载 BaseStat、分桶修饰器、缓存与脏标记。
    /// 按需重算：仅 Dirty 时在 GetFinal 里重算，避免每帧排序/计算。
    /// </summary>
    public class Context<TStat> where TStat : struct
    {
        private TStat BaseStat;
        private TStat finalCache;
        
        public Type StatType => typeof(TStat);
        public bool Dirty { get; private set; } = true;
        public uint Version { get; private set; }
        public string LastDirtyReason { get; private set; } = string.Empty;

        private readonly ModifierBuckets<TStat> buckets = new ModifierBuckets<TStat>();

        public Context(in TStat baseStat)
        {
            BaseStat = baseStat;
            finalCache = baseStat;
        }

        public void SetBaseStat(in TStat newBase, string reason = "BaseChanged")
        {
            BaseStat = newBase;
            MarkDirty(reason);
        }

        public void InjectModifier(IStatModifier<TStat> modifier, string reason = "ModifierAdded")
        {
            if (modifier == null)
            {
                ArchLog.LogError("无效修改器");
                return;
            }

            buckets.Add(modifier);
            MarkDirty(reason);
        }

        public void RemoveModifier(IStatModifier<TStat> modifier, string reason = "ModifierRemoved")
        {
            if (buckets.Remove(modifier))
            {
                MarkDirty(reason);
            }
        }

        public void RemoveModifier(string modifierName, string reason = "ModifierRemovedByName")
        {
            var removed = buckets.RemoveByName(modifierName);
            if (removed > 0)
            {
                MarkDirty(reason);
            }
        }

        public void MarkDirty(string reason = "")
        {
            Dirty = true;
            Version++;
            LastDirtyReason = reason;
        }

        public ref readonly TStat GetFinal()
        {
            if (Dirty)
            {
                finalCache = BaseStat;
                buckets.ApplyAll(in BaseStat, ref finalCache);
                Dirty = false;
            }

            return ref finalCache;
        }

        public IReadOnlyList<IStatModifier<TStat>> GetModifiersSnapshot()
        {
            return buckets.Flatten();
        }
    }
}
