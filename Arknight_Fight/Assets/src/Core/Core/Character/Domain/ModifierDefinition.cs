using System;
using System.Collections.Generic;

namespace Core.Core.Domain
{
    /// <summary>
    /// 每种ModifierDefinition 只对应一种上下文
    /// </summary>
    public class ModifierDefinition
    {
        public IEnumerable<object> StatModifier = Array.Empty<object>();
        public Type ContextStatType { get; set; }
    }
}