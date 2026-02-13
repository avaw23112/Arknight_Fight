using System.Collections.Generic;
using Arch.Resource;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Audio;

namespace Core.Core.Sound
{
    /// <summary>
    /// 每个 soundId 对应一个对象池与资源加载逻辑。
    /// </summary>
    public class SoundPool
    {
        private readonly string soundAddress;
        private readonly List<SoundInstance> idle = new List<SoundInstance>();

        private readonly GameObject root;
        private AudioClip cachedClip;
        private AudioMixerGroup defaultMixer;
        private float defaultSpatialBlend = 0f;

        public SoundPool(string soundAddress, AudioMixerGroup defaultMixer, float defaultSpatialBlend = 0f)
        {
            this.soundAddress = soundAddress;
            this.defaultMixer = defaultMixer;
            this.defaultSpatialBlend = defaultSpatialBlend;

            root = new GameObject($"[SFX]{soundAddress}");
            Object.DontDestroyOnLoad(root);
        }

        public SoundInstance GetOrCreateInstance()
        {
            if (idle.Count > 0)
            {
                var last = idle[idle.Count - 1];
                idle.RemoveAt(idle.Count - 1);
                return last;
            }

            var go = new GameObject($"SFX-{soundAddress}");
            go.transform.SetParent(root.transform);
            var source = go.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = defaultSpatialBlend;
            source.outputAudioMixerGroup = defaultMixer;
            return new SoundInstance(soundAddress, source);
        }

        public void ResolveRequest(ref PlayRequest request)
        {
            if (request.Clip == null)
            {
                request.Clip = LoadClip();
            }

            if (request.MixerGroup == null)
            {
                request.MixerGroup = defaultMixer;
            }

            if (!request.SpatialBlendOverride.HasValue)
            {
                request.SpatialBlendOverride = defaultSpatialBlend;
            }
        }

        public void Recycle(SoundInstance instance)
        {
            if (instance == null) return;
            instance.StopImmediate();
            idle.Add(instance);
        }
        
        private AudioClip LoadClip()
        {
            if (cachedClip != null) return cachedClip;

            // 现阶段使用 Resources，同名音效即 soundId，后续可接 Addressables。
            cachedClip = ArchRes.Load<AudioClip>(soundAddress);
            if (cachedClip == null)
            {
                Debug.LogWarning($"[Sound] Missing clip for id: {soundAddress}");
            }

            return cachedClip;
        }
        
        private async UniTask<AudioClip> LoadClipAsync()
        {
            if (cachedClip != null) return cachedClip;

            // 现阶段使用 Resources，同名音效即 soundId，后续可接 Addressables。
            cachedClip = await ArchRes.LoadAsync<AudioClip>(soundAddress);
            if (cachedClip == null)
            {
                Debug.LogWarning($"[Sound] Missing clip for id: {soundAddress}");
            }

            return cachedClip;
        }
    }
}
