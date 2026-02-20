using System.Collections.Generic;

namespace Core.Core.StatModifier.Modifier
{
    /// <summary>
    /// 修饰器分桶容器：AddFlat → AddPct → MulPct。
    /// </summary>
    public class ModifierBuckets<TStat> where TStat : struct
    {
        private readonly List<IStatModifier<TStat>> addFlat = new List<IStatModifier<TStat>>();
        private readonly List<IStatModifier<TStat>> addPct = new List<IStatModifier<TStat>>();
        private readonly List<IStatModifier<TStat>> mulPct = new List<IStatModifier<TStat>>();

        public void Add(IStatModifier<TStat> mod)
        {
            switch (mod.Op)
            {
                case Op.AddFlat:
                    addFlat.Add(mod);
                    break;
                case Op.AddPct:
                    addPct.Add(mod);
                    break;
                case Op.MulPct:
                    mulPct.Add(mod);
                    break;
            }
        }

        public bool Remove(IStatModifier<TStat> mod)
        {
            return addFlat.Remove(mod) || addPct.Remove(mod) || mulPct.Remove(mod);
        }

        public int RemoveByName(string modifierName)
        {
            int removed = 0;
            removed += addFlat.RemoveAll(m => m.GetType().Name == modifierName);
            removed += addPct.RemoveAll(m => m.GetType().Name == modifierName);
            removed += mulPct.RemoveAll(m => m.GetType().Name == modifierName);
            return removed;
        }

        public void ApplyAll(in TStat origin, ref TStat stat)
        {
            ApplyBucket(addFlat, in origin, ref stat);
            ApplyBucket(addPct, in origin, ref stat);
            ApplyBucket(mulPct, in origin, ref stat);
        }

        private static void ApplyBucket(IEnumerable<IStatModifier<TStat>> bucket, in TStat origin, ref TStat stat)
        {
            foreach (var mod in bucket)
            {
                if (!mod.IsActive(in stat))
                {
                    continue;
                }

                mod.Apply(in origin, ref stat);
            }
        }

        public IReadOnlyList<IStatModifier<TStat>> Flatten()
        {
            var list = new List<IStatModifier<TStat>>(addFlat.Count + addPct.Count + mulPct.Count);
            list.AddRange(addFlat);
            list.AddRange(addPct);
            list.AddRange(mulPct);
            return list;
        }
    }
}
