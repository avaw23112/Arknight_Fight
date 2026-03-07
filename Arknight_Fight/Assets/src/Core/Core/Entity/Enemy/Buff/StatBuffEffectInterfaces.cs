using Arch;
using Arch.Core;
using Core.Core.Entity.Enemy.Component;
using Core.Core.StatModifier.Buff.Collector;

namespace Core.Core.Entity.Enemy.Buff
{
    public struct StatBuffBuiltinPatch
    {
        public bool HasMoveSpeedMulMin;
        public float MoveSpeedMulMin;
        public bool HasDamageInMulMul;
        public float DamageInMulMul;
        public bool HasInterruptResistAdd;
        public short InterruptResistAdd;
        public EnemyDirtyFlags DirtyFlagsOr;
        public bool MarkBuffDirty;
        public bool HasBehaviorStateOverride;
        public byte BehaviorStateOverride;

        public static StatBuffBuiltinPatch Empty => new StatBuffBuiltinPatch
        {
            HasMoveSpeedMulMin = false,
            MoveSpeedMulMin = 1f,
            HasDamageInMulMul = false,
            DamageInMulMul = 1f,
            HasInterruptResistAdd = false,
            InterruptResistAdd = 0,
            DirtyFlagsOr = EnemyDirtyFlags.None,
            MarkBuffDirty = false,
            HasBehaviorStateOverride = false,
            BehaviorStateOverride = 0
        };
    }

    public struct StatBuffBuiltinContext
    {
        internal StatBuffBuiltinPatch Patch;

        public void SetMoveSpeedMin(float value)
        {
            Patch.HasMoveSpeedMulMin = true;
            Patch.MoveSpeedMulMin = value;
        }

        public void MulDamageIn(float value)
        {
            Patch.HasDamageInMulMul = true;
            Patch.DamageInMulMul = value;
        }

        public void AddInterruptResist(short value)
        {
            Patch.HasInterruptResistAdd = true;
            Patch.InterruptResistAdd = value;
        }

        public void SetBehaviorState(byte value)
        {
            Patch.HasBehaviorStateOverride = true;
            Patch.BehaviorStateOverride = value;
        }

        public void MarkBuffDirty()
        {
            Patch.MarkBuffDirty = true;
        }

        public void MarkDirty(EnemyDirtyFlags flags)
        {
            Patch.DirtyFlagsOr |= flags;
        }
    }

    public interface IStatBuffEffect
    {
        void OnAdded(Arch.Core.Entity owner, in EnemyBuffContainerComponent.RuntimeEvent ev, ref StatBuffBuiltinContext ctx);
        void OnRemoved(Arch.Core.Entity owner, in EnemyBuffContainerComponent.RuntimeEvent ev, ref StatBuffBuiltinContext ctx);
    }

    public interface IStatBuffDefinitionProvider
    {
        EnemyStatBuffDefinition GetDefinition(BuffToken token);
    }

    public interface IStatBuffFrequenceEffect
    {
        void OnFrequence(Arch.Core.Entity owner, EnemyBuffContainerComponent.RuntimeEvent ev, World world);
    }

    public abstract class StatBuffFrequenceEffect<T1> : IStatBuffFrequenceEffect
        where T1 : struct, IComponent
    {
        public void OnFrequence(Arch.Core.Entity owner, EnemyBuffContainerComponent.RuntimeEvent ev, World world)
        {
            EnemyBuffContainerComponent.RuntimeEvent evCopy = ev;
            Arch.Core.Entity source = evCopy.Source;
            if (source == Arch.Core.Entity.Null)
            {
                return;
            }

            QueryDescription q = new QueryDescription().WithAll<T1>();
            world.Query(in q, (Arch.Core.Entity entity, ref T1 c1) =>
            {
                if (entity != source)
                {
                    return;
                }
                OnFrequenceTick(owner, evCopy, ref c1);
            });
        }

        protected abstract void OnFrequenceTick(Arch.Core.Entity owner, EnemyBuffContainerComponent.RuntimeEvent ev, ref T1 c1);
    }

    public abstract class StatBuffFrequenceEffect<T1, T2> : IStatBuffFrequenceEffect
        where T1 : struct, IComponent
        where T2 : struct, IComponent
    {
        public void OnFrequence(Arch.Core.Entity owner, EnemyBuffContainerComponent.RuntimeEvent ev, World world)
        {
            EnemyBuffContainerComponent.RuntimeEvent evCopy = ev;
            Arch.Core.Entity source = evCopy.Source;
            if (source == Arch.Core.Entity.Null)
            {
                return;
            }

            QueryDescription q = new QueryDescription().WithAll<T1, T2>();
            world.Query(in q, (Arch.Core.Entity entity, ref T1 c1, ref T2 c2) =>
            {
                if (entity != source)
                {
                    return;
                }
                OnFrequenceTick(owner, evCopy, ref c1, ref c2);
            });
        }

        protected abstract void OnFrequenceTick(Arch.Core.Entity owner, EnemyBuffContainerComponent.RuntimeEvent ev, ref T1 c1, ref T2 c2);
    }

