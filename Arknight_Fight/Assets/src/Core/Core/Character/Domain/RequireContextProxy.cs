using System;
using System.Collections.Generic;
using Core.Core.StatModifier.Context;

namespace Core.Core.Domain
{
    public abstract class RequireContextProxy
    {
        protected readonly Dictionary<Type, IContextProxy> contextProxies = new Dictionary<Type, IContextProxy>();
        public void RegisterProxy(IContextProxy proxy)
        {
            contextProxies[proxy.StateType] = proxy;
        }

        public void RegisterProxy(params IContextProxy[] proxys)
        {
            foreach (var proxy in proxys)
            {
                contextProxies.Add(proxy.StateType, proxy);
            }
        }
    }
}