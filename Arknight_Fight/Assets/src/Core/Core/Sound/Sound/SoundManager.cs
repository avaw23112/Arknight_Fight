using System.Collections.Generic;
using Arch;
using LayerBase.DI;
using UnityEngine;

namespace Core.Core.Sound
{
    /// <summary>
    /// 所有声音的运行时调度，仅在 Update 中批处理事件与实例。
    /// </summary>
    public class SoundManager : IUpdate
    {
        private readonly IService layerContainer;

        private readonly Dictionary<string, SoundPool> pools = new Dictionary<string, SoundPool>();
        private readonly Queue<PlayRequest> playQueue = new Queue<PlayRequest>();
        private readonly Queue<StopRequest> stopQueue = new Queue<StopRequest>();
        private readonly Queue<VolumeRequest> volumeQueue = new Queue<VolumeRequest>();
        private readonly Queue<MixerCommand> mixerQueue = new Queue<MixerCommand>();
        private readonly Queue<SnapshotCommand> snapshotQueue = new Queue<SnapshotCommand>();
        private readonly List<ActiveInstance> activeInstances = new List<ActiveInstance>(64);
        private int handleSeed;
        private readonly MixerRouter mixerRouter;

        public SoundManager(IService layerContainer, MixerRouter mixerRouter)
        {
            this.layerContainer = layerContainer;
            this.mixerRouter = mixerRouter;
        }

        public void EnqueuePlay2D(in LocalPlaySound2DEvent value)
        {
            playQueue.Enqueue(PlayRequest.From2D(value));
        }

        public void EnqueuePlay3D(in LocalPlaySound3DEvent value)
        {
            playQueue.Enqueue(PlayRequest.From3D(value));
        }

        public void EnqueuePlayFollowGO(in LocalPlaySoundFollowGameObjectEvent value)
        {
            playQueue.Enqueue(PlayRequest.FromFollowObject(value));
        }

        public int Play2D(string soundName, float volumeScale = 1f, float delay = 0f)
        {
            var request = PlayRequest.From2D(new LocalPlaySound2DEvent
            {
                soundName = soundName,
                volumeScale = volumeScale,
                delay = delay
            });
            request.Handle = ++handleSeed;
            playQueue.Enqueue(request);
            return request.Handle.Value;
        }

        public int Play2D(string soundName, string mixerGroup, float volumeScale = 1f, float delay = 0f)
        {
            var request = PlayRequest.From2D(new LocalPlaySound2DEvent
            {
                soundName = soundName,
                mixerGroup = mixerGroup,
                volumeScale = volumeScale,
                delay = delay
            });
            request.Handle = ++handleSeed;
            playQueue.Enqueue(request);
            return request.Handle.Value;
        }

        public int Play3D(string soundName, Vector3 position, Transform follow = null, float volumeScale = 1f,
            float delay = 0f, float? spatialBlendOverride = null)
        {
            var request = PlayRequest.From3D(new LocalPlaySound3DEvent
            {
                soundName = soundName,
                position = position,
                followTarget = follow,
                volumeScale = volumeScale,
                delay = delay,
                spatialBlendOverride = spatialBlendOverride
            });
            request.Handle = ++handleSeed;
            playQueue.Enqueue(request);
            return request.Handle.Value;
        }

        public int Play3D(string soundName, string mixerGroup, Vector3 position, Transform follow = null,
            float volumeScale = 1f, float delay = 0f, float? spatialBlendOverride = null)
        {
            var request = PlayRequest.From3D(new LocalPlaySound3DEvent
            {
                soundName = soundName,
                mixerGroup = mixerGroup,
                position = position,
                followTarget = follow,
                volumeScale = volumeScale,
                delay = delay,
                spatialBlendOverride = spatialBlendOverride
            });
            request.Handle = ++handleSeed;
            playQueue.Enqueue(request);
            return request.Handle.Value;
        }

        public int PlayFollowGameObject(string soundName, GameObject target, float volumeScale = 1f, float delay = 0f,
            float? spatialBlendOverride = null)
        {
            var request = PlayRequest.FromFollowObject(new LocalPlaySoundFollowGameObjectEvent
            {
                soundName = soundName,
                target = target,
                volumeScale = volumeScale,
                delay = delay,
                spatialBlendOverride = spatialBlendOverride
            });
            request.Handle = ++handleSeed;
            playQueue.Enqueue(request);
            return request.Handle.Value;
        }

