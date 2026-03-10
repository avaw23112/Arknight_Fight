using System.Collections.Generic;

namespace Core.Core.BuffV2.Runtime
{
    public sealed class BuffPeriodicStateStore
    {
        private readonly Dictionary<BuffInstanceId, float[]> nextTimes = new Dictionary<BuffInstanceId, float[]>();

        public void Initialize(BuffInstanceId instanceId, BuffTemplate template, float now)
        {
            PeriodicDefinition[] periodics = template.Periodics;
            if (periodics == null || periodics.Length == 0)
            {
                nextTimes.Remove(instanceId);
                return;
            }

            var states = new float[periodics.Length];
            for (int i = 0; i < periodics.Length; i++)
            {
                float interval = periodics[i].Interval <= 0f ? 0.01f : periodics[i].Interval;
                states[i] = now + interval;
            }

            nextTimes[instanceId] = states;
        }

        public bool TryGet(BuffInstanceId instanceId, out float[] states)
        {
            return nextTimes.TryGetValue(instanceId, out states);
        }

        public void Remove(BuffInstanceId instanceId)
        {
            nextTimes.Remove(instanceId);
        }
    }
}
