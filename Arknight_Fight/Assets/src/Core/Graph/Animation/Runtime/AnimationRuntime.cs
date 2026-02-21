using System;
using System.Collections.Generic;
using Arch.Tools;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine.Pool;

namespace Core.Graph.Animation
{
    /// <summary>
    /// 动画运行时核心，负责 Graph 生命周期、层控制、Crossfade 节流、Hook 管理等。
    /// </summary>
    public class AnimationRuntime : IDisposable
    {
        private Animator animator;
        private AnimationRuntimeConfig config;
        private IAnimationAssetProvider provider;

        private PlayableGraph graph;
        private AnimationLayerMixerPlayable layerMixer;

        private readonly List<LayerContext> layers = new List<LayerContext>();

        // Hook/事件池
        private readonly Dictionary<int, AnimationHookState> hookStates = new Dictionary<int, AnimationHookState>();
        private readonly Stack<AnimationHookState> hookPool = new Stack<AnimationHookState>(512);
        private readonly Stack<HookEventNode> eventPool = new Stack<HookEventNode>(4096);
        private int nextHookId = 1;

        /// <summary>外部可注入的脚步接触信息生成器。</summary>
        public FootContactResolver FootResolver { get; set; }

        // BlendTree 管理
        private readonly Dictionary<int, BlendTreeInstance> blendTrees = new Dictionary<int, BlendTreeInstance>();
        private int nextBlendTreeId = 1;

        private bool initialized;

        // Job/Burst 缓存
        private NativeList<EventCheck> eventChecks;
        private NativeList<EventResult> eventResults;
        private NativeList<BlendSmoothJobData> blendJobData;
        private NativeArray<float2> blendJobOutput;
        private bool blendJobOutputValid;

        public AnimationRuntime(Animator animator, AnimationRuntimeConfig config, IAnimationAssetProvider provider)
        {
            this.animator = animator;
            this.config = config;
            this.provider = provider;
        }

        /// <summary>
        /// 重置并准备复用；会先清理旧资源后再设置新参数。
        /// </summary>
        internal void ResetForReuse(Animator newAnimator, AnimationRuntimeConfig newConfig, IAnimationAssetProvider newProvider)
        {
            Dispose();
            animator = newAnimator;
            config = newConfig;
            provider = newProvider;
            FootResolver = null;
        }

        /// <summary>
        /// 初始化图与层。需要在使用前调用一次。
        /// </summary>
        public void Initialize()
        {
            if (initialized) return;

            graph = PlayableGraph.Create("AnimationRuntimeGraph");
            graph.SetTimeUpdateMode(config.manualEvaluate ? DirectorUpdateMode.Manual : DirectorUpdateMode.GameTime);

            layerMixer = AnimationLayerMixerPlayable.Create(graph, config.layers.Count);
            var output = AnimationPlayableOutput.Create(graph, "AnimationOutput", animator);
            output.SetSourcePlayable(layerMixer);

            eventChecks = new NativeList<EventCheck>(1024, Allocator.Persistent);
            eventResults = new NativeList<EventResult>(1024, Allocator.Persistent);
            blendJobData = new NativeList<BlendSmoothJobData>(64, Allocator.Persistent);

            // 创建层上下文
            for (int i = 0; i < config.layers.Count; i++)
            {
                var cfg = config.layers[i];
                var mixer = AnimationMixerPlayable.Create(graph, 0, true);
                layerMixer.ConnectInput(i, mixer, 0, cfg.weight);
                if (cfg.maskEnabled && cfg.avatarMask != null)
                {
                    layerMixer.SetLayerMaskFromAvatarMask((uint)i, cfg.avatarMask);
                }
                layerMixer.SetLayerAdditive((uint)i, false);

                var ctx = new LayerContext(i, cfg.layerName, mixer)
                {
                    MaskEnabled = cfg.maskEnabled,
                    AvatarMask = cfg.avatarMask,
                    Lod = cfg.lod,
                    UseAnimatorController = cfg.useAnimatorController,
                    AnimatorController = cfg.animatorController
                };
                layers.Add(ctx);

                // 如果需要兼容 AnimatorController，创建并接入
                if (cfg.useAnimatorController && cfg.animatorController != null)
                {
                    var ctrl = AnimatorControllerPlayable.Create(graph, cfg.animatorController);
                    mixer.SetInputCount(1);
                    graph.Connect(ctrl, 0, mixer, 0);
                    mixer.SetInputWeight(0, 1f);
                }
            }

            graph.Play();
            initialized = true;
        }