        public int PlayFollowGameObject(string soundName, string mixerGroup, GameObject target, float volumeScale = 1f,
            float delay = 0f, float? spatialBlendOverride = null)
        {
            var request = PlayRequest.FromFollowObject(new LocalPlaySoundFollowGameObjectEvent
            {
                soundName = soundName,
                mixerGroup = mixerGroup,
                target = target,
                volumeScale = volumeScale,
                delay = delay,
                spatialBlendOverride = spatialBlendOverride
            });
            request.Handle = ++handleSeed;
            playQueue.Enqueue(request);
            return request.Handle.Value;
        }
        public void StopByHandle(int handle)
        {
            stopQueue.Enqueue(new StopRequest { Handle = handle });
        }

        public void SetVolumeByHandle(int handle, float volume)
        {
            volumeQueue.Enqueue(new VolumeRequest { Handle = handle, Volume = volume });
        }

        public void SetVolumeBySound(string soundName, float volume)
        {
            volumeQueue.Enqueue(new VolumeRequest { SoundId = soundName, Volume = volume });
        }

        public void SetMixerVolume(string groupName, float volume)
        {
            mixerQueue.Enqueue(new MixerCommand { GroupName = groupName, Volume = volume });
        }

        public void SetMasterVolume(float volume)
        {
            mixerQueue.Enqueue(new MixerCommand { GroupName = null, Volume = volume });
        }

        public void EnqueueStop(in LocalStopSoundEvent value)
        {
            stopQueue.Enqueue(new StopRequest
            {
                SoundId = value.soundName,
                Handle = value.handle
            });
        }

        public void EnqueueSetVolume(in LocalSetSoundVolumeEvent value)
        {
            volumeQueue.Enqueue(new VolumeRequest
            {
                SoundId = value.soundName,
                Handle = value.handle,
                Volume = value.volumeScale
            });
        }

        public void EnqueueSetMixerVolume(in LocalSetMixerVolumeEvent value)
        {
            mixerQueue.Enqueue(new MixerCommand { GroupName = value.groupName, Volume = value.volumeScale });
        }

        public void EnqueueMuteMixerGroup(in LocalMuteMixerGroupEvent value)
        {
            var vol = value.mute ? 0f : 1f;
            mixerQueue.Enqueue(new MixerCommand { GroupName = value.groupName, Volume = vol });
        }

        public void EnqueueSwitchSnapshot(in LocalSwitchMixerSnapshotEvent value)
        {
            snapshotQueue.Enqueue(new SnapshotCommand
            {
                SnapshotName = value.snapshotName,
                TransitionTime = value.transitionTime
            });
        }

        public void Update()
        {
            ProcessStops();
            ProcessVolumes();
            ProcessMixerCommands();
            ProcessSnapshotCommands();
            ProcessPlays();
            UpdateActiveInstances();
            ReclaimInactive();
        }

        private void ProcessPlays()
        {
            while (playQueue.Count > 0)
            {
                var request = playQueue.Dequeue();
                if (!request.Handle.HasValue)
                {
                    request.Handle = ++handleSeed;
                }
                if (request.FollowObject != null && request.Follow == null)
                {
                    // 目标已销毁，忽略本次播放请求
                    continue;
                }
                var pool = GetOrCreatePool(request.SoundId, request.MixerGroupName);
                pool.ResolveRequest(ref request);
                var instance = pool.GetOrCreateInstance();
                instance.SetHandleIfUnset(request.Handle.Value);
                ConfigureInstance(instance, request);
                if (request.Follow != null)
                {
                    instance.SetPosition(request.Follow.position);
                }
                else
                {
                    instance.SetPosition(request.Position);
                }
                instance.Play(request);
                activeInstances.Add(new ActiveInstance
                {
                    Pool = pool,
                    Instance = instance,
                    FollowTarget = request.Follow,
                    FollowObject = request.FollowObject,
                    StaticPosition = request.Position,
                    SpatialBlendOverride = request.SpatialBlendOverride
                });
            }
        }

        private void ProcessStops()
        {
            if (stopQueue.Count == 0) return;

            // 粗粒度：按 soundId 或 handle 停止
            while (stopQueue.Count > 0)
            {
                var stop = stopQueue.Dequeue();
                for (int i = activeInstances.Count - 1; i >= 0; i--)
                {
                    var active = activeInstances[i];
                    if (stop.Matches(active.Instance))
                    {
                        active.Instance.StopImmediate();
                        active.Pool.Recycle(active.Instance);
                        activeInstances.RemoveAt(i);
                    }
                }
            }
        }

