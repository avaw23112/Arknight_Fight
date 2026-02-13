using UnityEngine;
using UnityEngine.Audio;

namespace Core.Core.Sound
{
    public struct PlayRequest
    {
        public string SoundId;
        public int? Handle;
        public AudioClip Clip;
        public AudioMixerGroup MixerGroup;
        public Vector3 Position;
        public Transform Follow;
        public GameObject FollowObject;
        public float VolumeScale;
        public float Delay;
        public float? SpatialBlendOverride;
        public string MixerGroupName;

        public static PlayRequest From2D(in LocalPlaySound2DEvent e)
        {
            return new PlayRequest
            {
                SoundId = e.soundName,
                MixerGroupName = e.mixerGroup,
                VolumeScale = e.volumeScale <= 0f ? 1f : e.volumeScale,
                Delay = Mathf.Max(0f, e.delay),
                SpatialBlendOverride = 0f
            };
        }

        public static PlayRequest From3D(in LocalPlaySound3DEvent e)
        {
            return new PlayRequest
            {
                SoundId = e.soundName,
                MixerGroupName = e.mixerGroup,
                VolumeScale = e.volumeScale <= 0f ? 1f : e.volumeScale,
                Delay = Mathf.Max(0f, e.delay),
                Position = e.position,
                Follow = e.followTarget,
                SpatialBlendOverride = e.spatialBlendOverride
            };
        }

        public static PlayRequest FromFollowObject(in LocalPlaySoundFollowGameObjectEvent e)
        {
            return new PlayRequest
            {
                SoundId = e.soundName,
                MixerGroupName = e.mixerGroup,
                VolumeScale = e.volumeScale <= 0f ? 1f : e.volumeScale,
                Delay = Mathf.Max(0f, e.delay),
                FollowObject = e.target,
                Follow = e.target != null ? e.target.transform : null,
                SpatialBlendOverride = e.spatialBlendOverride
            };
        }
    }
}