        /// <summary>
        /// 销毁图与所有资源。
        /// </summary>
        public void Dispose()
        {
            if (!initialized) return;
            graph.Destroy();
            layers.Clear();
            hookStates.Clear();
            hookPool.Clear();
            eventPool.Clear();
            blendTrees.Clear();
            if (eventChecks.IsCreated) eventChecks.Dispose();
            if (eventResults.IsCreated) eventResults.Dispose();
            if (blendJobData.IsCreated) blendJobData.Dispose();
            if (blendJobOutputValid && blendJobOutput.IsCreated) blendJobOutput.Dispose();
            initialized = false;
        }

        /// <summary>
        /// 每帧更新，用于驱动 Crossfade、事件触发、混合树平滑等。manualEvaluate=true 时需传入 deltaTime。
        /// </summary>
        public void Update(float deltaTime)
        {
            if (!initialized) return;

            // 驱动每层的 Crossfade 与混合树权重更新
            for (int i = 0; i < layers.Count; i++)
            {
                layers[i].Tick(deltaTime);
            }

            // Job/Burst 平滑混合树参数并写回权重
            ProcessBlendTreeSmoothing(deltaTime);

            // 处理 Hook 事件触发
            ProcessHookEvents(deltaTime);

            // 对循环动画执行时间回绕，避免播放完后停帧
            ApplyLoopingPlayback();

            // 手动评估 Graph
            if (config.manualEvaluate)
            {
                graph.Evaluate(deltaTime);
            }
        }

        #region 对外播放接口

        public LayerHandle GetLayerHandle(int layerIndex)
        {
            return new LayerHandle { runtime = this, layerIndex = layerIndex };
        }

        public AnimationHook PlayClip(int layerIndex, ClipHandle clip, float normalizedStart = 0f, float speed = 1f, bool loop = false)
        {
            var ctx = layers[layerIndex];
            var playable = CreateClipPlayable(clip, speed, loop, normalizedStart, false, ctx.Lod == AnimationLODLevel.LOD0);
            if (!playable.IsValid()) return default;
            ctx.ForceReplace(playable);
            return CreateHook(layerIndex, playable, clip, loop, ctx.Lod);
        }

        public AnimationHook LoopClip(int layerIndex, ClipHandle clip, float speed = 1f)
        {
            return PlayClip(layerIndex, clip, 0f, speed, true);
        }

        public AnimationHook CrossfadeClip(int layerIndex, ClipHandle targetClip, float duration, float normalizedStart = 0f, float speed = 1f, bool syncStart = false, bool loop = false)
        {
            var ctx = layers[layerIndex];
            var playable = CreateClipPlayable(targetClip, speed, loop, normalizedStart, syncStart, ctx.Lod == AnimationLODLevel.LOD0);
            if (!playable.IsValid()) return default;
            ctx.EnqueueCrossfade(playable, duration, targetClip, loop);
            return CreateHook(layerIndex, playable, targetClip, loop, ctx.Lod);
        }

        public AnimationHook PlayBlendTree(int layerIndex, BlendTreeHandle treeHandle, float speed = 1f, bool loop = true)
        {
            if (!IsBlendTreeValid(treeHandle.id)) return default;
            var tree = blendTrees[treeHandle.id];
            tree.mixer.SetSpeed(speed);
            tree.mixer.SetTime(0);
            layers[layerIndex].ForceReplace(tree.mixer);
            return CreateHook(layerIndex, tree.mixer, default, loop, layers[layerIndex].Lod);
        }

        #endregion

        #region Hook 管理

        private AnimationHook CreateHook(int layerIndex, Playable playable, ClipHandle clip, bool loop, AnimationLODLevel lod)
        {
            var state = hookPool.Count > 0 ? hookPool.Pop() : new AnimationHookState();
            state.id = nextHookId++;
            state.layerIndex = layerIndex;
            state.playable = playable;
            state.clip = clip;
            state.looping = loop;
            state.speed = 1f;
            state.lod = lod;
            state.active = true;
            state.events.Clear();

            if (state.id > 100000000) nextHookId = 1;

            hookStates[state.id] = state;
            return new AnimationHook { id = state.id, runtime = this };
        }

