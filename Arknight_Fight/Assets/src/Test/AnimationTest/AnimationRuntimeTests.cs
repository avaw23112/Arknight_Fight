using System;
using System.Collections.Generic;
using System.Reflection;
using Core.Graph.Animation;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Playables;

namespace Assets.src.Test.AnimationTest
{
    /// <summary>
    /// 动画系统核心功能的基础测试。
    /// </summary>
    public class AnimationRuntimeTests
    {
        private GameObject go;
        private Animator animator;
        private AnimationRuntime runtime;
        private DummyProvider provider;

        [SetUp]
        public void SetUp()
        {
            go = new GameObject("anim_test");
            animator = go.AddComponent<Animator>();
            provider = new DummyProvider();

            var cfg = new AnimationRuntimeConfig
            {
                manualEvaluate = true,
                layers = new List<AnimationLayerConfig>
                {
                    new AnimationLayerConfig
                    {
                        layerName = "Base",
                        weight = 1f,
                        maskEnabled = false,
                        lod = AnimationLODLevel.LOD0
                    }
                }
            };

            runtime = new AnimationRuntime(animator, cfg, provider);
            runtime.Initialize();
        }

        [TearDown]
        public void TearDown()
        {
            runtime.Dispose();
            UnityEngine.Object.DestroyImmediate(go);
        }

        [Test]
        public void PlayClip_ShouldAdvanceProgress()
        {
            var hook = runtime.PlayClip(0, new ClipHandle { key = "walk" }, 0f, 1f, false);
            runtime.Update(0.2f);
            Assert.IsTrue(hook.IsValid);
            Assert.Greater(hook.GetProgress(), 0f);
        }

        [Test]
        public void FootEvent_OnlyTriggersOnLOD0()
        {
            int count = 0;
            var hook = runtime.PlayClip(0, new ClipHandle { key = "foot" }, 0f, 1f, false);
            hook.OnFootContact(FootSide.Left, 0f, _ => count++);

            // 提升到 LOD1，脚步事件不应触发
            hook.SetLOD(AnimationLODLevel.LOD1);
            runtime.Update(0.1f);
            Assert.AreEqual(0, count);

            // 回到 LOD0，脚步事件触发
            hook.SetLOD(AnimationLODLevel.LOD0);
            runtime.Update(0.1f);
            Assert.AreEqual(1, count);
        }

        [Test]
        public void FootResolver_ReturnsContactInfo()
        {
            runtime.FootResolver = (GameObject gameObject,float normalizedTime, out FootContactInfo info) =>
            {
                info = new FootContactInfo
                {
                    
                };
                return true;
            };

            FootContactInfo received = default;
            var hook = runtime.PlayClip(0, new ClipHandle { key = "foot2" }, 0f, 1f, false);
            hook.OnFootContact(FootSide.Right, 0f, info => received = info);

            runtime.Update(0.1f);

            Assert.IsTrue(received.hasContact);
            Assert.AreEqual(new Vector3(1, 2, 3), received.contactPoint);
            Assert.AreEqual(Vector3.down, received.contactNormal);
        }

        [Test]
        public void Crossfade_ShouldRespectLODLimit()
        {
            // 将层 LOD 设置为 LOD2（每帧最多2次启动）
            var ctx = GetLayerContext(0);
            ctx.Lod = AnimationLODLevel.LOD2;

            for (int i = 0; i < 5; i++)
            {
                runtime.CrossfadeClip(0, new ClipHandle { key = "clip" + i }, 0.5f);
            }

            runtime.Update(0.016f);

            // 反射读取 pending 队列长度，期望还有 3 个待处理（只启动了2个）
            var pendingObj = typeof(LayerContext)
                .GetField("pendingCrossfades", BindingFlags.NonPublic | BindingFlags.Instance)
                .GetValue(ctx) as System.Collections.ICollection;

            Assert.IsNotNull(pendingObj);
            Assert.AreEqual(3, pendingObj.Count);
        }

        [Test]
        public void HookEvent_ShouldTriggerOnce()
        {
            int count = 0;
            var hook = runtime.PlayClip(0, new ClipHandle { key = "attack" }, 0f, 1f, false);
            hook.On(0f, _ => count++);

            runtime.Update(0.1f);
            Assert.AreEqual(1, count);
        }

        [Test]
        public void BlendTree_WeightsRespondToParameter()
        {
            var builder = BlendTreeBuilder.Cartesian(runtime, 0)
                .AddChild("idle", Vector2.zero)
                .AddChild("run", Vector2.right);

            var handle = builder.Build();
            runtime.PlayBlendTree(0, handle, 1f, true);

            handle.SetParameter(Vector2.right, 1f, new EmaParameterSmoother(1f));
            runtime.Update(0.016f);

            var tree = GetBlendTreeInstance(handle);
            // 读取 mixer 输入权重，第二个权重大于第一个说明参数生效
            var mixer = tree.mixer;
            Assert.Greater(mixer.GetInputWeight(1), mixer.GetInputWeight(0));
        }

        private LayerContext GetLayerContext(int index)
        {
            var field = typeof(AnimationRuntime).GetField("layers", BindingFlags.NonPublic | BindingFlags.Instance);
            var list = (List<LayerContext>)field.GetValue(runtime);
            return list[index];
        }

        private BlendTreeInstance GetBlendTreeInstance(BlendTreeHandle handle)
        {
            var field = typeof(AnimationRuntime).GetField("blendTrees", BindingFlags.NonPublic | BindingFlags.Instance);
            var dict = (Dictionary<int, BlendTreeInstance>)field.GetValue(runtime);
            return dict[handle.id];
        }
    }

    /// <summary>
    /// Dummy 资源提供者，返回简单的 AnimationClip。
    /// </summary>
    internal class DummyProvider : IAnimationAssetProvider
    {
        private readonly Dictionary<string, AnimationClip> clips = new();
        public AnimationClip LoadClip(ClipHandle handle)
        {
            if (!clips.TryGetValue(handle.key, out var clip))
            {
                clip = new AnimationClip { name = handle.key };
                clip.wrapMode = WrapMode.Loop;
                clip.frameRate = 30f;
                // 设置一个简单曲线以确保长度为1秒，方便测试进度。
                clip.SetCurve("", typeof(Transform), "localPosition.x",
                    new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(1f, 1f)));
                clips[handle.key] = clip;
            }
            return clip;
        }

        public AvatarMask LoadMask(string key) => null;

        public RuntimeAnimatorController LoadAnimatorController(string key) => null;

        public void ReleaseClip(ClipHandle handle) { }
    }
}
