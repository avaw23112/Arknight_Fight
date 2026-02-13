using UnityEngine;

namespace Core.Core.Sound
{
    /// <summary>
    /// 业务层触发的声音事件，仅作为数据载体。
    /// </summary>
    public struct LocalPlaySound2DEvent
    {
        public string soundName;
        public float volumeScale;
        public float delay;
        /// <summary>可选 Mixer 组名，空则用默认 SFX。</summary>
        public string mixerGroup;
    }

    public struct LocalPlaySound3DEvent
    {
        public string soundName;
        public Vector3 position;
        public Transform followTarget;
        public float volumeScale;
        public float delay;
        public string mixerGroup;
        /// <summary>
        /// 可选的空间混合覆盖，未设则沿用默认配置。
        /// </summary>
        public float? spatialBlendOverride;
    }

    public struct LocalPlaySoundFollowGameObjectEvent
    {
        public string soundName;
        public GameObject target;
        public float volumeScale;
        public float delay;
        public string mixerGroup;
        public float? spatialBlendOverride;
    }

    public struct LocalStopSoundEvent
    {
        /// <summary>
        /// 可指定 soundId 批量停止，也可只凭 handle 精确停止。
        /// </summary>
        public string soundName;
        public int? handle;
    }

    /// <summary>
    /// 动态调整音量事件，可按 handle 精确或按 soundName 批量。
    /// </summary>
    public struct LocalSetSoundVolumeEvent
    {
        public string soundName;
        public int? handle;
        /// <summary>
        /// 目标音量(0-1)；立即生效，无渐变。
        /// </summary>
        public float volumeScale;
    }

    /// <summary>
    /// Mixer 组音量调整事件（线性 0-1）。
    /// </summary>
    public struct LocalSetMixerVolumeEvent
    {
        /// <summary>
        /// 组名，传 null/空 则认为是 Master。
        /// </summary>
        public string groupName;
        public float volumeScale;
    }

    /// <summary>
    /// 将指定 Mixer 组静音/恢复（实质设置音量 0 或 1）。
    /// </summary>
    public struct LocalMuteMixerGroupEvent
    {
        public string groupName;
        public bool mute;
    }

    /// <summary>
    /// 切换 Mixer 快照。
    /// </summary>
    public struct LocalSwitchMixerSnapshotEvent
    {
        /// <summary>快照名称。</summary>
        public string snapshotName;
        /// <summary>过渡时间（秒），默认 0 立即切换。</summary>
        public float transitionTime;
    }
}