        internal bool IsHookValid(int id) => hookStates.ContainsKey(id);

        internal void RegisterHookEvent(int hookId, float normalizedTime, Action<AnimationInfo> cb)
        {
            if (!hookStates.TryGetValue(hookId, out var state)) return;
            // 控制事件池上限，超限则丢弃并告警
            if (eventPool.Count == 0 && TotalEventNodeCount() >= 16384)
            {
                ArchLog.LogWarning($"动画事件池已满，丢弃事件。hookId={hookId}");
                return;
            }
            var node = eventPool.Count > 0 ? eventPool.Pop() : new HookEventNode();
            node.Reset(normalizedTime, cb);
            state.events.Add(node);
        }

        internal void RegisterHookFootEvent(int hookId, FootSide side, float normalizedTime, Action<FootContactInfo> cb)
        {
            if (!hookStates.TryGetValue(hookId, out var state)) return;
            if (state.lod != AnimationLODLevel.LOD0) return; // 仅 LOD0 响应 IK 事件
            if (eventPool.Count == 0 && TotalEventNodeCount() >= 16384)
            {
                ArchLog.LogWarning($"动画事件池已满，丢弃脚步事件。hookId={hookId}");
                return;
            }
            var node = eventPool.Count > 0 ? eventPool.Pop() : new HookEventNode();
            node.ResetFoot(normalizedTime, side, cb);
            state.events.Add(node);
        }

        private int TotalEventNodeCount()
        {
            var inUse = 0;
            foreach (var kv in hookStates)
            {
                inUse += kv.Value.events.Count;
            }
            return inUse + eventPool.Count;
        }

        internal void SetHookSpeed(int hookId, float speed)
        {
            if (!hookStates.TryGetValue(hookId, out var state)) return;
            state.speed = speed;
            if (state.playable.IsValid())
            {
                state.playable.SetSpeed(speed);
            }
        }

        internal void StopHook(int hookId)
        {
            if (!hookStates.TryGetValue(hookId, out var state)) return;
            state.active = false;
        }

        internal float GetHookProgress(int hookId)
        {
            if (!hookStates.TryGetValue(hookId, out var state)) return 0f;
            if (!state.playable.IsValid()) return 0f;
            var duration = state.playable.GetDuration();
            if (duration <= 0.0001f) return 0f;
            return Mathf.Clamp01((float)(state.playable.GetTime() / duration));
        }

        internal void SetHookLOD(int hookId, AnimationLODLevel lod)
        {
            if (hookStates.TryGetValue(hookId, out var state))
            {
                state.lod = lod;
                // 仅 LOD0 允许脚IK，其他等级关闭
                if (state.playable.IsValid() && state.playable.IsPlayableOfType<AnimationClipPlayable>())
                {
                    var clipPlayable = (AnimationClipPlayable)state.playable;
                    clipPlayable.SetApplyFootIK(lod == AnimationLODLevel.LOD0);
                }
            }
        }

        internal AnimationLODLevel GetHookLOD(int hookId)
        {
            return hookStates.TryGetValue(hookId, out var state) ? state.lod : AnimationLODLevel.LOD0;
        }

