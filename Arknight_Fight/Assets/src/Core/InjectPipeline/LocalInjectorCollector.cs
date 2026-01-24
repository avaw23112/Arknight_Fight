using System.Collections.Generic;

namespace InjectPipeline
{
    internal static class LocalInjectorCollector
    {
        private static Dictionary<string, LocalInjector> s_dicInjectors = new Dictionary<string, LocalInjector>();
        
        public static void Add(LocalInjector injector)
        {
            s_dicInjectors.Add(injector.GetType().Name, injector);
        }
        public static bool TryGet(string name,out LocalInjector injector)
        {
            return s_dicInjectors.TryGetValue(name, out injector);
        }
    }
}