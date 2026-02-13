using System;
using System.Collections;
using System.Reflection;
using Core.Core.Sound;
using NUnit.Framework;
using UnityEngine;

namespace Assets.src.Test.SoundTest
{
    public class SoundManagerTests
    {
        private SoundManager manager;

        [SetUp]
        public void SetUp()
        {
            // MixerRouter 未初始化 Mixer，也可工作；默认组将回退为 null。
            manager = new SoundManager(null, new MixerRouter());
        }

        [TearDown]
        public void TearDown()
        {
            manager = null;
        }

        [Test]
        public void Play2D_WithMixerGroup_HandleReturned_QueueCleared()
        {
            var handle = manager.Play2D("dummy/sfx", "UI");
            Assert.Greater(handle, 0);

            manager.Update();

            Assert.AreEqual(0, GetQueueCount("playQueue"));
        }

        [Test]
        public void PlayFollowGameObject_Destroyed_TargetIsRecycled()
        {
            var go = new GameObject("follow");
            var handle = manager.PlayFollowGameObject("dummy/follow", "SFX", go);
            Assert.Greater(handle, 0);

            manager.Update(); // 创建实例并绑定
            UnityEngine.Object.DestroyImmediate(go);
            manager.Update(); // 检测到目标销毁并回收

            Assert.AreEqual(0, GetActiveCount());
        }

        [Test]
        public void SetVolumeByHandle_ProcessedInUpdate()
        {
            var handle = manager.Play2D("dummy/sfx");
            manager.SetVolumeByHandle(handle, 0.3f);

            manager.Update();

            Assert.AreEqual(0, GetQueueCount("volumeQueue"));
        }

        [Test]
        public void MixerVolumeCommand_ProcessedInUpdate()
        {
            manager.SetMixerVolume("SFX", 0.5f);

            manager.Update();

            Assert.AreEqual(0, GetQueueCount("mixerQueue"));
        }

        private int GetQueueCount(string fieldName)
        {
            var field = typeof(SoundManager).GetField(fieldName, BindingFlags.NonPublic | BindingFlags.Instance);
            var queue = field?.GetValue(manager) as ICollection;
            return queue?.Count ?? 0;
        }

        private int GetActiveCount()
        {
            var field = typeof(SoundManager).GetField("activeInstances", BindingFlags.NonPublic | BindingFlags.Instance);
            var list = field?.GetValue(manager) as IList;
            return list?.Count ?? 0;
        }
    }
}