        private void ProcessHookEvents(float deltaTime)
        {
            // 使用 Job 检查事件，回主线程执行回调
            eventChecks.Clear();
            eventResults.Clear();
            var managedRefs = ListPool<ManagedEventRef>.Get();

            foreach (var kv in hookStates)
            {
                var state = kv.Value;
                if (!state.active || !state.playable.IsValid()) continue;
                // 普通动画事件：LOD0/LOD1 触发；脚步事件：仅 LOD0 触发
                bool allowEvents = state.lod <= AnimationLODLevel.LOD1;
                bool allowFoot = state.lod == AnimationLODLevel.LOD0;
                if (!allowEvents && !allowFoot) continue;

                var duration = state.playable.GetDuration();
                if (duration <= 0.0001f) continue;
                var normalized = Mathf.Clamp01((float)(state.playable.GetTime() / duration));

                for (int i = 0; i < state.events.Count; i++)
                {
                    var evt = state.events[i];
                    if (evt.triggered) continue;
                    if (evt.isFoot && !allowFoot) continue;
                    if (!evt.isFoot && !allowEvents) continue;
                    int idx = managedRefs.Count;
                    managedRefs.Add(new ManagedEventRef
                    {
                        State = state,
                        Event = evt,
                        Normalized = normalized,
                        IsFoot = evt.isFoot
                    });
                    eventChecks.Add(new EventCheck
                    {
                        Current = normalized,
                        Target = evt.normalizedTime,
                        Index = idx
                    });
                }
            }

            if (eventChecks.Length > 0)
            {
                if (eventResults.Capacity < eventChecks.Length)
                {
                    eventResults.Capacity = eventChecks.Length;
                }
                eventResults.Clear();

                var job = new EventScanJob
                {
                    Checks = eventChecks.AsArray(),
                    Results = eventResults.AsParallelWriter()
                };
                job.Schedule(eventChecks.Length, 32).Complete();

                // 逐个执行回调
                var resultArray = eventResults.AsArray();
                for (int i = 0; i < resultArray.Length; i++)
                {
                    var res = resultArray[i];
                    var mref = managedRefs[res.Index];
                    if (mref.Event.triggered) continue;
                    mref.Event.triggered = true;
                    try
                    {
                        if (mref.IsFoot)
                        {
                            var info = new FootContactInfo
                            {
                                side = mref.Event.footSide,
                                normalizedTime = mref.Normalized,
                                contactPoint = Vector3.zero,
                                contactNormal = Vector3.up,
                                animation = new AnimationInfo
                                {
                                    clip = mref.State.clip,
                                    normalizedTime = mref.Normalized,
                                    speed = mref.State.speed,
                                    weight = 1f,
                                    isLooping = mref.State.looping,
                                    lod = mref.State.lod
                                },
                                hasContact = false
                            };

                            if (FootResolver != null &&
                                FootResolver.Invoke(animator.gameObject,mref.Normalized, out var resolved))
                            {
                                info = resolved;
                                info.hasContact = true;
                                mref.Event.footCallback?.Invoke(info);
                            }
                        }
                        else
                        {
                            mref.Event.callback?.Invoke(new AnimationInfo
                            {
                                clip = mref.State.clip,
                                normalizedTime = mref.Normalized,
                                speed = mref.State.speed,
                                weight = 1f,
                                isLooping = mref.State.looping,
                                lod = mref.State.lod
                            });
                        }
                    }
                    catch (Exception e)
                    {
                        ArchLog.LogError($"动画事件回调异常: {e}");
                    }
                }
            }

            // 回收已停止的 Hook
            RecycleStoppedHooks();
            ListPool<ManagedEventRef>.Release(managedRefs);
        }

        private void RecycleStoppedHooks()
        {
            var removeList = ListPool<int>.Get();
            foreach (var kv in hookStates)
            {
                if (!kv.Value.active || !kv.Value.playable.IsValid())
                {
                    removeList.Add(kv.Key);
                }
            }

            foreach (var id in removeList)
            {
                if (!hookStates.TryGetValue(id, out var state)) continue;
                // 回收事件节点
                foreach (var evt in state.events)
                {
                    if (eventPool.Count < 16384)
                    {
                        eventPool.Push(evt);
                    }
                }
                state.events.Clear();
                if (hookPool.Count < 1024)
                {
                    hookPool.Push(state);
                }
                hookStates.Remove(id);
            }

            ListPool<int>.Release(removeList);
        }

        /// <summary>
        /// 为标记循环的动画回绕时间，防止播放到末尾后停滞。
        /// </summary>
        private void ApplyLoopingPlayback()
        {
            foreach (var kv in hookStates)
            {
                var state = kv.Value;
                if (!state.active || !state.looping) continue;
                var playable = state.playable;
                if (!playable.IsValid() || !playable.IsPlayableOfType<AnimationClipPlayable>()) continue;

                double duration = playable.GetDuration();
                if (duration <= 0.0001) continue;

                double time = playable.GetTime();
                if (time < 0 || time >= duration)
                {
                    double wrapped = time % duration;
                    if (wrapped < 0) wrapped += duration;
                    playable.SetTime(wrapped);
                }
            }
        }

        #endregion

        #region BlendTree

