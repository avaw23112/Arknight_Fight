using Arch.Resource;
using LayerBase.Core.Event;
using LayerBase.DI;
using LayerBase.DI.Options;
using LayerBase.Layers;
using Layers;

namespace Core.Core.Sound
{
    /// <summary>
    /// 声音对外入口，负责事件订阅与生命周期驱动。
    /// </summary>
    [OwnerLayer(typeof(CoreLayer))]
    public class SoundService : IService,IUpdate
    {
        private SoundManager soundManager;
        private MixerRouter mixerRouter;

        public void ConfigureServices(IServiceCollection services)
        {
            mixerRouter = new MixerRouter();
            // 预设从 Resources 加载主 Mixer（路径可根据项目实际调整）
            var mixer = ArchRes.Load<UnityEngine.Audio.AudioMixer>("Mixer");
            mixerRouter.Init(mixer);

            soundManager = new SoundManager(this, mixerRouter);

            services.AddSingleton(soundManager);
            
            //事件是给可能的联网功能用的，本地端可以直接调用SoundManager
            this.Subscribe<LocalPlaySound2DEvent>(OnPlay2DEvent);
            this.Subscribe<LocalPlaySound3DEvent>(OnPlay3DEvent);
            this.Subscribe<LocalPlaySoundFollowGameObjectEvent>(OnPlayFollowGameObjectEvent);
            this.Subscribe<LocalStopSoundEvent>(OnStopEvent);
            this.Subscribe<LocalSetSoundVolumeEvent>(OnSetVolumeEvent);
            this.Subscribe<LocalSetMixerVolumeEvent>(OnSetMixerVolumeEvent);
            this.Subscribe<LocalMuteMixerGroupEvent>(OnMuteMixerGroupEvent);
            this.Subscribe<LocalSwitchMixerSnapshotEvent>(OnSwitchSnapshotEvent);
        }

        public void Update()
        {
            soundManager?.Update();
        }

        private EventHandledState OnPlay2DEvent(in LocalPlaySound2DEvent value)
        {
            soundManager?.EnqueuePlay2D(value);
            return EventHandledState.Handled;
        }

        private EventHandledState OnPlay3DEvent(in LocalPlaySound3DEvent value)
        {
            soundManager?.EnqueuePlay3D(value);
            return EventHandledState.Handled;
        }

        private EventHandledState OnPlayFollowGameObjectEvent(in LocalPlaySoundFollowGameObjectEvent value)
        {
            soundManager?.EnqueuePlayFollowGO(value);
            return EventHandledState.Handled;
        }

        private EventHandledState OnStopEvent(in LocalStopSoundEvent value)
        {
            soundManager?.EnqueueStop(value);
            return EventHandledState.Handled;
        }

        private EventHandledState OnSetVolumeEvent(in LocalSetSoundVolumeEvent value)
        {
            soundManager?.EnqueueSetVolume(value);
            return EventHandledState.Handled;
        }

        private EventHandledState OnSetMixerVolumeEvent(in LocalSetMixerVolumeEvent value)
        {
            soundManager?.EnqueueSetMixerVolume(value);
            return EventHandledState.Handled;
        }

        private EventHandledState OnMuteMixerGroupEvent(in LocalMuteMixerGroupEvent value)
        {
            soundManager?.EnqueueMuteMixerGroup(value);
            return EventHandledState.Handled;
        }

        private EventHandledState OnSwitchSnapshotEvent(in LocalSwitchMixerSnapshotEvent value)
        {
            soundManager?.EnqueueSwitchSnapshot(value);
            return EventHandledState.Handled;
        }
    }
}
