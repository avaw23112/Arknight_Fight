using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

namespace Core.Core.Sound
{
    /// <summary>
    /// 负责 Mixer 资源加载与路由，提供按名称/枚举获取 AudioMixerGroup 的能力。
    /// </summary>
    public class MixerRouter
    {
        private readonly Dictionary<string, AudioMixerGroup> groupMap = new Dictionary<string, AudioMixerGroup>();
        private AudioMixerGroup defaultSfx;
        private AudioMixerGroup defaultUi;
        private AudioMixerGroup masterGroup;
        private AudioMixer masterMixer;

        public void Init(AudioMixer masterMixer, string masterGroupName = "Master", string sfxGroupName = "SFX",
            string uiGroupName = "UI")
        {
            if (masterMixer == null)
            {
                Debug.LogWarning("[Sound] MixerRouter init failed: master mixer missing.");
                return;
            }

            this.masterMixer = masterMixer;

            var groups = masterMixer.FindMatchingGroups(string.Empty);
            foreach (var g in groups)
            {
                if (!groupMap.ContainsKey(g.name))
                {
                    groupMap.Add(g.name, g);
                }
            }

            groupMap.TryGetValue(masterGroupName, out masterGroup);
            groupMap.TryGetValue(sfxGroupName, out defaultSfx);
            groupMap.TryGetValue(uiGroupName, out defaultUi);
        }

        public AudioMixerGroup Resolve(string groupName)
        {
            if (string.IsNullOrEmpty(groupName)) return defaultSfx ?? masterGroup;
            if (groupMap.TryGetValue(groupName, out var g)) return g;
            return defaultSfx ?? masterGroup;
        }

        public bool SetGroupVolume(string groupName, float linearVolume)
        {
            if (masterMixer == null) return false;
            var param = string.IsNullOrEmpty(groupName) ? "Master_Vol" : $"{groupName}_Vol";
            var db = LinearToDb(linearVolume);
            return masterMixer.SetFloat(param, db);
        }

        public bool TransitionToSnapshot(string snapshotName, float time)
        {
            if (masterMixer == null || string.IsNullOrEmpty(snapshotName)) return false;

            // 使用 Unity 内置查找接口，避免直接访问 snapshots 属性
            var target = masterMixer.FindSnapshot(snapshotName);
            if (target == null) return false;

            masterMixer.TransitionToSnapshots(new[] { target }, new[] { 1f }, Mathf.Max(0f, time));
            return true;
        }

        public AudioMixerGroup DefaultSfx => defaultSfx ?? masterGroup;
        public AudioMixerGroup DefaultUi => defaultUi ?? masterGroup;
        public AudioMixerGroup Master => masterGroup;
        public AudioMixer Mixer => masterMixer;

        private static float LinearToDb(float linear)
        {
            if (linear <= 0.0001f) return -80f;
            return Mathf.Log10(linear) * 20f;
        }
    }
}
