using System;
using System.Collections.Generic;

namespace InjectPipeline
{
    public interface LocalInjector
    {
    }

    public abstract class InjectPipeline<T> where T : ICloneable<T>
    {
        public interface Injector : LocalInjector
        {
            object OriginalObject { get; set; }
            void Inject(T @object);
            void Initialize();
        }

        protected readonly List<Injector> m_listInjectors = new();

        public void Add(string injectorName)
        {
            LocalInjectorCollector.TryGet(injectorName, out LocalInjector localInjector);
            Injector injector = localInjector as Injector;
            m_listInjectors.Add(injector);
        }

        public void Add(Injector injector)
        {
            m_listInjectors.Add(injector);
        }

        protected IEnumerable<Injector> ExportInjectors()
        {
            return m_listInjectors;
        }

        protected void AddRange(IEnumerable<Injector> injectors)
        {
            if (injectors == null)
            {
                return;
            }

            m_listInjectors.AddRange(injectors);
        }

        public void Remove(string injectorName)
        {
            LocalInjectorCollector.TryGet(injectorName, out LocalInjector localInjector);
            Injector injector = localInjector as Injector;
            m_listInjectors.Remove(injector);
        }

        public void Remove(Injector injector)
        {
            m_listInjectors.Remove(injector);
        }

        public void Reset()
        {
            m_listInjectors.Clear();
        }

        /// <summary>
        /// Run the injection pipeline and return the injected copy.
        /// </summary>
        /// <param name="object"></param>
        /// <returns></returns>
        public T Inject( T @object)
        {
            T deepCopyObject = @object.Clone();
            // initialize all injectors
            foreach (var injector in m_listInjectors)
            {
                injector.OriginalObject = @object;
                injector.Initialize();
            }

            foreach (var mListInjector in m_listInjectors)
            {
                mListInjector.Inject(deepCopyObject);
            }

            return deepCopyObject;
        }

        /// <summary>
        /// Merge multiple pipelines of the same type so their injectors run in one pass.
        /// </summary>
        public static InjectPipeline<T> Merge(params InjectPipeline<T>[] pipelines)
        {
            var mergedPipeline = new MergedInjectPipeline();
            if (pipelines == null)
            {
                return mergedPipeline;
            }

            foreach (var pipeline in pipelines)
            {
                if (pipeline == null)
                {
                    continue;
                }

                mergedPipeline.AddRange(pipeline.ExportInjectors());
            }

            return mergedPipeline;
        }

        private sealed class MergedInjectPipeline : InjectPipeline<T>
        {
        }
    }
}
