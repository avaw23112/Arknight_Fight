using System;
using System.Collections.Generic;
using Core.Core.StatModifier.Modifier;

namespace Core.Core.StateMachine.StateMachineShell
{
    /// <summary>
    /// Convenience wrapper for hooks without extra input args.
    /// </summary>
    public sealed class StateMachineHook<TReturn> : StateMachineHook<StateMachineHook<TReturn>.Unit, TReturn>
    {
        public delegate void SimpleHook(ref TReturn result);
        public void Add(Op op, SimpleHook hook)
        {
            if (hook == null) throw new ArgumentNullException(nameof(hook));
            base.Add(op, (in Unit _, ref TReturn r) => hook(ref r));
        }
        public void Remove(Op op, SimpleHook hook)
        {
            if (hook == null) throw new ArgumentNullException(nameof(hook));
            base.Remove(op, (in Unit _, ref TReturn r) => hook(ref r));
        }
        public void Invoke(ref TReturn initialValue)
        {
            base.Invoke(default,ref initialValue);
        }
        public readonly struct Unit
        {
        }
    }
    
    /// <summary>
    /// Strongly-typed hook container with three ordered buckets:
    /// AddFlat -> AddPct -> MulPct. Hooks receive an input argument object
    /// and a ref result that is threaded through all delegates.
    /// </summary>
    /// <typeparam name="T1">Input argument type (can be a struct bundling multiple values).</typeparam>
    /// <typeparam name="TReturn">Accumulator / return value type.</typeparam>
    public class StateMachineHook<T1, TReturn>
    {
        public delegate void Hook(in T1 args, ref TReturn result);

        private readonly List<Hook> addFlat = new List<Hook>();
        private readonly List<Hook> addPct = new List<Hook>();
        private readonly List<Hook> mulPct = new List<Hook>();

        public void Add(Op op, Hook hook)
        {
            if (hook == null) throw new ArgumentNullException(nameof(hook));
            GetBucket(op).Add(hook);
        }

        public void Remove(Op op,Hook hook)
        {
            if (hook == null) throw new ArgumentNullException(nameof(hook));
            GetBucket(op).Remove(hook);
        }

        public void Invoke(in T1 initial, ref TReturn accumulation)
        {
            RunBuckets(in initial, ref accumulation);
        }

        private void RunBuckets(in T1 args, ref TReturn ret)
        {
            InvokeBucket(addFlat, in args, ref ret);
            InvokeBucket(addPct, in args, ref ret);
            InvokeBucket(mulPct, in args, ref ret);
        }

        private static void InvokeBucket(IEnumerable<Hook> bucket, in T1 args, ref TReturn ret)
        {
            foreach (var hook in bucket)
            {
                hook(in args, ref ret);
            }
        }

        private List<Hook> GetBucket(Op op)
        {
            switch (op)
            {
                case Op.AddFlat: return addFlat;
                case Op.AddPct:  return addPct;
                case Op.MulPct:  return mulPct;
                default:
                    throw new ArgumentOutOfRangeException(nameof(op), op, "Unsupported op for state machine hook.");
            }
        }
    }

    /// <summary>
    /// Hook wrapper with two input parameters.
    /// </summary>
    public sealed class StateMachineHook<T1, T2, TReturn> : StateMachineHook<StateMachineHook<T1, T2, TReturn>.Args, TReturn>
    {
        public delegate void SimpleHook(in T1 arg1, in T2 arg2, ref TReturn result);

        public void Add(Op op, SimpleHook hook)
        {
            if (hook == null) throw new ArgumentNullException(nameof(hook));
            base.Add(op, (in Args args, ref TReturn r) => hook(in args.Arg1, in args.Arg2, ref r));
        }

        public void Remove(Op op, SimpleHook hook)
        {
            if (hook == null) throw new ArgumentNullException(nameof(hook));
            base.Remove(op, (in Args args, ref TReturn r) => hook(in args.Arg1, in args.Arg2, ref r));
        }

        public void Invoke(T1 initial1, T2 initial2, ref TReturn accumulation)
        {
            base.Invoke(new Args(initial1, initial2), ref accumulation);
        }

        public readonly struct Args
        {
            public readonly T1 Arg1;
            public readonly T2 Arg2;
            public Args(T1 arg1, T2 arg2)
            {
                Arg1 = arg1;
                Arg2 = arg2;
            }
        }
    }

    /// <summary>
    /// Hook wrapper with three input parameters.
    /// </summary>
    public sealed class StateMachineHook<T1, T2, T3, TReturn> : StateMachineHook<StateMachineHook<T1, T2, T3, TReturn>.Args, TReturn>
    {
        public delegate void SimpleHook(in T1 arg1, in T2 arg2, in T3 arg3, ref TReturn result);

