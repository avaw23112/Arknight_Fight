using UnityEngine;
using UnityEngine.Audio;

namespace Core.Core.Sound
{
    /// <summary>
    /// 可复用的声音实例，内部包裹一个 AudioSource。
    /// </summary>
    public class SoundInstance
    {
        private static int handleSeed;

        private readonly AudioSource source;
        private readonly float defaultSpatialBlend;

        public int Handle { get; private set; }
        public string SoundId { get; }
        public bool IsPlaying => source != null && source.isPlaying;
        public float DefaultSpatialBlend => defaultSpatialBlend;

        public SoundInstance(string soundId, AudioSource audioSource)
        {
            SoundId = soundId;
            source = audioSource;
            defaultSpatialBlend = audioSource.spatialBlend;
            Handle = ++handleSeed;
        }

        public void SetHandleIfUnset(int handle)
        {
            if (Handle == 0)
            {
                Handle = handle;
            }
        }

        public void SetClip(AudioClip clip)
        {
            if (source == null) return;
            source.clip = clip;
        }

        public void SetVolume(float volumeScale)
        {
            if (source == null) return;
            source.volume = Mathf.Clamp01(volumeScale);
        }

        public void SetSpatialBlend(float blend)
        {
            if (source == null) return;
            source.spatialBlend = Mathf.Clamp01(blend);
        }

        public void SetLoop(bool loop)
        {
            if (source == null) return;
            source.loop = loop;
        }

        public void SetMixerGroup(AudioMixerGroup group)
        {
            if (source == null) return;
            source.outputAudioMixerGroup = group;
        }

        public void SetPosition(Vector3 position)
        {
            if (source == null) return;
            source.transform.position = position;
        }

        public void Play(PlayRequest request)
        {
            if (source == null || source.clip == null) return;

            if (request.Delay > 0f)
            {
                source.PlayDelayed(request.Delay);
            }
            else
            {
                source.Play();
            }
        }

        public void StopImmediate()
        {
            if (source == null) return;
            source.Stop();
        }
    }
}
