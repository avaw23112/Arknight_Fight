using System;
using System.Collections.Generic;
using Arch.Tools;
using UnityEngine;

namespace Core.Graph.Animation
{
    /// <summary>
    /// 基于 Animator/RuntimeAnimatorController 的轻量运行时；事件来自外部事件表。
    /// </summary>
    public class AnimationRuntime : IDisposable
    {
        public Animator animator;

        // 事件表：stateHash+layer -> 事件列表
        private readonly Dictionary<StateKey, List<AnimEventDef>> eventTable = new Dictionary<StateKey, List<AnimEventDef>>();

        // 每层跟踪当前状态与上次时间
        private readonly Dictionary<int, LayerTrack> layerTracks = new Dictionary<int, LayerTrack>(8);

        // LOD / 跳帧占位
        public AnimationLODLevel Lod { get; set; } = AnimationLODLevel.LOD0;
        public int UpdateIntervalFrames { get; set; } = 1;
        public bool HooksDisabledForLOD { get; set; } = false;
        private int frameCounter = 0;

        // 事件分发
        public event Action<string, AnimationInfo> OnEventFired;

        public AnimationRuntime(Animator animator)
        {
            this.animator = animator;
        }

        internal void ResetForReuse(Animator newAnimator)
        {
            Dispose();
            animator = newAnimator;
        }

        public void Dispose()
        {
            eventTable.Clear();
            layerTracks.Clear();
        }

        /// <summary>设置事件表（可热更）。</summary>
        public void SetEventTable(AnimationEventTable table)
        {
            eventTable.Clear();
            if (table == null) return;
            foreach (var state in table.states)
            {
                var key = new StateKey(state.layerIndex, Animator.StringToHash(state.stateName));
                var list = new List<AnimEventDef>(state.events.Count);
                foreach (var ev in state.events)
                {
                    list.Add(new AnimEventDef { time = Mathf.Clamp01(ev.normalizedTime), key = ev.key });
                }
                eventTable[key] = list;
            }
        }

        public void Update(float deltaTime)
        {
            if (animator == null) return;
            frameCounter++;
            if (frameCounter < UpdateIntervalFrames) return;
            frameCounter = 0;
            if (HooksDisabledForLOD) return;

            int layerCount = animator.layerCount;
            for (int layer = 0; layer < layerCount; layer++)
            {
                var info = animator.GetCurrentAnimatorStateInfo(layer);
                int hash = info.fullPathHash;
                var key = new StateKey(layer, hash);
                if (!eventTable.TryGetValue(key, out var events) || events.Count == 0)
                {
                    layerTracks[layer] = new LayerTrack { stateHash = hash, lastNorm01 = Frac(info.normalizedTime) };
                    continue;
                }

                float norm = info.normalizedTime;
                float norm01 = Frac(norm);
                var track = layerTracks.TryGetValue(layer, out var t) ? t : new LayerTrack { stateHash = hash, lastNorm01 = norm01 };

                if (track.stateHash != hash)
                {
                    track.stateHash = hash;
                    track.lastNorm01 = norm01;
                }

                bool wrapped = norm01 < track.lastNorm01;
                foreach (var ev in events)
                {
                    bool hit = false;
                    if (wrapped)
                    {
                        if ((ev.time >= track.lastNorm01 && ev.time <= 1f) || (ev.time <= norm01))
                            hit = true;
                    }
                    else
                    {
                        if (ev.time >= track.lastNorm01 && ev.time <= norm01)
                            hit = true;
                    }

                    if (hit)
                    {
                        OnEventFired?.Invoke(ev.key, new AnimationInfo
                        {
                            normalizedTime = norm,
                            speed = info.speed,
                            weight = info.length > 0 ? info.speed * info.normalizedTime : 1f,
                            isLooping = info.loop,
                            lod = Lod
                        });
                    }
                }

                track.lastNorm01 = norm01;
                layerTracks[layer] = track;
            }
        }
        
        private static float Frac(float v) => v - Mathf.Floor(v);

        internal void PlayState(int layerIndex, string stateName, bool loop = false, float speed = 1f, float normalizedStart = 0f)
        {
            if (animator == null) return;
            animator.speed = speed;
            animator.Play(stateName, layerIndex, normalizedStart);
        }

        internal void CrossfadeState(int layerIndex, string stateName,float duration, bool loop = false,  float speed= 1f, float normalizedStart= 0f)
        {
            if (animator == null) return;
            animator.speed = speed;
            animator.CrossFadeInFixedTime(stateName, duration, layerIndex, normalizedStart);
        }
    }

    [Serializable]
    public class AnimationEventTable : ScriptableObject
    {
        public List<StateEventList> states = new List<StateEventList>();
    }

    [Serializable]
    public class StateEventList
    {
        public string stateName;
        public int layerIndex;
        public List<AnimEventItem> events = new List<AnimEventItem>();
    }

    [Serializable]
    public class AnimEventItem
    {
        public float normalizedTime;
        public string key;
    }

    internal readonly struct StateKey : IEquatable<StateKey>
    {
        public readonly int layer;
        public readonly int hash;

        public StateKey(int layer, int hash)
        {
            this.layer = layer;
            this.hash = hash;
        }

        public bool Equals(StateKey other) => layer == other.layer && hash == other.hash;
        public override bool Equals(object obj) => obj is StateKey other && Equals(other);
        public override int GetHashCode() => (layer * 397) ^ hash;
    }

    internal struct AnimEventDef
    {
        public float time;
        public string key;
    }

    internal struct LayerTrack
    {
        public int stateHash;
        public float lastNorm01;
    }
}