        internal bool IsBlendTreeValid(int id) => blendTrees.ContainsKey(id);

        internal BlendTreeHandle BuildBlendTree(int layerIndex, List<BlendTreeChild> children, bool isPolar, IParameterSmoother smoother)
        {
            var mixer = AnimationMixerPlayable.Create(graph, children.Count, true);
            for (int i = 0; i < children.Count; i++)
            {
                var clipPlayable = CreateClipPlayable(children[i].clip, 1f, true, 0f, false, layers[layerIndex].Lod == AnimationLODLevel.LOD0);
                if (!clipPlayable.IsValid())
                {
                    ArchLog.LogWarning($"混合树子节点无效，跳过: {children[i].clip.key}");
                    continue;
                }
                mixer.ConnectInput(i, clipPlayable, 0);
                mixer.SetInputWeight(i, 0f);
            }

            var id = nextBlendTreeId++;
            var instance = new BlendTreeInstance
            {
                id = id,
                layerIndex = layerIndex,
                mixer = mixer,
                current = Vector2.zero,
                Target = Vector2.zero,
                smoother = smoother ?? GetDefaultSmoother(AnimationLODLevel.LOD0),
                isPolar = isPolar,
                PendingParameterUpdate = false
            };
            instance.children.AddRange(children);
            blendTrees[id] = instance;
            return new BlendTreeHandle { id = id, runtime = this };
        }

        internal void UpdateBlendTreeParameter(int treeId, Vector2 target, IParameterSmoother custom)
        {
            if (!blendTrees.TryGetValue(treeId, out var inst)) return;
            inst.Target = target;
            inst.PendingParameterUpdate = true;
            if (custom != null)
            {
                inst.CustomSmoother = custom;
            }
        }

        internal Vector2 GetBlendTreeParameter(int treeId)
        {
            return blendTrees.TryGetValue(treeId, out var inst) ? inst.current : Vector2.zero;
        }

        /// <summary>
        /// Job/Burst 平滑混合树参数，并写回权重。
        /// </summary>
        private void ProcessBlendTreeSmoothing(float deltaTime)
        {
            blendJobData.Clear();
            var jobTreeIds = ListPool<int>.Get();

            foreach (var kv in blendTrees)
            {
                var inst = kv.Value;
                if (!inst.PendingParameterUpdate) continue;

                var smoother = inst.CustomSmoother ?? inst.smoother ?? GetDefaultSmoother(layers[inst.layerIndex].Lod);
                inst.PendingParameterUpdate = false;

                // 仅 EMA 走 Job，其他自定义平滑器直接主线程执行
                if (smoother is EmaParameterSmoother ema)
                {
                    blendJobData.Add(new BlendSmoothJobData
                    {
                        Current = new float2(inst.current.x, inst.current.y),
                        Target = new float2(inst.Target.x, inst.Target.y),
                        Alpha = ema.Alpha,
                        TreeId = inst.id
                    });
                    jobTreeIds.Add(inst.id);
                }
                else
                {
                    inst.current = smoother.Update(inst.current, inst.Target, deltaTime);
                    ApplyBlendTreeWeights(inst);
                }
            }

            if (blendJobData.Length > 0)
            {
                EnsureBlendOutput(blendJobData.Length);
                var job = new BlendSmoothJob
                {
                    Inputs = blendJobData.AsArray(),
                    Outputs = blendJobOutput
                };
                job.Schedule(blendJobData.Length, 32).Complete();

                for (int i = 0; i < jobTreeIds.Count; i++)
                {
                    var treeId = jobTreeIds[i];
                    if (!blendTrees.TryGetValue(treeId, out var inst)) continue;
                    var res = blendJobOutput[i];
                    inst.current = new Vector2(res.x, res.y);
                    ApplyBlendTreeWeights(inst);
                }
            }

            ListPool<int>.Release(jobTreeIds);
        }

