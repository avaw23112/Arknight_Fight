using System;
using System.Collections.Generic;

namespace Core.Core.BuffV2.Runtime
{
    public interface IBuffTemplateRegistry
    {
        void Register(BuffTemplate template);
        bool Unregister(BuffTemplateId templateId);
    }

    public interface IBuffTemplateRepository
    {
        bool TryGet(BuffTemplateId templateId, out BuffTemplate template);
    }

    public sealed class BuffTemplateRepository : IBuffTemplateRegistry, IBuffTemplateRepository
    {
        private readonly Dictionary<BuffTemplateId, BuffTemplate> templates = new Dictionary<BuffTemplateId, BuffTemplate>();

        public void Register(BuffTemplate template)
        {
            if (template == null)
            {
                throw new ArgumentNullException(nameof(template));
            }

            if (!template.Id.IsValid)
            {
                throw new ArgumentException("BuffTemplate.Id is invalid.", nameof(template));
            }

            templates[template.Id] = template;
        }

        public bool Unregister(BuffTemplateId templateId)
        {
            return templates.Remove(templateId);
        }

        public bool TryGet(BuffTemplateId templateId, out BuffTemplate template)
        {
            return templates.TryGetValue(templateId, out template);
        }
    }
}
