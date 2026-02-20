using System;
using System.Collections.Generic;
using Core.Core.StatModifier.Modifier;

namespace Core.Core.StatModifier.Context
{
    /// <summary>
    /// 非泛型的 Context 代理，便�?BuffController 统一管理不同类型的上下文�?
    /// </summary>
    public interface IContextProxy
    {
        Type StateType { get; }
        bool AddModifier(object   modifier);
        void RemoveModifier(object modifier);
    }

    public class ContextProxy<TStat> : IContextProxy where TStat : struct
    {
        private readonly Context.Context<TStat> context;
        public Type StateType { get; }
        
        public ContextProxy(Context.Context<TStat> context)
        {
            StateType = context.StatType;
            this.context = context;
        }
        public bool AddModifier(object modifier)
        {
            if (modifier is IStatModifier<TStat> typed)
            {
                context.InjectModifier(typed, "BuffInject");
                return true;
            }

            return false;
        }

        public void RemoveModifier(object modifier)
        {
            if (modifier is IStatModifier<TStat> typed)
            {
                context.RemoveModifier(typed, "BuffEject");
            }
        }
    }


}