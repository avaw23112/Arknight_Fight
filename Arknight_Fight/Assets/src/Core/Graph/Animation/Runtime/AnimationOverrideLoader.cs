using System;
using System.Collections.Generic;
using System.Linq;
using Arch.Resource;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Core.Graph.Animation
{
    /// <summary>
    /// 通过 ArchRes 热更新 AnimatorController：加载基础 Controller，按映射覆盖 Clip，并加载事件表。
    /// </summary>
    public static class AnimationOverrideLoader
    {
        /// <summary>
        /// 同步加载：适用于初始化阶段。baseKey 为基础 RuntimeAnimatorController 的资源 key；
        /// clipMap 映射 state/clip 名 → 动态 clip 资源 key；eventKey 为事件表资源 key。
        /// </summary>
        public static void LoadAndApply(string baseKey,
            IDictionary<string, string> clipMap,
            string eventKey,
            Animator animator,
            AnimationRuntime runtime)
        {
            var baseCtrl = ArchRes.Load<RuntimeAnimatorController>(baseKey);
            if (baseCtrl == null || animator == null) return;

            var aoc = new AnimatorOverrideController(baseCtrl);
            ApplyOverridesSync(aoc, clipMap);

            animator.runtimeAnimatorController = aoc;

            if (runtime != null)
            {
                var table = ArchRes.Load<AnimationEventTable>(eventKey);
                runtime.SetEventTable(table);
            }
        }

        /// <summary>
        /// 异步加载版本（UniTask），加载完成后自动套用到 Animator 与 runtime。
        /// </summary>
        public static async UniTask LoadAndApplyAsync(string baseKey,
                                                      Dictionary<string,string> clipMap, 
                                                      string eventKey, Animator  animator,
                                                      AnimationRuntime runtime)
        {
            var baseCtrl = await ArchRes.LoadAsync<RuntimeAnimatorController>(baseKey);
            if (baseCtrl == null || animator == null) return;

            var aoc = new AnimatorOverrideController(baseCtrl);

            // 异步加载所有需要的 clip
            var clipHandles = new Dictionary<string, AnimationClip>();
            foreach (var kv in clipMap)
            {
                var h = await ArchRes.LoadAsync<AnimationClip>(kv.Value);
                clipHandles[kv.Key] = h;
            }

            // 应用覆盖
            ApplyOverridesAsync(aoc, clipHandles);

            animator.runtimeAnimatorController = aoc;

            if (runtime != null && !string.IsNullOrEmpty(eventKey))
            {
                var evtHandle = await ArchRes.LoadAsync<AnimationEventTable>(eventKey);
                runtime.SetEventTable(evtHandle);
            }
        }

        private static void ApplyOverridesSync(AnimatorOverrideController aoc, IDictionary<string, string> clipMap)
        {
            if (clipMap == null || clipMap.Count == 0) return;

            var list = new List<KeyValuePair<AnimationClip, AnimationClip>>(aoc.overridesCount);
            aoc.GetOverrides(list);

            for (int i = 0; i < list.Count; i++)
            {
                var original = list[i].Key;
                if (original == null) continue;
                if (clipMap.TryGetValue(original.name, out var resKey))
                {
                    var newClip = ArchRes.Load<AnimationClip>(resKey);
                    if (newClip != null)
                    {
                        list[i] = new KeyValuePair<AnimationClip, AnimationClip>(original, newClip);
                    }
                }
            }

            aoc.ApplyOverrides(list);
        }

        private static void ApplyOverridesAsync(AnimatorOverrideController aoc, IDictionary<string, AnimationClip> clipHandles)
        {
            if (clipHandles == null || clipHandles.Count == 0) return;

            var list = new List<KeyValuePair<AnimationClip, AnimationClip>>(aoc.overridesCount);
            aoc.GetOverrides(list);

            for (int i = 0; i < list.Count; i++)
            {
                var original = list[i].Key;
                if (original == null) continue;
                if (clipHandles.TryGetValue(original.name, out var handle))
                {
                    var newClip = handle;
                    if (newClip != null)
                    {
                        list[i] = new KeyValuePair<AnimationClip, AnimationClip>(original, newClip);
                    }
                }
            }

            aoc.ApplyOverrides(list);
        }
    }
}
