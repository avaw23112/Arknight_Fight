using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace Core.Graph.Animation
{
    /// <summary>
    /// 事件检查输入数据。
    /// </summary>
    internal struct EventCheck
    {
        public float Current;
        public float Target;
        public int Index;
    }

    /// <summary>
    /// 事件触发结果。
    /// </summary>
    internal struct EventResult
    {
        public int Index;
    }

    /// <summary>
    /// 事件扫描 Job：比较当前进度与目标事件时间，命中则写入结果列表。
    /// </summary>
    [BurstCompile]
    internal struct EventScanJob : IJobParallelFor
    {
        [ReadOnly] public NativeArray<EventCheck> Checks;
        public NativeList<EventResult>.ParallelWriter Results;

        public void Execute(int index)
        {
            var check = Checks[index];
            if (check.Current >= check.Target)
            {
                Results.AddNoResize(new EventResult { Index = check.Index });
            }
        }
    }

    /// <summary>
    /// 混合树平滑输入数据。
    /// </summary>
    internal struct BlendSmoothJobData
    {
        public float2 Current;
        public float2 Target;
        public float Alpha;
        public int TreeId;
    }

    /// <summary>
    /// 混合树参数平滑 Job：使用 EMA，将结果写入输出数组。
    /// </summary>
    [BurstCompile]
    internal struct BlendSmoothJob : IJobParallelFor
    {
        [ReadOnly] public NativeArray<BlendSmoothJobData> Inputs;
        public NativeArray<float2> Outputs;

        public void Execute(int index)
        {
            var data = Inputs[index];
            float2 result = math.lerp(data.Current, data.Target, data.Alpha);
            Outputs[index] = result;
        }
    }
}