        private void ProcessVolumes()
        {
            if (volumeQueue.Count == 0) return;

            while (volumeQueue.Count > 0)
            {
                var volume = volumeQueue.Dequeue();
                for (int i = 0; i < activeInstances.Count; i++)
                {
                    var active = activeInstances[i];
                    if (volume.Matches(active.Instance))
                    {
                        active.Instance.SetVolume(volume.Volume);
                    }
                }
            }
        }

        private void ProcessMixerCommands()
        {
            if (mixerQueue.Count == 0) return;
            while (mixerQueue.Count > 0)
            {
                var cmd = mixerQueue.Dequeue();
                mixerRouter?.SetGroupVolume(cmd.GroupName, cmd.Volume);
            }
        }

        private void ProcessSnapshotCommands()
        {
            if (snapshotQueue.Count == 0) return;
            while (snapshotQueue.Count > 0)
            {
                var cmd = snapshotQueue.Dequeue();
                mixerRouter?.TransitionToSnapshot(cmd.SnapshotName, cmd.TransitionTime);
            }
        }

        private void UpdateActiveInstances()
        {
            for (int i = activeInstances.Count - 1; i >= 0; i--)
            {
                var active = activeInstances[i];
                if (active.Instance == null)
                {
                    activeInstances.RemoveAt(i);
                    continue;
                }

                // 目标 GameObject 已销毁则回收实例
                if (active.FollowObject != null && active.FollowTarget == null)
                {
                    active.Instance.StopImmediate();
                    active.Pool.Recycle(active.Instance);
                    activeInstances.RemoveAt(i);
                    continue;
                }

                if (active.FollowTarget != null)
                {
                    active.Instance.SetPosition(active.FollowTarget.position);
                }
                else
                {
                    active.Instance.SetPosition(active.StaticPosition);
                }
            }
        }

        private void ReclaimInactive()
        {
            for (int i = activeInstances.Count - 1; i >= 0; i--)
            {
                var active = activeInstances[i];
                if (!active.Instance.IsPlaying)
                {
                    active.Pool.Recycle(active.Instance);
                    activeInstances.RemoveAt(i);
                }
            }
        }

        private SoundPool GetOrCreatePool(string soundId, string mixerGroupName = null)
        {
            if (!pools.TryGetValue(soundId, out var pool))
            {
                var group = !string.IsNullOrEmpty(mixerGroupName)
                    ? mixerRouter?.Resolve(mixerGroupName)
                    : mixerRouter?.DefaultSfx;
                pool = new SoundPool(soundId, group, 0f);
                pools.Add(soundId, pool);
            }

            return pool;
        }

        private static void ConfigureInstance(SoundInstance instance, PlayRequest request)
        {
            instance.SetMixerGroup(request.MixerGroup);
            instance.SetVolume(request.VolumeScale);
            instance.SetSpatialBlend(request.SpatialBlendOverride ?? instance.DefaultSpatialBlend);
            instance.SetLoop(false);
            instance.SetClip(request.Clip);
        }

        private struct ActiveInstance
        {
            public SoundPool Pool;
            public SoundInstance Instance;
            public Transform FollowTarget;
            public GameObject FollowObject;
            public Vector3 StaticPosition;
            public float? SpatialBlendOverride;
        }

        private struct StopRequest
        {
            public string SoundId;
            public int? Handle;

            public bool Matches(SoundInstance instance)
            {
                if (Handle.HasValue && instance.Handle == Handle.Value)
                {
                    return true;
                }

                if (!string.IsNullOrEmpty(SoundId) && instance.SoundId == SoundId)
                {
                    return true;
                }

                return false;
            }
        }

        private struct VolumeRequest
        {
            public string SoundId;
            public int? Handle;
            public float Volume;

            public bool Matches(SoundInstance instance)
            {
                if (Handle.HasValue && instance.Handle == Handle.Value) return true;
                if (!string.IsNullOrEmpty(SoundId) && instance.SoundId == SoundId) return true;
                return false;
            }
        }

        private struct MixerCommand
        {
            public string GroupName;
            public float Volume;
        }

        private struct SnapshotCommand
        {
            public string SnapshotName;
            public float TransitionTime;
        }
    }
}