        private void ApplyBlendTreeWeights(BlendTreeInstance inst)
        {
            // 根据当前参数计算权重，这里采用简单的反距离插值，极坐标则先转换。
            Vector2 param = inst.isPolar ? PolarToCartesian(inst.current) : inst.current;
            float total = 0f;
            Span<float> weights = stackalloc float[inst.children.Count];
            for (int i = 0; i < inst.children.Count; i++)
            {
                float dist = Vector2.Distance(param, inst.children[i].position);
                float w = 1f / Mathf.Max(0.0001f, dist);
                w *= Mathf.Max(0.0001f, inst.children[i].weight);
                weights[i] = w;
                total += w;
            }

            for (int i = 0; i < inst.children.Count; i++)
            {
                // 按归一化权重写回 Mixer
                float w = total > 0 ? weights[i] / total : 0f;
                inst.mixer.SetInputWeight(i, w);
            }
        }

        private static Vector2 PolarToCartesian(Vector2 polar)
        {
            // x=角度(弧度)，y=半径
            return new Vector2(Mathf.Cos(polar.x) * polar.y, Mathf.Sin(polar.x) * polar.y);
        }

        private IParameterSmoother GetDefaultSmoother(AnimationLODLevel lod)
        {
            float alpha = lod switch
            {
                AnimationLODLevel.LOD0 => 0.25f,
                AnimationLODLevel.LOD1 => 0.15f,
                AnimationLODLevel.LOD2 => 0.08f,
                _ => 0.08f
            };
            return new EmaParameterSmoother(alpha);
        }

        #endregion

        #region 工具

        private Playable CreateClipPlayable(ClipHandle handle, float speed, bool loop, float normalizedStart, bool syncStart = false, bool applyFootIK = false)
        {
            var clip = provider.LoadClip(handle);
            if (clip == null)
            {
                ArchLog.LogWarning($"未找到动画片段: {handle.key}");
                return Playable.Null;
            }

            var playable = AnimationClipPlayable.Create(graph, clip);
            playable.SetApplyFootIK(applyFootIK);
            playable.SetApplyPlayableIK(false);
            playable.SetDuration(clip.length);
            playable.SetSpeed(speed);
            playable.SetTime(syncStart ? playable.GetTime() : normalizedStart * clip.length);
            // 通过设置 Clip 的 wrapMode 控制是否循环，避免调用内部 API。
            clip.wrapMode = loop ? WrapMode.Loop : WrapMode.Once;
            return playable;
        }

        private void EnsureBlendOutput(int length)
        {
            if (!blendJobOutputValid || !blendJobOutput.IsCreated || blendJobOutput.Length < length)
            {
                if (blendJobOutputValid && blendJobOutput.IsCreated)
                {
                    blendJobOutput.Dispose();
                }

                blendJobOutput = new NativeArray<float2>(length, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
                blendJobOutputValid = true;
            }
        }

        #endregion
    }

    /// <summary>
    /// Layer 对外句柄，提供便捷的播放与控制接口。
    /// </summary>
    public struct LayerHandle
    {
        internal AnimationRuntime runtime;
        internal int layerIndex;

        public AnimationHook Play(ClipHandle clip, float normalizedStart = 0f, float speed = 1f) =>
            runtime.PlayClip(layerIndex, clip, normalizedStart, speed, false);

        public AnimationHook Loop(ClipHandle clip, float speed = 1f) =>
            runtime.LoopClip(layerIndex, clip, speed);

        public AnimationHook Crossfade(ClipHandle clip, float duration, float normalizedStart = 0f, float speed = 1f, bool syncStart = false) =>
            runtime.CrossfadeClip(layerIndex, clip, duration, normalizedStart, speed, syncStart);

        public AnimationHook Play(BlendTreeHandle tree, float speed = 1f, bool loop = true) =>
            runtime.PlayBlendTree(layerIndex, tree, speed, loop);
    }

    /// <summary>
    /// 层上下文，持有该层的 Mixer、Mask、LOD、Crossfade 队列等。
    /// </summary>
    public class LayerContext
    {
        public readonly int Index;
        public readonly string Name;
        public readonly AnimationMixerPlayable Mixer;
        public bool MaskEnabled;
        public AvatarMask AvatarMask;
        public AnimationLODLevel Lod;
        public bool UseAnimatorController;
        public RuntimeAnimatorController AnimatorController;

        private readonly List<CrossfadeTask> activeCrossfades = new List<CrossfadeTask>(4);
        private readonly Queue<CrossfadeTask> pendingCrossfades = new Queue<CrossfadeTask>(4);

        public LayerContext(int index, string name, AnimationMixerPlayable mixer)
        {
            Index = index;
            Name = name;
            Mixer = mixer;
        }

