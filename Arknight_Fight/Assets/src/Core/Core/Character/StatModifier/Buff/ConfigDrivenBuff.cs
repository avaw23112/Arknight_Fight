using System;

namespace Core.Core.StatModifier.Buff
{
    public abstract class ConfigDrivenBuff
    {
        public BuffDefinition Definition { get; }

        protected ConfigDrivenBuff()
        {
            Definition = BuildDefinition();
        }
        protected abstract BuffDefinition BuildDefinition();

        public BuffInstance ApplyTo(BuffController controller, int stacks, float now, int? sourceEntityId = null)
        {
            if (controller == null) throw new ArgumentNullException(nameof(controller));
            return controller.Apply(Definition, stacks, now, sourceEntityId);
        }
    }
}