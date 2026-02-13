using System.Collections.Generic;
using Core.Graph.Animation;
using NUnit.Framework;
using UnityEngine;

namespace Assets.src.Test.AnimationTest
{
    /// <summary>
    /// 验证 AnimationRuntimeManager 的注册、更新、销毁流程。
    /// </summary>
    public class AnimationRuntimeManagerTests
    {
        private AnimationRuntimeManager manager;
        private DummyProvider provider;
        private GameObject go;

        [SetUp]
        public void SetUp()
        {
            provider = new DummyProvider();
            manager = new AnimationRuntimeManager(provider);
            go = new GameObject("anim_mgr_test");
            go.AddComponent<Animator>();
        }

        [TearDown]
        public void TearDown()
        {
            manager.DisposeAll();
            Object.DestroyImmediate(go);
        }

        [Test]
        public void RegisterAndGetRuntime_Succeeds()
        {
            var cfg = new AnimationRuntimeConfig { layers = new List<AnimationLayerConfig> { new AnimationLayerConfig() } };
            var runtime = manager.Register(1, go.GetComponent<Animator>(), cfg);
            Assert.IsNotNull(runtime);
            Assert.IsTrue(manager.Has(1));
            Assert.AreSame(runtime, manager.Get(1));
        }

        [Test]
        public void Unregister_DisposesRuntime()
        {
            var cfg = new AnimationRuntimeConfig { layers = new List<AnimationLayerConfig> { new AnimationLayerConfig() } };
            manager.Register(1, go.GetComponent<Animator>(), cfg);
            manager.Unregister(1);
            Assert.IsFalse(manager.Has(1));
        }

        [Test]
        public void Pool_ReusesRuntime()
        {
            var cfg = new AnimationRuntimeConfig { layers = new List<AnimationLayerConfig> { new AnimationLayerConfig() } };
            var first = manager.Register(1, go.GetComponent<Animator>(), cfg);
            manager.Unregister(1);
            var second = manager.Register(1, go.GetComponent<Animator>(), cfg);
            Assert.IsNotNull(second);
            Assert.AreSame(first, second, "应复用池中的 AnimationRuntime 实例");
        }

        [Test]
        public void UpdateAll_DrivesProgress()
        {
            var cfg = new AnimationRuntimeConfig { manualEvaluate = true, layers = new List<AnimationLayerConfig> { new AnimationLayerConfig() } };
            var runtime = manager.Register(1, go.GetComponent<Animator>(), cfg);
            var hook = runtime.PlayClip(0, "walk", 0f, 1f, false);

            manager.UpdateAll(0.2f);

            Assert.Greater(hook.GetProgress(), 0f);
        }
    }
}