        /// <summary>
        /// 立即替换为目标播放体，清空现有输入。
        /// </summary>
        public void ForceReplace(Playable playable)
        {
            Mixer.SetInputCount(1);
            Mixer.DisconnectInput(0);
            Mixer.ConnectInput(0, playable, 0);
            Mixer.SetInputWeight(0, 1f);
            activeCrossfades.Clear();
            pendingCrossfades.Clear();
        }

        /// <summary>
        /// 入队 Crossfade 请求，由 Update 依据 LOD 并发限制启动。
        /// </summary>
        public void EnqueueCrossfade(Playable playable, float duration, ClipHandle clip, bool loop)
        {
            var task = new CrossfadeTask
            {
                Playable = playable,
                Duration = Mathf.Max(0.001f, duration),
                Clip = clip,
                Loop = loop
            };
            pendingCrossfades.Enqueue(task);
        }

        /// <summary>
        /// 每帧驱动该层的 Crossfade 权重与队列。
        /// </summary>
        public void Tick(float deltaTime)
        {
            int limit = GetCrossfadeLimit(Lod);
            int startedThisFrame = 0;

            // 根据并发限制启动新任务
            while (pendingCrossfades.Count > 0 && (limit == int.MaxValue || startedThisFrame < limit))
            {
                var task = pendingCrossfades.Dequeue();
                StartCrossfade(task);
                startedThisFrame++;
            }

            // 更新活跃 Crossfade
            for (int i = activeCrossfades.Count - 1; i >= 0; i--)
            {
                var task = activeCrossfades[i];
                task.Elapsed += deltaTime;
                float t = Mathf.Clamp01(task.Elapsed / task.Duration);
                // 新输入渐入，旧输入渐出
                Mixer.SetInputWeight(task.NewInputIndex, t);
                Mixer.SetInputWeight(task.OldInputIndex, 1f - t);

                if (task.Elapsed >= task.Duration)
                {
                    // 结束时断开旧输入，保持新输入为唯一
                    Mixer.DisconnectInput(task.OldInputIndex);
                    Mixer.SetInputWeight(task.NewInputIndex, 1f);
                    // 重新压缩输入以减少空洞
                    CompactInputs();
                    activeCrossfades.RemoveAt(i);
                }
                else
                {
                    activeCrossfades[i] = task;
                }
            }
        }

        private void StartCrossfade(CrossfadeTask task)
        {
            int newIndex = Mixer.GetInputCount();
            Mixer.SetInputCount(newIndex + 1);
            Mixer.ConnectInput(newIndex, task.Playable, 0);
            Mixer.SetInputWeight(newIndex, 0f);

            // 旧输入选择权重最高者
            int oldIndex = GetPrimaryInput();
            task.NewInputIndex = newIndex;
            task.OldInputIndex = oldIndex;
            activeCrossfades.Add(task);
        }

        private int GetPrimaryInput()
        {
            int best = 0;
            float weight = -1f;
            int count = Mixer.GetInputCount();
            for (int i = 0; i < count; i++)
            {
                float w = Mixer.GetInputWeight(i);
                if (w > weight)
                {
                    weight = w;
                    best = i;
                }
            }
            return best;
        }

        private void CompactInputs()
        {
            // 将权重为0且无引用的输入移除，保持输入数量紧凑。
            int count = Mixer.GetInputCount();
            for (int i = count - 1; i >= 0; i--)
            {
                if (Mixer.GetInputWeight(i) <= 0.0001f)
                {
                    Mixer.DisconnectInput(i);
                }
            }
        }

        private static int GetCrossfadeLimit(AnimationLODLevel lod)
        {
            return lod switch
            {
                AnimationLODLevel.LOD0 => int.MaxValue,
                AnimationLODLevel.LOD1 => 4,
                AnimationLODLevel.LOD2 => 2,
                AnimationLODLevel.LOD3 => 1,
                _ => 2
            };
        }
    }

    /// <summary>
    /// Crossfade 执行体，保存权重插值所需的数据。
    /// </summary>
    internal struct CrossfadeTask
    {
        public Playable Playable;
        public ClipHandle Clip;
        public float Duration;
        public float Elapsed;
        public int NewInputIndex;
        public int OldInputIndex;
        public bool Loop;
    }
}