    public abstract class StatBuffFrequenceEffect<T1, T2, T3> : IStatBuffFrequenceEffect
        where T1 : struct, IComponent
        where T2 : struct, IComponent
        where T3 : struct, IComponent
    {
        public void OnFrequence(Arch.Core.Entity owner, EnemyBuffContainerComponent.RuntimeEvent ev, World world)
        {
            EnemyBuffContainerComponent.RuntimeEvent evCopy = ev;
            Arch.Core.Entity source = evCopy.Source;
            if (source == Arch.Core.Entity.Null)
            {
                return;
            }

            QueryDescription q = new QueryDescription().WithAll<T1, T2, T3>();
            world.Query(in q, (Arch.Core.Entity entity, ref T1 c1, ref T2 c2, ref T3 c3) =>
            {
                if (entity != source)
                {
                    return;
                }
                OnFrequenceTick(owner, evCopy, ref c1, ref c2, ref c3);
            });
        }

        protected abstract void OnFrequenceTick(Arch.Core.Entity owner, EnemyBuffContainerComponent.RuntimeEvent ev, ref T1 c1, ref T2 c2, ref T3 c3);
    }

    public abstract class StatBuffFrequenceEffect<T1, T2, T3, T4> : IStatBuffFrequenceEffect
        where T1 : struct, IComponent
        where T2 : struct, IComponent
        where T3 : struct, IComponent
        where T4 : struct, IComponent
    {
        public void OnFrequence(Arch.Core.Entity owner, EnemyBuffContainerComponent.RuntimeEvent ev, World world)
        {
            EnemyBuffContainerComponent.RuntimeEvent evCopy = ev;
            Arch.Core.Entity source = evCopy.Source;
            if (source == Arch.Core.Entity.Null)
            {
                return;
            }

            QueryDescription q = new QueryDescription().WithAll<T1, T2, T3, T4>();
            world.Query(in q, (Arch.Core.Entity entity, ref T1 c1, ref T2 c2, ref T3 c3, ref T4 c4) =>
            {
                if (entity != source)
                {
                    return;
                }
                OnFrequenceTick(owner, evCopy, ref c1, ref c2, ref c3, ref c4);
            });
        }

        protected abstract void OnFrequenceTick(Arch.Core.Entity owner, EnemyBuffContainerComponent.RuntimeEvent ev, ref T1 c1, ref T2 c2, ref T3 c3, ref T4 c4);
    }

    public abstract class StatBuffFrequenceEffect<T1, T2, T3, T4, T5> : IStatBuffFrequenceEffect
        where T1 : struct, IComponent
        where T2 : struct, IComponent
        where T3 : struct, IComponent
        where T4 : struct, IComponent
        where T5 : struct, IComponent
    {
        public void OnFrequence(Arch.Core.Entity owner, EnemyBuffContainerComponent.RuntimeEvent ev, World world)
        {
            EnemyBuffContainerComponent.RuntimeEvent evCopy = ev;
            Arch.Core.Entity source = evCopy.Source;
            if (source == Arch.Core.Entity.Null)
            {
                return;
            }

            QueryDescription q = new QueryDescription().WithAll<T1, T2, T3, T4, T5>();
            world.Query(in q, (Arch.Core.Entity entity, ref T1 c1, ref T2 c2, ref T3 c3, ref T4 c4, ref T5 c5) =>
            {
                if (entity != source)
                {
                    return;
                }
                OnFrequenceTick(owner, evCopy, ref c1, ref c2, ref c3, ref c4, ref c5);
            });
        }

        protected abstract void OnFrequenceTick(Arch.Core.Entity owner, EnemyBuffContainerComponent.RuntimeEvent ev, ref T1 c1, ref T2 c2, ref T3 c3, ref T4 c4, ref T5 c5);
    }

    public abstract class StatBuffFrequenceEffect<T1, T2, T3, T4, T5, T6> : IStatBuffFrequenceEffect
        where T1 : struct, IComponent
        where T2 : struct, IComponent
        where T3 : struct, IComponent
        where T4 : struct, IComponent
        where T5 : struct, IComponent
        where T6 : struct, IComponent
    {
        public void OnFrequence(Arch.Core.Entity owner, EnemyBuffContainerComponent.RuntimeEvent ev, World world)
        {
            EnemyBuffContainerComponent.RuntimeEvent evCopy = ev;
            Arch.Core.Entity source = evCopy.Source;
            if (source == Arch.Core.Entity.Null)
            {
                return;
            }

            QueryDescription q = new QueryDescription().WithAll<T1, T2, T3, T4, T5, T6>();
            world.Query(in q, (Arch.Core.Entity entity, ref T1 c1, ref T2 c2, ref T3 c3, ref T4 c4, ref T5 c5, ref T6 c6) =>
            {
                if (entity != source)
                {
                    return;
                }
                OnFrequenceTick(owner, evCopy, ref c1, ref c2, ref c3, ref c4, ref c5, ref c6);
            });
        }

        protected abstract void OnFrequenceTick(Arch.Core.Entity owner, EnemyBuffContainerComponent.RuntimeEvent ev, ref T1 c1, ref T2 c2, ref T3 c3, ref T4 c4, ref T5 c5, ref T6 c6);
    }
}