        public void Add(Op op, SimpleHook hook)
        {
            if (hook == null) throw new ArgumentNullException(nameof(hook));
            base.Add(op, (in Args args, ref TReturn r) => hook(in args.Arg1, in args.Arg2, in args.Arg3, ref r));
        }

        public void Remove(Op op, SimpleHook hook)
        {
            if (hook == null) throw new ArgumentNullException(nameof(hook));
            base.Remove(op, (in Args args, ref TReturn r) => hook(in args.Arg1, in args.Arg2, in args.Arg3, ref r));
        }

        public void Invoke(T1 arg1, T2 arg2, T3 arg3, ref TReturn accumulation)
        {
            base.Invoke(new Args(arg1, arg2, arg3), ref accumulation);
        }

        public readonly struct Args
        {
            public readonly T1 Arg1;
            public readonly T2 Arg2;
            public readonly T3 Arg3;
            public Args(T1 arg1, T2 arg2, T3 arg3)
            {
                Arg1 = arg1;
                Arg2 = arg2;
                Arg3 = arg3;
            }
        }
    }

    /// <summary>
    /// Hook wrapper with four input parameters.
    /// </summary>
    public sealed class StateMachineHook<T1, T2, T3, T4, TReturn> : StateMachineHook<StateMachineHook<T1, T2, T3, T4, TReturn>.Args, TReturn>
    {
        public delegate void SimpleHook(in T1 arg1, in T2 arg2, in T3 arg3, in T4 arg4, ref TReturn result);

        public void Add(Op op, SimpleHook hook)
        {
            if (hook == null) throw new ArgumentNullException(nameof(hook));
            base.Add(op, (in Args args, ref TReturn r) => hook(in args.Arg1, in args.Arg2, in args.Arg3, in args.Arg4, ref r));
        }

        public void Remove(Op op, SimpleHook hook)
        {
            if (hook == null) throw new ArgumentNullException(nameof(hook));
            base.Remove(op, (in Args args, ref TReturn r) => hook(in args.Arg1, in args.Arg2, in args.Arg3, in args.Arg4, ref r));
        }

        public void Invoke(T1 arg1, T2 arg2, T3 arg3, T4 arg4, ref TReturn accumulation)
        {
            base.Invoke(new Args(arg1, arg2, arg3, arg4), ref accumulation);
        }

        public readonly struct Args
        {
            public readonly T1 Arg1;
            public readonly T2 Arg2;
            public readonly T3 Arg3;
            public readonly T4 Arg4;
            public Args(T1 arg1, T2 arg2, T3 arg3, T4 arg4)
            {
                Arg1 = arg1;
                Arg2 = arg2;
                Arg3 = arg3;
                Arg4 = arg4;
            }
        }
    }

    /// <summary>
    /// Hook wrapper with five input parameters.
    /// </summary>
    public sealed class StateMachineHook<T1, T2, T3, T4, T5, TReturn> : StateMachineHook<StateMachineHook<T1, T2, T3, T4, T5, TReturn>.Args, TReturn>
    {
        public delegate void SimpleHook(in T1 arg1, in T2 arg2, in T3 arg3, in T4 arg4, in T5 arg5, ref TReturn result);

        public void Add(Op op, SimpleHook hook)
        {
            if (hook == null) throw new ArgumentNullException(nameof(hook));
            base.Add(op, (in Args args, ref TReturn r) => hook(in args.Arg1, in args.Arg2, in args.Arg3, in args.Arg4, in args.Arg5, ref r));
        }

        public void Remove(Op op, SimpleHook hook)
        {
            if (hook == null) throw new ArgumentNullException(nameof(hook));
            base.Remove(op, (in Args args, ref TReturn r) => hook(in args.Arg1, in args.Arg2, in args.Arg3, in args.Arg4, in args.Arg5, ref r));
        }

        public void Invoke(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, ref TReturn accumulation)
        {
            base.Invoke(new Args(arg1, arg2, arg3, arg4, arg5), ref accumulation);
        }

        public readonly struct Args
        {
            public readonly T1 Arg1;
            public readonly T2 Arg2;
            public readonly T3 Arg3;
            public readonly T4 Arg4;
            public readonly T5 Arg5;
            public Args(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5)
            {
                Arg1 = arg1;
                Arg2 = arg2;
                Arg3 = arg3;
                Arg4 = arg4;
                Arg5 = arg5;
            }
        }
    }
}
